using Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.ServicePrice;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class ServicePriceBLL : IServicePriceBLL
    {
        private const string SourceCustom = "Custom";
        private const string SourceSchedule = "Schedule";

        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<ClinicServicePrice> _servicePriceRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private readonly IHealthEntityAccessService _accessService;
        private readonly ILogger<ServicePriceBLL> _logger;

        public ServicePriceBLL(IUnitOfWork unitOfWork,
            IRepository<ClinicServicePrice> servicePriceRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IHealthEntityAccessService accessService,
            ILogger<ServicePriceBLL> logger)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _servicePriceRepository = servicePriceRepository;
            _doctorRepository = doctorRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _accessService = accessService;
        }

        private static string Localize(string lang, string en, string ar)
        {
            if (lang == "ar")
                return string.IsNullOrWhiteSpace(ar) ? en : ar;
            return string.IsNullOrWhiteSpace(en) ? ar : en;
        }

        private static Response<T> ErrorResponse<T>(int code, string message)
        {
            return new Response<T> { Success = false, MessageCode = code, Message = message };
        }

        private static Response<T> ForbiddenResponse<T>()
        {
            return ErrorResponse<T>(403, "Unauthorized: you don't have access to this clinic.");
        }

        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static string DurationText(int? minutes, string lang)
        {
            if (minutes == null)
                return null;
            return lang == "ar" ? $"{minutes} دقيقة" : $"{minutes} min";
        }

        /// <summary>Doctors who own this clinic — their price list is the clinic's price list.</summary>
        private IQueryable<int> OwnerDoctorIds(int healthEntityId)
        {
            return _healthEntityDoctorRepository
                .Where(h => h.HealthEntityId == healthEntityId
                    && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                .Select(h => h.DoctorId);
        }

        private string ValidateInput(CreateServicePriceDto dto, string lang)
        {
            if (!ServicePriceCategoryNames.IsDefined(dto.CategoryId))
                return Localize(lang, "Invalid category.", "التصنيف غير صحيح.");
            if (Clean(dto.Name) == null && Clean(dto.NameAr) == null)
                return Localize(lang, "Service name is required (Arabic or English).", "اسم الخدمة مطلوب (بالعربي أو الإنجليزي).");
            if (dto.Price < 0)
                return Localize(lang, "Price cannot be negative.", "السعر لا يمكن أن يكون بالسالب.");
            if (dto.DurationMinutes != null && (dto.DurationMinutes < 1 || dto.DurationMinutes > 1440))
                return Localize(lang, "Duration must be between 1 and 1440 minutes.", "المدة يجب أن تكون بين 1 و 1440 دقيقة.");
            return null;
        }

        private static void Apply(ClinicServicePrice entity, CreateServicePriceDto dto)
        {
            entity.HealthEntityId = dto.ApplyToAllClinics ? (int?)null : dto.HealthEntityId;
            entity.Category = dto.CategoryId;
            entity.Name = Clean(dto.Name);
            entity.NameAr = Clean(dto.NameAr);
            entity.Description = Clean(dto.Description);
            entity.DescriptionAr = Clean(dto.DescriptionAr);
            entity.DurationMinutes = dto.DurationMinutes;
            entity.Price = dto.Price;
            entity.SortOrder = dto.SortOrder;
        }

        /// <summary>Loads an active entry the user may manage (their own entry, and they still own its clinic if it is clinic-specific).</summary>
        private async Task<(ClinicServicePrice Entity, int StatusCode)> GetManageableAsync(int id, int userId)
        {
            var entity = await _servicePriceRepository.Where(p => p.Id == id && p.IsActive).FirstOrDefaultAsync();
            if (entity == null)
                return (null, 404);

            var isOwnEntry = await _doctorRepository.Where(d => d.Id == entity.DoctorId && d.UserId == userId).AnyAsync();
            if (!isOwnEntry)
                return (null, 403);

            if (entity.HealthEntityId != null && !await _accessService.IsOwnerOfHealthEntityAsync(userId, entity.HealthEntityId.Value))
                return (null, 403);

            return (entity, 200);
        }

        // ── Price list ───────────────────────────────────────────────
        public async Task<IResponse<GetServicePriceListDto>> GetPriceListAsync(GetServicePriceListRequestDto request, int userId, string lang)
        {
            var response = new Response<GetServicePriceListDto>();
            try
            {
                // Reception staff need prices too, so employees can read
                if (!await _accessService.CanOperateHealthEntityAsync(userId, request.HealthEntityId))
                    return ForbiddenResponse<GetServicePriceListDto>();

                var ownerDoctorIds = OwnerDoctorIds(request.HealthEntityId);

                var custom = await _servicePriceRepository
                    .Where(p => p.IsActive
                        && ownerDoctorIds.Contains(p.DoctorId)
                        && (p.HealthEntityId == null || p.HealthEntityId == request.HealthEntityId))
                    .ToListAsync();

                // Consultation fees patients actually pay when booking — read-only here, edited from the schedule
                var schedule = await _doctorWorkingDayTimeRepository
                    .Where(t => !t.Inactive
                        && !t.DoctorWorkingDay.Inactive
                        && t.DoctorWorkingDay.DoctorMedicalExaminationTypeId != null
                        && t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == request.HealthEntityId
                        && ownerDoctorIds.Contains(t.DoctorWorkingDay.HealthEntityDoctor.DoctorId))
                    .Select(t => new
                    {
                        TypeId = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId,
                        t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name,
                        t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr,
                        Description = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.description,
                        DescriptionAr = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.descriptionAr,
                        Duration = (int?)t.DurationMedicalExamination.Duration,
                        t.Fees,
                        t.FollowUp_Fees
                    })
                    .Distinct()
                    .ToListAsync();

                var consultationName = ServicePriceCategoryNames.GetName(ServicePriceCategory.Consultation, lang);

                var items = schedule
                    .Select(s => new
                    {
                        SortCategory = (int)ServicePriceCategory.Consultation,
                        SortOrder = -1,
                        s.Name,
                        s.NameAr,
                        s.Description,
                        s.DescriptionAr,
                        Dto = new ServicePriceItemDto
                        {
                            Source = SourceSchedule,
                            Id = s.TypeId,
                            IsEditable = false,
                            HealthEntityId = request.HealthEntityId,
                            Name = Localize(lang, s.Name, s.NameAr),
                            Description = Localize(lang, s.Description, s.DescriptionAr),
                            CategoryId = (int)ServicePriceCategory.Consultation,
                            CategoryName = consultationName,
                            DurationMinutes = s.Duration,
                            DurationText = DurationText(s.Duration, lang),
                            Price = s.Fees,
                            FollowUpPrice = s.FollowUp_Fees
                        }
                    })
                    .Concat(custom.Select(p => new
                    {
                        SortCategory = p.Category,
                        p.SortOrder,
                        p.Name,
                        p.NameAr,
                        p.Description,
                        p.DescriptionAr,
                        Dto = new ServicePriceItemDto
                        {
                            Source = SourceCustom,
                            Id = p.Id,
                            IsEditable = true,
                            HealthEntityId = p.HealthEntityId,
                            Name = Localize(lang, p.Name, p.NameAr),
                            Description = Localize(lang, p.Description, p.DescriptionAr),
                            CategoryId = p.Category,
                            CategoryName = ServicePriceCategoryNames.GetName((ServicePriceCategory)p.Category, lang),
                            DurationMinutes = p.DurationMinutes,
                            DurationText = DurationText(p.DurationMinutes, lang),
                            Price = p.Price
                        }
                    }))
                    .ToList();

                // Search both languages so switching the UI language doesn't change results
                var search = Clean(request.Search);
                if (search != null)
                {
                    items = items.Where(i =>
                        new[] { i.Name, i.NameAr, i.Description, i.DescriptionAr }
                            .Any(text => text != null && text.Contains(search, StringComparison.OrdinalIgnoreCase)))
                        .ToList();
                }

                var categories = Enum.GetValues(typeof(ServicePriceCategory))
                    .Cast<ServicePriceCategory>()
                    .Select(c => new ServicePriceCategoryDto
                    {
                        Id = (int)c,
                        Name = ServicePriceCategoryNames.GetName(c, lang),
                        Count = items.Count(i => i.Dto.CategoryId == (int)c)
                    })
                    .ToList();

                if (request.CategoryId != null)
                    items = items.Where(i => i.Dto.CategoryId == request.CategoryId).ToList();

                response.Data = new GetServicePriceListDto
                {
                    Categories = categories,
                    Items = items
                        .OrderBy(i => i.SortCategory).ThenBy(i => i.SortOrder).ThenBy(i => i.Dto.Price)
                        .Select(i => i.Dto)
                        .ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                return ErrorResponse<GetServicePriceListDto>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }

        public async Task<IResponse<GetServicePriceForEditDto>> GetForEditAsync(int id, int userId, string lang)
        {
            var response = new Response<GetServicePriceForEditDto>();
            try
            {
                var (entity, status) = await GetManageableAsync(id, userId);
                if (status == 404)
                    return ErrorResponse<GetServicePriceForEditDto>(404, Localize(lang, "Service not found.", "الخدمة غير موجودة."));
                if (status == 403)
                    return ForbiddenResponse<GetServicePriceForEditDto>();

                response.Data = new GetServicePriceForEditDto
                {
                    Id = entity.Id,
                    HealthEntityId = entity.HealthEntityId,
                    ApplyToAllClinics = entity.HealthEntityId == null,
                    CategoryId = entity.Category,
                    Name = entity.Name,
                    NameAr = entity.NameAr,
                    Description = entity.Description,
                    DescriptionAr = entity.DescriptionAr,
                    DurationMinutes = entity.DurationMinutes,
                    Price = entity.Price,
                    SortOrder = entity.SortOrder
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                return ErrorResponse<GetServicePriceForEditDto>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }

        // ── Manage ───────────────────────────────────────────────────
        public async Task<IResponse<int>> CreateAsync(CreateServicePriceDto dto, int userId, string lang)
        {
            var response = new Response<int>();
            try
            {
                var error = ValidateInput(dto, lang);
                if (error != null)
                    return ErrorResponse<int>(400, error);

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return ForbiddenResponse<int>();

                var doctorId = await _doctorRepository.Where(d => d.UserId == userId).Select(d => d.Id).FirstAsync();

                var entity = new ClinicServicePrice
                {
                    DoctorId = doctorId,
                    IsActive = true,
                    CreatedByUserId = userId,
                    CreatedDate = DateTime.Now
                };
                Apply(entity, dto);

                await _servicePriceRepository.AddAsync(entity);
                _unitOfWork.Commit();

                response.Data = entity.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                _unitOfWork.Dispose();
                return ErrorResponse<int>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> UpdateAsync(UpdateServicePriceDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var error = ValidateInput(dto, lang);
                if (error != null)
                    return ErrorResponse<OperationStatues>(400, error);

                var (entity, status) = await GetManageableAsync(dto.Id, userId);
                if (status == 404)
                    return ErrorResponse<OperationStatues>(404, Localize(lang, "Service not found.", "الخدمة غير موجودة."));
                if (status == 403 || !await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();

                Apply(entity, dto);
                entity.UpdatedDate = DateTime.Now;

                _servicePriceRepository.Update(entity);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                _unitOfWork.Dispose();
                return ErrorResponse<OperationStatues>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> DeleteAsync(DeleteServicePriceDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var (entity, status) = await GetManageableAsync(dto.Id, userId);
                if (status == 404)
                    return ErrorResponse<OperationStatues>(404, Localize(lang, "Service not found.", "الخدمة غير موجودة."));
                if (status == 403)
                    return ForbiddenResponse<OperationStatues>();

                // Soft delete keeps history for past references
                entity.IsActive = false;
                entity.UpdatedDate = DateTime.Now;

                _servicePriceRepository.Update(entity);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                _unitOfWork.Dispose();
                return ErrorResponse<OperationStatues>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }
    }
}
