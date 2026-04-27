using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class MobileClinicConfirmationFormBLL : IMobileClinicConfirmationFormBLL
    {
        private readonly IRepository<MobileClinicConfirmationForm> _confirmationRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Gender> _genderRepository;
        private readonly IRepository<Specialist> _specialistRepository;
        private readonly IRepository<SeniorityLevel> _seniorityLevelRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MobileClinicConfirmationFormBLL(
            IRepository<MobileClinicConfirmationForm> confirmationRepository,
            IRepository<User> userRepository,
            IRepository<Gender> genderRepository,
            IRepository<Specialist> specialistRepository,
            IRepository<SeniorityLevel> seniorityLevelRepository,
            IUnitOfWork unitOfWork)
        {
            _confirmationRepository = confirmationRepository;
            _userRepository = userRepository;
            _genderRepository = genderRepository;
            _specialistRepository = specialistRepository;
            _seniorityLevelRepository = seniorityLevelRepository;
            _unitOfWork = unitOfWork;
        }

        private static int GetUserIdFromToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadToken(token) as JwtSecurityToken;
                var userIdClaim = jwtToken?.Claims.FirstOrDefault(c => c.Type == "id" || c.Type == "sub" || c.Type == "nameid");

                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
                    return userId;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private async Task<User> GetUserFromTokenAsync(string token)
        {
            var userId = GetUserIdFromToken(token);
            if (userId == 0)
                return null;

            return await _userRepository.GetByIdAsync(userId);
        }

        private static string SerializeExtraFees(List<MobileClinicExtraFeeItemDto> items)
        {
            if (items == null || !items.Any())
                return null;

            return JsonSerializer.Serialize(items);
        }

        private static List<MobileClinicExtraFeeItemDto> DeserializeExtraFees(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<MobileClinicExtraFeeItemDto>();

            try
            {
                return JsonSerializer.Deserialize<List<MobileClinicExtraFeeItemDto>>(json) ?? new List<MobileClinicExtraFeeItemDto>();
            }
            catch
            {
                return new List<MobileClinicExtraFeeItemDto>();
            }
        }

        private static MobileClinicConfirmationFormDto MapToDto(MobileClinicConfirmationForm entity, string lang)
        {
            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

            return new MobileClinicConfirmationFormDto
            {
                Id = entity.Id,
                UserId = entity.UserId ?? 0,
                UserName = entity.User?.Name,
                MobileClinicFormId = entity.MobileClinicFormId,
                DoctorName = entity.DoctorName,
                GenderId = entity.GenderId,
                SpecialityId = entity.SpecialityId,
                SeniorityLevelId = entity.SeniorityLevelId,
                GenderName = isArabic ? entity.Gender?.NameAr : entity.Gender?.Name,
                SpecialityName = isArabic ? entity.Speciality?.NameAr : entity.Speciality?.Name,
                SeniorityLevelName = isArabic ? entity.SeniorityLevel?.NameAr : entity.SeniorityLevel?.Name,
                ConsultationFees = entity.ConsultationFees,
                ExtraMedicationAndEquipmentFees = DeserializeExtraFees(entity.ExtraMedicationAndEquipmentFees),
                EstimatedArrivalAt = entity.EstimatedArrivalAt,
                EstimatedArrivalText = entity.EstimatedArrivalText,
                TotalAmount = entity.TotalAmount,
                Currency = entity.Currency,
                PayNowUrl = entity.PayNowUrl,
                IsPaid = entity.IsPaid,
                IsShow = entity.IsShow,
                PaymentStatus = entity.IsPaid ? "Paid" : "Unpaid",
                CreatedDate = entity.CreatedDate ?? DateTime.UtcNow
            };
        }

        private async Task FillLookupNamesAsync(IEnumerable<MobileClinicConfirmationFormDto> items, string lang)
        {
            if (items == null)
                return;

            var list = items.ToList();
            if (!list.Any())
                return;

            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

            var genderIds = list.Where(x => x.GenderId.HasValue).Select(x => x.GenderId.Value).Distinct().ToList();
            var specialistIds = list.Where(x => x.SpecialityId.HasValue).Select(x => x.SpecialityId.Value).Distinct().ToList();
            var seniorityIds = list.Where(x => x.SeniorityLevelId.HasValue).Select(x => x.SeniorityLevelId.Value).Distinct().ToList();

            var genders = genderIds.Any()
                ? await _genderRepository.Where(x => genderIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id)
                : new Dictionary<int, Gender>();

            var specialists = specialistIds.Any()
                ? await _specialistRepository.Where(x => specialistIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id)
                : new Dictionary<int, Specialist>();

            var seniorities = seniorityIds.Any()
                ? await _seniorityLevelRepository.Where(x => seniorityIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id)
                : new Dictionary<int, SeniorityLevel>();

            var userIds = list.Where(x => x.UserId > 0).Select(x => x.UserId).Distinct().ToList();
            var users = userIds.Any()
                ? await _userRepository.Where(x => userIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id)
                : new Dictionary<int, User>();

            foreach (var item in list)
            {
                if (string.IsNullOrWhiteSpace(item.GenderName) && item.GenderId.HasValue &&
                    genders.TryGetValue(item.GenderId.Value, out var gender))
                {
                    item.GenderName = isArabic ? gender.NameAr : gender.Name;
                }

                if (string.IsNullOrWhiteSpace(item.SpecialityName) && item.SpecialityId.HasValue &&
                    specialists.TryGetValue(item.SpecialityId.Value, out var specialist))
                {
                    item.SpecialityName = isArabic ? specialist.NameAr : specialist.Name;
                }

                if (string.IsNullOrWhiteSpace(item.SeniorityLevelName) && item.SeniorityLevelId.HasValue &&
                    seniorities.TryGetValue(item.SeniorityLevelId.Value, out var seniority))
                {
                    item.SeniorityLevelName = isArabic ? seniority.NameAr : seniority.Name;
                }

                if (string.IsNullOrWhiteSpace(item.UserName) && item.UserId > 0 &&
                    users.TryGetValue(item.UserId, out var user))
                {
                    item.UserName = user.Name;
                }
            }
        }

        public async Task<IResponse<List<MobileClinicConfirmationFormDto>>> GetAll(string token, string lang)
        {
            var response = new Response<List<MobileClinicConfirmationFormDto>>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entities = await _confirmationRepository
                    .GetAllIncluding(x => x.Gender, x => x.Speciality, x => x.SeniorityLevel, x => x.MobileClinicForm, x => x.User)
                    .Where(x => x.UserId == user.Id)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                response.Data = entities.Select(x => MapToDto(x, lang)).ToList();
                await FillLookupNamesAsync(response.Data, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<List<MobileClinicConfirmationFormDto>>> GetAllWithoutUser(string lang)
        {
            var response = new Response<List<MobileClinicConfirmationFormDto>>();

            try
            {
                var entities = await _confirmationRepository
                    .GetAllIncluding(x => x.Gender, x => x.Speciality, x => x.SeniorityLevel, x => x.MobileClinicForm, x => x.User)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                response.Data = entities.Select(x => MapToDto(x, lang)).ToList();
                await FillLookupNamesAsync(response.Data, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<MobileClinicConfirmationFormDto>> GetById(int id, string token, string lang)
        {
            var response = new Response<MobileClinicConfirmationFormDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _confirmationRepository
                    .GetAllIncluding(x => x.Gender, x => x.Speciality, x => x.SeniorityLevel, x => x.MobileClinicForm, x => x.User)
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Mobile clinic confirmation form not found";
                    return response;
                }

                response.Data = MapToDto(entity, lang);
                await FillLookupNamesAsync(new[] { response.Data }, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<MobileClinicConfirmationFormDto>> Create(MobileClinicConfirmationFormDto dto, string token, string lang)
        {
            var response = new Response<MobileClinicConfirmationFormDto>();

            try
            {
                if (!dto.MobileClinicFormId.HasValue || dto.MobileClinicFormId.Value <= 0)
                {
                    response.Success = false;
                    response.Message = "MobileClinicFormId is required";
                    return response;
                }

                if (dto.UserId <= 0)
                {
                    response.Success = false;
                    response.Message = "UserId is required";
                    return response;
                }

                var existingUser = await _userRepository.GetByIdAsync(dto.UserId);
                if (existingUser == null)
                {
                    response.Success = false;
                    response.Message = "Invalid UserId";
                    return response;
                }

                var entity = new MobileClinicConfirmationForm
                {
                    UserId = dto.UserId,
                    MobileClinicFormId = dto.MobileClinicFormId,
                    DoctorName = dto.DoctorName,
                    GenderId = dto.GenderId,
                    SpecialityId = dto.SpecialityId,
                    SeniorityLevelId = dto.SeniorityLevelId,
                    ConsultationFees = dto.ConsultationFees,
                    ExtraMedicationAndEquipmentFees = SerializeExtraFees(dto.ExtraMedicationAndEquipmentFees),
                    EstimatedArrivalAt = dto.EstimatedArrivalAt,
                    EstimatedArrivalText = dto.EstimatedArrivalText,
                    TotalAmount = dto.TotalAmount,
                    Currency = dto.Currency,
                    PayNowUrl = dto.PayNowUrl,
                    IsPaid = dto.IsPaid,
                    IsShow = dto.IsShow,
                    CreatedDate = DateTime.Now,
                    Inactive = false,
                    IsDeleted = false
                };

                await _confirmationRepository.AddAsync(entity);
                _unitOfWork.Commit();

                var createdEntity = await _confirmationRepository
                    .GetAllIncluding(x => x.Gender, x => x.Speciality, x => x.SeniorityLevel, x => x.MobileClinicForm, x => x.User)
                    .FirstOrDefaultAsync(x => x.Id == entity.Id);

                response.Data = MapToDto(createdEntity ?? entity, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<MobileClinicConfirmationFormDto>> Update(MobileClinicConfirmationFormDto dto, string token, string lang)
        {
            var response = new Response<MobileClinicConfirmationFormDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _confirmationRepository
                    .GetAllIncluding(x => x.Gender, x => x.Speciality, x => x.SeniorityLevel, x => x.MobileClinicForm, x => x.User)
                    .FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Mobile clinic confirmation form not found";
                    return response;
                }

                entity.UserId = user.Id;
                entity.MobileClinicFormId = dto.MobileClinicFormId;
                entity.DoctorName = dto.DoctorName;
                entity.GenderId = dto.GenderId;
                entity.SpecialityId = dto.SpecialityId;
                entity.SeniorityLevelId = dto.SeniorityLevelId;
                entity.ConsultationFees = dto.ConsultationFees;
                entity.ExtraMedicationAndEquipmentFees = SerializeExtraFees(dto.ExtraMedicationAndEquipmentFees);
                entity.EstimatedArrivalAt = dto.EstimatedArrivalAt;
                entity.EstimatedArrivalText = dto.EstimatedArrivalText;
                entity.TotalAmount = dto.TotalAmount;
                entity.Currency = dto.Currency;
                entity.PayNowUrl = dto.PayNowUrl;
                entity.IsPaid = dto.IsPaid;
                entity.IsShow = dto.IsShow;

                _confirmationRepository.Update(entity);
                _unitOfWork.Commit();

                response.Data = MapToDto(entity, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<bool>> Delete(int id, string token)
        {
            var response = new Response<bool>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    response.Data = false;
                    return response;
                }

                var entity = await _confirmationRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Mobile clinic confirmation form not found";
                    response.Data = false;
                    return response;
                }

                _confirmationRepository.Delete(entity);
                _unitOfWork.Commit();

                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Data = false;
                return response;
            }
        }
    }
}
