using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using Localization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Globalization;

namespace SalamTech.BLL
{
    public class HealthEntityBLL : BaseBLL, IHealthEntityBLL
    {

        private IRepository<HealthEntity> _healthEntityRepository;
        private IRepository<Poly_owner> _poly_ownerRepository;
        private IRepository<Poly_info> _poly_infoRepository;
        private IRepository<User> _userRepository;
        private IRepository<Services_Tests> _services_TestsRepository;
        private IRepository<Labs> _labsRepository;
        private IRepository<LabBranches> _labBranchesRepository;
        private IRepository<LabServicePrice> _labServicePriceRepository;
        private IRepository<LabAvailability> _labAvailabilityRepository;
        private IRepository<Patient> _patientRepository;
        private IRepository<Appointments> _appointmentRepository;
        private IRepository<AppointmentDetails> _appointmentDetailsRepository;
        private IRepository<LabOwner> _labOwnerRepository;
        private IRepository<LabServices> _labServicesRepository;
        private IRepository<Day> _dayRepository;
        private readonly IUserBLL _userBLL;
        private readonly INotificationService _notificationSrv;


        private readonly IMapper _mapper;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IUnitOfWork _unitOfWork;
        public HealthEntityBLL(IUnitOfWork unitOfWork, IMapper mapper, IRepository<HealthEntityDoctor> healthEntityDoctorRepository, IRepository<Doctor> doctorRepository, IRepository<HealthEntity> healthEntityRepository,
            IRepository<Poly_owner> poly_ownerRepository, IRepository<Poly_info> poly_infoRepository, IRepository<User> userRepository,
            IRepository<Services_Tests> services_TestsRepository, IRepository<Labs> labsRepository, IRepository<LabBranches> labBranchesRepository
            , IRepository<LabServicePrice> labServicePriceRepository, IRepository<LabAvailability> labAvailabilityRepository
            , IRepository<Appointments> appointmentRepository, IRepository<AppointmentDetails> appointmentDetailsRepository, IRepository<LabOwner> labOwnerRepository, INotificationService notificationSrv
           , IRepository<Patient> patientRepository, IRepository<Day> dayRepository, IRepository<LabServices> labServicesRepository, IUserBLL userBLL) : base(mapper)
        {
            _mapper = mapper;
            this._healthEntityDoctorRepository = healthEntityDoctorRepository;
            this._doctorRepository = doctorRepository;
            _unitOfWork = unitOfWork;
            _healthEntityRepository = healthEntityRepository;
            _poly_ownerRepository = poly_ownerRepository;
            _poly_infoRepository = poly_infoRepository;
            _userRepository = userRepository;
            _services_TestsRepository = services_TestsRepository;
            _labsRepository = labsRepository;
            _labBranchesRepository = labBranchesRepository;
            _labServicePriceRepository = labServicePriceRepository;
            _labAvailabilityRepository = labAvailabilityRepository;
            _appointmentDetailsRepository = appointmentDetailsRepository;
            _patientRepository = patientRepository;
            _appointmentRepository = appointmentRepository;
            _labOwnerRepository = labOwnerRepository;
            _notificationSrv = notificationSrv;
            _dayRepository = dayRepository;
            _labServicesRepository = labServicesRepository;
            _userBLL = userBLL;
        }

        public async Task<IResponse<GetDoctorClinicIdDto>> CreateDoctorHealthEntity(CreateHealthEntityDoctorDto createHealthEntityDoctorDto, HealthEntityTypeEnum healthEntityTypeEnum, string clinicLogo, int UserID)
        {
            var response = new Response<GetDoctorClinicIdDto>();
            var validator = new DoctorHealthEntityDtoValidation();


            var result = validator.Validate(createHealthEntityDoctorDto);
            if (result.IsValid)
            {
                try
                {
                    int PolyInfoID = 0;

                    if (UserID != 0)
                    {
                        var user = _userRepository.GetById(UserID);
                        if (user.UserTypeId == 4)
                        {
                            var owner = await _poly_ownerRepository.GetAsync(a => a.UserID == UserID);
                            var info = await _poly_infoRepository.GetAsync(a => a.OwnerID == owner.Id);
                            PolyInfoID = info.Id;
                        }

                    }
                    createHealthEntityDoctorDto.Inactive = false;
                    var healthEntity = _mapper.Map<HealthEntity>(createHealthEntityDoctorDto);
                    healthEntity.HealthEntityTypeId = (int)healthEntityTypeEnum;
                    healthEntity.Logo = ImagePathHelper.ToBlobImageUrl(clinicLogo);
                    if (PolyInfoID != 0)
                        healthEntity.Poly_infoID = PolyInfoID;
                    if (createHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
                    {
                        foreach (var item in createHealthEntityDoctorDto.HealthEntityPhoneDtos)
                        {
                            HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                            healthEntityPhone.Phone = item;
                            healthEntity.HealthEntityPhones.Add(healthEntityPhone);
                        }
                    }
                    if (createHealthEntityDoctorDto.HealthEntityServiceDtos != null)
                    {
                        foreach (var item in createHealthEntityDoctorDto.HealthEntityServiceDtos)
                        {
                            HealthEntityService healthEntityService = new HealthEntityService();
                            healthEntityService.ClinicServiceId = item;
                            healthEntity.HealthEntityServices.Add(healthEntityService);
                        }
                    }
                    var outputEntity = await _healthEntityRepository.AddAsync(healthEntity);
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<GetDoctorClinicIdDto>(outputEntity.Entity);
                    response.Success = true;
                    response.MessageCode = 200;

                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ex.Message;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;

        }

        public async Task<IResponse<List<GetHealthEntityDoctorDto>>> GetHealthEntity(HealthEntitySearchDto healthEntitySearchDto)
        {
            var response = new Response<List<GetHealthEntityDoctorDto>>();
            try
            {
                var doctorClinics = await _healthEntityRepository
                    .GetAllAsNoTracking()
                    .Include(doc => doc.City)
                    .Include(doc => doc.Area)
                    .Include(doc => doc.SubArea)
                    .Include(doc => doc.HealthEntityPhones)
                    .Include(doc => doc.HealthEntityFeatures)
                    .Include(doc => doc.HealthEntityServices)
                        .ThenInclude(s => s.ClinicService)
                    .Where(doc => (doc.IsApproved == true)
                                  && doc.HealthEntityTypeId == (int)healthEntitySearchDto.MedicalExaminationTypeId
                                  && (healthEntitySearchDto.CityId == null || doc.CityId == healthEntitySearchDto.CityId)
                                  && (healthEntitySearchDto.AreaId == null || doc.AreaId == healthEntitySearchDto.AreaId))
                    .ToListAsync();

                response.Data = _mapper.Map<List<GetHealthEntityDoctorDto>>(doctorClinics);
                if (response.Data != null)
                {
                    foreach (var item in response.Data)
                    {
                        item.Logo = ImagePathHelper.ToBlobImageUrl(item.Logo);
                    }
                }
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "Success";

            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
        public async Task<IResponse<PagedResultDto<GetHealthEntityDoctorDto>>> GetAllHealthEntity(HealthEntityRatePagedList pagedResultRequestDto, string lang, string searchByName, string searchedByAddress)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<GetHealthEntityDoctorDto>>();
            
            // Build the query with includes for related entities to avoid null reference issues
            // Ensure search terms are properly formatted
            var searchName = searchByName?.Trim() ?? string.Empty;
            var searchAddress = searchedByAddress?.Trim() ?? string.Empty;
            var polyInfoIds = _poly_infoRepository.GetAllAsNoTracking()
                .Where(x => x.Status == 1)
                .Select(x => x.Id)
                .ToList();



            var query = _healthEntityRepository.GetAllAsNoTracking()
                .Include(x => x.City)
                .Include(x => x.Area)
                .Include(x => x.SubArea)
                .Include(x => x.HealthEntityPhones)
                .Include(x => x.HealthEntityServices)
                    .ThenInclude(s => s.ClinicService)
                .Include(x => x.HealthEntityFeatures)
                    .ThenInclude(f => f.Feature)
                .Where(x => x.IsApproved == true && x.HealthEntityTypeId == pagedResultRequestDto.HealthEntityTypeId)
                .Where(x => pagedResultRequestDto.CityId == null || pagedResultRequestDto.CityId == 0 || x.CityId == pagedResultRequestDto.CityId)
                .Where(x => pagedResultRequestDto.AreaId == null || pagedResultRequestDto.AreaId == 0 || x.AreaId == pagedResultRequestDto.AreaId)
                .Where(x => string.IsNullOrEmpty(searchName) || x.Name.Contains(searchName) || x.NameAr.Contains(searchName));

            if (pagedResultRequestDto.HealthEntityTypeId == 6)
            {
                query = query.Where(x => x.Poly_infoID.HasValue && polyInfoIds.Contains(x.Poly_infoID.Value));

            }


            // Get the total count before pagination
            var totalCount = await query.CountAsync();

            // Execute the query with pagination
            // In the Select projection, we'll handle null values explicitly
            var entities = await query 
                .OrderByDescending(x => x.Id)
                .Skip(pagedDto.SkipCount)
                .Take(pagedDto.MaxResultCount)
                .Select(x => new
                {
                    x.Id,
                    Name = x.Name ?? string.Empty,
                    NameAr = x.NameAr ?? string.Empty,
                    x.CountryId,
                    x.CityId,
                    x.AreaId,
                    x.SubAreaID,
                    Address = x.Address ?? string.Empty,
                    Street = x.Street ?? string.Empty,
                    x.Poly_infoID,
                    x.FollowUp_Period,
                    Logo = x.Logo ?? string.Empty,
                    City = x.City != null ? new
                    {
                        Name = x.City.Name ?? string.Empty,
                        NameAr = x.City.NameAr ?? string.Empty
                    } : new { Name = string.Empty, NameAr = string.Empty },
                    Area = x.Area != null ? new
                    {
                        Name = x.Area.Name ?? string.Empty,
                        NameAr = x.Area.NameAr ?? string.Empty
                    } : new { Name = string.Empty, NameAr = string.Empty },
                    SubArea = x.SubArea != null ? new
                    {
                        NameEn = x.SubArea.NameEn ?? string.Empty,
                        NameAr = x.SubArea.NameAr ?? string.Empty
                    } : new { NameEn = string.Empty, NameAr = string.Empty },
                    HealthEntityPhones = x.HealthEntityPhones
                        .Where(p => p.Phone != null)
                        .Select(p => p.Phone)
                        .ToList(),
                    HealthEntityServices = x.HealthEntityServices.Select(s => new {
                        s.ClinicServiceId,
                        ServiceName = s.ClinicService != null ? s.ClinicService.Name ?? string.Empty : string.Empty
                    }).ToList()
                })
                .ToListAsync();

            var mappedResults = entities.Select(x => {
                var phoneNumbers = new List<string>();
                
                if (x.HealthEntityPhones != null)
                {
                    foreach (var phone in x.HealthEntityPhones.Where(p => !string.IsNullOrWhiteSpace(p)))
                    {
                        var numbers = phone.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(p => p.Trim().Replace("'", "").Replace(" ", ""))
                                        .Where(p => !string.IsNullOrEmpty(p));
                        phoneNumbers.AddRange(numbers);
                    }
                }

                return new GetHealthEntityDoctorDto
                {
                    ClinicId = x.Id,
                    Name = x.Name ?? string.Empty,
                    NameAr = x.NameAr ?? string.Empty,
                    CountryId = x.CountryId,
                    CityId = x.CityId,
                    AreaId = x.AreaId,
                    SubAreaID = x.SubAreaID,
                    Address = x.Address ?? string.Empty,
                    Street = x.Street ?? string.Empty,
                    Poly_infoID = x.Poly_infoID,
                    FollowUp_Period = x.FollowUp_Period,
                    Logo = ImagePathHelper.ToBlobImageUrl(x.Logo),
                    CityName = x.City != null ? ((lang != null && lang.ToLower() == "ar") ? x.City.NameAr : x.City.Name) ?? string.Empty : string.Empty,
                    AreaName = x.Area != null ? ((lang != null && lang.ToLower() == "ar") ? x.Area.NameAr : x.Area.Name) ?? string.Empty : string.Empty,
                    SubAreaName = x.SubArea != null ? ((lang != null && lang.ToLower() == "ar") ? x.SubArea.NameAr : x.SubArea.NameEn) ?? string.Empty : string.Empty,
                    HealthEntityPhoneDtos = phoneNumbers,
                    HealthEntityServices = x.HealthEntityServices?.Select(s => s.ClinicServiceId).ToList() ?? new List<int>(),
                    HealthEntityServiceName = x.HealthEntityServices?
                        .Select(s => s.ServiceName ?? string.Empty)
                        .Where(n => !string.IsNullOrEmpty(n))
                        .ToList() ?? new List<string>()
                };
            }).ToList();

            var result = new PagedResultDto<GetHealthEntityDoctorDto>
            {
                Items = mappedResults,
                TotalCount = totalCount
            };

            if (result != null && result.Items != null)
            {
                foreach (var item in result.Items)
                {
                    item.Logo = ImagePathHelper.ToBlobImageUrl(item.Logo);
                }
            }
            response.Data = result;
            return response;

        }


        public async Task<IResponse<PagedResultDto<GetDoctorDto>>> SearchDoctorInHealthEntity(string searchByDoctor, int? healthEntityTypeId,int? specialistId, int skipCount, int maxResultCount, string lang)
        {
            var response = new Response<PagedResultDto<GetDoctorDto>>();
            var search = searchByDoctor?.Trim() ?? string.Empty;

            var polyInfoIds = _poly_infoRepository.GetAllAsNoTracking()
                .Where(x => x.Status == 1)
                .Select(x => x.Id)
                .ToList();

            var doctorQuery = _healthEntityDoctorRepository.GetAllAsNoTracking()
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.Specialist)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.SeniorityLevel)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.Gender)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.User)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.DoctorSubSpecialists)
                        .ThenInclude(s => s.SubSpecialist)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.DoctorRates)
                .Include(x => x.Doctor)
                    .ThenInclude(d => d.DoctorMedicalExaminationTypes)
                        .ThenInclude(m => m.MedicalExaminationType)
                .Include(x => x.DoctorWorkingDays)
                    .ThenInclude(d => d.DoctorWorkingDayTimes)
                .Include(x => x.HealthEntity)
                    .ThenInclude(h => h.City)
                .Include(x => x.HealthEntity)
                    .ThenInclude(h => h.Area)
                .Where(x => x.Doctor.StatusId == 1)
                .Where(x => !specialistId.HasValue || x.Doctor.SpecialistId == specialistId)
                .Where(x => !healthEntityTypeId.HasValue || x.HealthEntity.HealthEntityTypeId == healthEntityTypeId.Value)
                .Where(x => !healthEntityTypeId.HasValue || healthEntityTypeId.Value != 6 ||
                    (x.HealthEntity.Poly_infoID.HasValue && polyInfoIds.Contains(x.HealthEntity.Poly_infoID.Value)))
                .Where(x =>
                    (x.Doctor.FullName ?? "").Replace("*", " ").ToLower().StartsWith(search.ToLower()) ||
                    (x.Doctor.FullNameAr ?? "").Replace("*", " ").ToLower().StartsWith(search.ToLower()));



         
            var allItems = await doctorQuery.ToListAsync(); 

         

            var totalCount = allItems.Count;

            var items = allItems
                .OrderByDescending(x => x.DoctorId)
                .Skip(skipCount)
                .Take(maxResultCount)
                .ToList();

            var result = items.Select(x =>
            {
                var doc = x.Doctor;
                var clinic = x.HealthEntity;
                double rate = 5;
                try { rate = doc.DoctorRates.Any() ? doc.DoctorRates.Average(r => r.Rate) : 8; } catch { }

                return new GetDoctorDto
                {
                    Id = doc.Id,
                    FullName = (lang == "ar" ? doc.FullNameAr.Replace("*", " ") : doc.FullName.Replace("*", " ")) ?? string.Empty,
                    GenderName = (lang == "ar" ? doc.Gender?.NameAr : doc.Gender?.Name) ?? string.Empty,
                    SpecialistId = doc.SpecialistId,
                    SpecialistName = lang == "ar" ? doc.Specialist?.NameAr ?? string.Empty : doc.Specialist?.Name ?? string.Empty,
                    SubSpecialistName = lang == "ar"
                        ? doc.DoctorSubSpecialists?.Select(s => s.SubSpecialist?.NameAr ?? string.Empty).ToList()
                        : doc.DoctorSubSpecialists?.Select(s => s.SubSpecialist?.Name ?? string.Empty).ToList(),
                    SeniorityLevelName = lang == "ar" ? doc.SeniorityLevel?.NameAr ?? string.Empty : doc.SeniorityLevel?.Name ?? string.Empty,
                    Image = ImagePathHelper.ToBlobImageUrl(doc.Image),
                    Phone = doc.User?.Phone ?? string.Empty,
                    Email = doc.User?.Email ?? string.Empty,
                    Birthday = doc.Birthday ?? DateTime.MinValue,
                    UserId = doc.UserId,
                    ClinicID = clinic?.Id,
                    Rate = rate,
                    RateCount = doc.DoctorRates?.Count() ?? 0,
                    StatusId = doc.StatusId,
                    Fees = x.DoctorWorkingDays
                        .SelectMany(d => d.DoctorWorkingDayTimes)
                        .Where(t => t.Fees > 0)
                        .Select(t => (decimal?)t.Fees)
                        .Min() ?? clinic?.FixedFee,
                    StatusName = doc.StatusId == 1 ? "Approved" : "Pending",
                    AreaName = lang == "ar" ? clinic?.Area?.NameAr ?? string.Empty : clinic?.Area?.Name ?? string.Empty,
                    CityName = lang == "ar" ? clinic?.City?.NameAr ?? string.Empty : clinic?.City?.Name ?? string.Empty,
                    HealthEntityName = (lang == "ar" ? clinic.NameAr : clinic.Name) ?? string.Empty,
                    MedicalExamationTypes = doc.DoctorMedicalExaminationTypes?
                        .GroupBy(m => new { m.MedicalExaminationTypeId, m.MedicalExaminationType.Name, m.MedicalExaminationType.NameAr, m.MedicalExaminationType.Image })
                        .Select(g => new SalamTech.DTO.DoctorSearchOutput.MedicalExamationTypeDto
                        {
                            Id = g.Key.MedicalExaminationTypeId,
                            Name = lang == "ar" ? g.Key.NameAr : g.Key.Name,
                            Image = g.Key.Image
                        }).ToList() ?? new List<SalamTech.DTO.DoctorSearchOutput.MedicalExamationTypeDto>()
                };
            }).ToList();

            response.Data = new PagedResultDto<GetDoctorDto> { Items = result, TotalCount = totalCount };
            return response;
        }

        public async Task<IResponse<PagedResultDto<GetHealthEntityDoctorDto>>> GetNewHealthEntity(HealthEntitySearchedResult pagedResultRequestDto, string lang)
        {

            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;

            var response = new Response<PagedResultDto<GetHealthEntityDoctorDto>>();
            var result = GetPagedList<GetHealthEntityDoctorDto, HealthEntity, long>(pagedDto, _healthEntityRepository, x => x.Id, x => ((x.HealthEntityTypeId == pagedResultRequestDto.HealthEntityTypeId))
             && (x.CityId == pagedResultRequestDto.CityId || pagedResultRequestDto.CityId == null || pagedResultRequestDto.CityId == 0)
             && (x.AreaId == pagedResultRequestDto.AreaId || pagedResultRequestDto.AreaId == null || pagedResultRequestDto.AreaId == 0)
            && (string.IsNullOrWhiteSpace(pagedResultRequestDto.searchByName) || ((x.Name ?? string.Empty).ToLower().Contains(pagedResultRequestDto.searchByName.Trim().ToLower()) || (x.NameAr ?? string.Empty).Contains(pagedResultRequestDto.searchByName.Trim())))
           && (string.IsNullOrWhiteSpace(pagedResultRequestDto.searchedByAddress) || ((x.Address ?? string.Empty).ToLower().Contains(pagedResultRequestDto.searchedByAddress.Trim().ToLower()) || (x.Address ?? string.Empty).Contains(pagedResultRequestDto.searchedByAddress.Trim())))

           , "DESC");
            if (result != null && result.Items != null)
            {
                foreach (var item in result.Items)
                {
                    item.Logo = ImagePathHelper.ToBlobImageUrl(item.Logo);
                }
            }
            response.Data = result;
            return response;
        }

        public async Task<IResponse<OwnerIdDto>> CreatePolyClinicOwner(OwnerDTO ownerDTO, string ID_Front)
        {
            var response = new Response<OwnerIdDto>();




            try
            {
                var owners = _poly_ownerRepository.Where(a => a.UserID == ownerDTO.UserID);
                if (!owners.Any())
                {
                    var owner = _mapper.Map<Poly_owner>(ownerDTO);

                    owner.IdImageFront = ImagePathHelper.ToBlobImageUrl(ID_Front);

                    var outputEntity = await _poly_ownerRepository.AddAsync(owner);
                    _unitOfWork.Commit();
                    var ownerIDDTO = new OwnerIdDto();
                    ownerIDDTO.OwnerID = owner.Id;
                    ownerIDDTO.ProfileStatus = 1;
                    response.Data = ownerIDDTO;
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    var ownerIDDTO = new OwnerIdDto();
                    ownerIDDTO.OwnerID = owners.ToList().FirstOrDefault().Id;
                    ownerIDDTO.ProfileStatus = 1;
                    response.Data = ownerIDDTO;
                    response.Success = true;
                    response.MessageCode = 200;
                }

            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<OwnerIdDto>> CreatePolyClinicOwnerBackImg(OwnerIdDto ownerDTO, string ID_Back)
        {
            var response = new Response<OwnerIdDto>();

            try
            {
                var ownerEntity = await _poly_ownerRepository.GetByIdAsync(ownerDTO.OwnerID);

                if (ownerEntity == null)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                }

                ownerEntity.IdImageBack = ImagePathHelper.ToBlobImageUrl(ID_Back);


                _unitOfWork.Commit();

                response.Data = ownerDTO;
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "Success";




            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;

            }


            return response;
        }

        public async Task<IResponse<InfoIDDto>> CreatePolyClinicInfo(InfoDto infoDTO, string TaxCertificateImage)
        {
            var response = new Response<InfoIDDto>();




            try
            {
                var infos = _poly_infoRepository.Where(a => a.OwnerID == infoDTO.OwnerID);
                if (!infos.Any())
                {

                    var info = _mapper.Map<Poly_info>(infoDTO);

                    info.TaxCertificateImage1 = ImagePathHelper.ToBlobImageUrl(TaxCertificateImage);

                    var outputEntity = await _poly_infoRepository.AddAsync(info);
                    _unitOfWork.Commit();
                    InfoIDDto infoIDdto = new InfoIDDto();
                    infoIDdto.InfoID = info.Id;
                    infoIDdto.ProfileStatus = 2;
                    response.Data = infoIDdto;
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    InfoIDDto infoIDdto = new InfoIDDto();
                    infoIDdto.InfoID = infos.ToList().FirstOrDefault().Id;
                    infoIDdto.ProfileStatus = 2;
                    response.Data = infoIDdto;
                    response.Success = true;
                    response.MessageCode = 200;
                }

            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                // response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<InfoIDDto>> CreatePolyClinicInfoImg2(InfoIDDto infoDTO, string TaxCertificateImage2)
        {
            var response = new Response<InfoIDDto>();

            try
            {
                var Entity = await _poly_infoRepository.GetByIdAsync(infoDTO.InfoID);

                if (Entity == null)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    InfoIDDto infoIDdto = new InfoIDDto();
                    infoIDdto.InfoID = Entity.Id;
                    response.Data = infoIDdto;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                }

                Entity.TaxCertificateImage2 = ImagePathHelper.ToBlobImageUrl(TaxCertificateImage2);


                _unitOfWork.Commit();


                // response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "Success";




            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;

            }


            return response;
        }
        public async Task<IResponse<OperationStatues>> ChangeStatusPolyClinic(int PolyInfoID, int StatusID)
        {
            var response = new Response<OperationStatues>();

            try
            {
                var Entity = await _poly_infoRepository.GetByIdAsync(PolyInfoID);

                if (Entity == null)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.Data = new OperationStatues { Statues = false };
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                    return response;
                }
                // Update polyclinic status
                Entity.Status = StatusID;
                // Get all health entities (clinics) associated with this polyclinic
                var healthEntities = _healthEntityRepository.GetAll()
                    .Where(he => he.Poly_infoID == PolyInfoID)
                    .ToList();
                // Get all doctors associated with these health entities
                var doctorIds = _healthEntityDoctorRepository.GetAll()
                    .Where(hed => healthEntities.Select(he => he.Id).Contains(hed.HealthEntityId))
                    .Select(hed => hed.DoctorId)
                    .Distinct()
                    .ToList();
                if (doctorIds.Any())
                {
                    // Update status of all associated doctors
                    var doctors = _doctorRepository.GetAll()
                        .Where(d => doctorIds.Contains(d.Id))
                        .ToList();

                    foreach (var doctor in doctors)
                    {
                        doctor.StatusId = StatusID; // or another status logic as needed
                    }
                }

                _unitOfWork.Commit();

                response.Success = true;
                response.MessageCode = 200;
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }
        //public async Task<IResponse<OperationStatues>> ChangeStatusPolyClinic(int PolyInfoID, int StatusID)
        //{
        //    var response = new Response<OperationStatues>();

        //    try
        //    {
        //        var Entity = await _poly_infoRepository.GetByIdAsync(PolyInfoID);

        //        if (Entity == null)
        //        {
        //            _unitOfWork.Dispose();
        //            response.Success = false;
        //            response.Data = new OperationStatues { Statues = false };

        //            response.MessageCode = 404;
        //            response.Message = ErrorMessage.DataNotFound;
        //        }
        //        else
        //        {
        //            Entity.Status = StatusID;


        //            _unitOfWork.Commit();


        //            // response.Data = new OperationStatues { Statues = true };
        //            response.Success = true;
        //            response.MessageCode = 200;
        //            response.Message = "Success";
        //        }



        //    }
        //    catch (Exception ex)
        //    {
        //        _unitOfWork.Dispose();
        //        response.Success = false;
        //        response.MessageCode = 500;
        //        response.Message = ErrorMessage.InternalServerError;

        //    }


        //    return response;
        //}_poly_infoRepository
        public async Task<IResponse<List<InfoDto>>> GetPolyInfoList()
        {
            var response = new Response<List<InfoDto>>();
            try
            {
                var infos = _poly_infoRepository.GetAll().ToList();
                var data = _mapper.Map<List<InfoDto>>(infos);
                foreach (var item in data)
                {
                    var owner = await _poly_ownerRepository.GetAsync(a => a.Id == item.OwnerID);
                    item.UserID = owner.UserID;
                }

                response.Data = data;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetHealthEntityDoctorDto>>> GetPolyClinicList(int PolyInfoID, string lang)
        {
            var response = new Response<List<GetHealthEntityDoctorDto>>();
            try
            {
                var clinics = _healthEntityRepository.Where(a => a.Poly_infoID == PolyInfoID).ToList();


                var list = _mapper.Map<List<GetHealthEntityDoctorDto>>(clinics, opts => opts.Items["Lang"] = lang);
                foreach (var item in list)
                {
                    var info = _poly_infoRepository.Where(a => a.Id == item.Poly_infoID).FirstOrDefault();
                    var owner = _poly_ownerRepository.Where(a => a.Id == info.OwnerID).FirstOrDefault();
                    item.userID = owner.UserID;
                    item.Logo = ImagePathHelper.ToBlobImageUrl(item.Logo);
                }
                response.Data = list;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OwnerDTO>> UpdatePolyClinicOwner(OwnerDTO ownerDTO, string ID_Front)
        {
            var response = new Response<OwnerDTO>();




            var owner = await _poly_ownerRepository.GetByIdAsync(ownerDTO.ID.Value, true);
            owner = _mapper.Map(ownerDTO, owner);
            var old = _poly_ownerRepository.Where(a => a.Id == ownerDTO.ID.Value).AsNoTracking().FirstOrDefault();
            if (ID_Front != "")
            {
                owner.IdImageFront = ImagePathHelper.ToBlobImageUrl(ID_Front);
            }
            else
            {
                owner.IdImageFront = old.IdImageFront;
            }
            owner.IdImageBack = old.IdImageBack;
            _unitOfWork.Commit();
            response.Data = _mapper.Map<OwnerDTO>(owner);

            return response;
        }



        public async Task<IResponse<InfoDto>> UpdatePolyClinicInfo(InfoDto infoDTO, string TaxCertificateImage)
        {
            var response = new Response<InfoDto>();
            var Info = await _poly_infoRepository.GetByIdAsync(infoDTO.ID.Value, true);
            Info = _mapper.Map(infoDTO, Info);

            var old = _poly_infoRepository.Where(a => a.Id == infoDTO.ID).AsNoTracking().FirstOrDefault();
            if (TaxCertificateImage != "")
            {
                Info.TaxCertificateImage1 = ImagePathHelper.ToBlobImageUrl(TaxCertificateImage);
            }
            else
            {
                Info.TaxCertificateImage1 = old.TaxCertificateImage1;
            }
            Info.TaxCertificateImage2 = old.TaxCertificateImage2;





            _unitOfWork.Commit();
            response.Data = _mapper.Map<InfoDto>(Info);

            return response;
        }


        public async Task<IResponse<OwnerDTO>> GetPolyClinicOwner(int ownerID)
        {
            var response = new Response<OwnerDTO>();

            try
            {
                var owner = await _poly_ownerRepository.GetByIdAsync(ownerID, true);
                if (owner == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Polyclinic owner not found";
                    return response;
                }

                var ownerDto = _mapper.Map<OwnerDTO>(owner);
                ownerDto.IdImageFront = ImagePathHelper.ToBlobImageUrl(ownerDto.IdImageFront);
                ownerDto.IdImageBack = ImagePathHelper.ToBlobImageUrl(ownerDto.IdImageBack);

                response.Data = ownerDto;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<InfoDto>> GetPolyClinicInfo(int infoID)
        {
            var response = new Response<InfoDto>();

            try
            {
                var info = await _poly_infoRepository.GetByIdAsync(infoID, true);
                if (info == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Polyclinic info not found";
                    return response;
                }

                var infoDto = _mapper.Map<InfoDto>(info);
                infoDto.TaxCertificateImage1 = ImagePathHelper.ToBlobImageUrl(infoDto.TaxCertificateImage1);
                infoDto.TaxCertificateImage2 = ImagePathHelper.ToBlobImageUrl(infoDto.TaxCertificateImage2);

                response.Data = infoDto;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<List<GetServiceTestsDto>>> GetServicesByType(int typeId, string lang)
        {
            var response = new Response<List<GetServiceTestsDto>>();

            var services = await _services_TestsRepository.Where(s => s.Type == typeId).ToListAsync();

            var serviceDtos = new List<GetServiceTestsDto>();

            foreach (var service in services)
            {
                var serviceDto = new GetServiceTestsDto
                {
                    Id = service.Id,
                    Name = lang == "ar" ? service.NameAr : service.Name
                };

                serviceDtos.Add(serviceDto);
            }

            response.Data = serviceDtos.OrderBy(s => s.Name).ToList();

            return response;
        }

        public async Task<IResponse<List<LabBranchDto>>> GetAllLabs(int typeId, string lang, string labName = null, int? cityId = null, int? areaId = null, List<int> serviceIds = null)
        {
            var response = new Response<List<LabBranchDto>>();

            var labsQuery = _labsRepository.Where(l => l.Type == typeId);

            if (!string.IsNullOrWhiteSpace(labName))
                labsQuery = labsQuery.Where(l => (l.Name ?? "").Contains(labName) || (l.NameAr ?? "").Contains(labName));

            if (serviceIds != null && serviceIds.Any())
                labsQuery = labsQuery.Where(l => l.LabServices.Any(ls => serviceIds.Contains(ls.ServiceId)));

            var labs = await labsQuery.ToListAsync();
            var result = new List<LabBranchDto>();

            foreach (var lab in labs)
            {
                var branchQuery = _labBranchesRepository.Where(b => b.LabId == lab.Id);

                if (cityId.HasValue)
                    branchQuery = branchQuery.Where(b => b.CityId == cityId.Value);
                if (areaId.HasValue)
                    branchQuery = branchQuery.Where(b => b.AreaId == areaId.Value);

                var branches = await branchQuery.ToListAsync();

                foreach (var branch in branches)
                {
                    var availableServices = await _labServicePriceRepository
                        .Where(lsp => lsp.LabId == lab.Id)
                        .Select(lsp => new ServiceAvailabilityDto
                        {
                            ServiceId = lsp.ServiceId,
                            ServiceName = lang == "ar" ? lsp.Service.NameAr : lsp.Service.Name,
                            ServicePrice = lsp.ServicePrice
                        }).ToListAsync();

                    result.Add(new LabBranchDto
                    {
                        BranchId = branch.Id,
                        BranchAddress = branch.BranchAddress,
                        CityName = lang == "ar" ? branch.City?.NameAr : branch.City?.Name,
                        AreaName = lang == "ar" ? branch.Area?.NameAr : branch.Area?.Name,
                        LabId = lab.Id,
                        LabName = lang == "ar" ? lab.NameAr : lab.Name,
                        LabImage = ImagePathHelper.ToBlobImageUrl(lab.Image),
                        AvailableServices = availableServices
                    });
                }
            }

            response.Data = result;
            response.Success = true;
            return response;
        }

        public async Task<IResponse<List<LabDto>>> GetLabsByTypeId(int typeId, string lang, string labName = null)
        {
            var response = new Response<List<LabDto>>();

            var labsQuery = _labsRepository.Where(l => l.LabServices.Any(s => s.Service.Type == typeId));

            if (!string.IsNullOrWhiteSpace(labName))
            {
                labsQuery = labsQuery.Where(l => (l.Name ?? string.Empty).Contains(labName) || (l.NameAr ?? string.Empty).Contains(labName));
            }

            var labs = await labsQuery.ToListAsync();
            var labDtos = labs.Select(lab => new LabDto
            {
                Id = lab.Id,
                Name = lang == "ar" ? lab.NameAr : lab.Name,
                Image = ImagePathHelper.ToBlobImageUrl(lab.Image)
            }).ToList();

            response.Data = labDtos;
            response.Message = "Success";
            response.MessageCode = 200;
            response.Success = true;

            return response;
        }





        public async Task<IResponse<List<LabBranchDto>>> GetLabsByServicesAndLocation(List<int> serviceIds, int typeId, string lang, int? cityId = null, int? areaId = null, string labName = null)
        {
            var response = new Response<List<LabBranchDto>>();

            if (serviceIds == null || !serviceIds.Any())
            {
                response.Message = "Service IDs are required.";
                response.MessageCode = 400;
                response.Success = false;
                return response;
            }

            if (typeId <= 0)
            {
                response.Message = "Type ID is required.";
                response.MessageCode = 400;
                response.Success = false;
                return response;
            }

            var labsQuery = _labsRepository.Where(l => l.LabServices.Any(s => s.Service.Type == typeId))
                                           .Where(l => l.LabServices.Any(ls => serviceIds.Contains(ls.ServiceId)));

            if (!string.IsNullOrEmpty(labName))
            {
                labsQuery = labsQuery.Where(l => (l.Name ?? string.Empty).Contains(labName) || (l.NameAr ?? string.Empty).Contains(labName));
            }

            var labs = await labsQuery.ToListAsync();
            var labBranchDtos = new List<LabBranchDto>();

            foreach (var lab in labs)
            {
                var labBranchesQuery = _labBranchesRepository.Where(b => b.LabId == lab.Id);

                if (cityId.HasValue && !areaId.HasValue)
                {
                    labBranchesQuery = labBranchesQuery.Where(b => b.CityId == cityId.Value);
                }
                else if (cityId.HasValue && areaId.HasValue)
                {
                    labBranchesQuery = labBranchesQuery.Where(b => b.CityId == cityId.Value && b.AreaId == areaId.Value)
                                                       .Union(_labBranchesRepository.Where(b => b.CityId == cityId.Value && b.AreaId != areaId.Value));
                }

                var labBranches = await labBranchesQuery.ToListAsync();

                foreach (var branch in labBranches)
                {
                    var availableServices = await _labServicePriceRepository
                        .Where(lsp => lsp.LabId == lab.Id && serviceIds.Contains(lsp.ServiceId))
                        .Select(lsp => new ServiceAvailabilityDto
                        {
                            ServiceId = lsp.ServiceId,
                            ServiceName = lang == "ar" ? lsp.Service.NameAr : lsp.Service.Name,
                            ServicePrice = lsp.ServicePrice
                        }).ToListAsync();

                    string availabilityMessage = availableServices.Count == serviceIds.Count
                        ? (lang == "ar" ? "كل التحاليل متوفرة" : "All tests are available")
                        : availableServices.Count > 0
                            ? (lang == "ar" ? $"{availableServices.Count} من {serviceIds.Count} تحليل متوفر" : $"{availableServices.Count} out of {serviceIds.Count} tests available")
                            : (lang == "ar" ? "لا توجد تحاليل متوفرة" : "No tests available");

                    string labImagePath = ImagePathHelper.ToBlobImageUrl(lab.Image);

                    var labBranchDto = new LabBranchDto
                    {
                        BranchId = branch.Id,
                        BranchAddress = branch.BranchAddress,
                        CityName = lang == "ar" ? branch.City.NameAr : branch.City.Name,
                        AreaName = lang == "ar" ? branch.Area.NameAr : branch.Area.Name,
                        LabId = lab.Id,
                        LabName = lang == "ar" ? lab.NameAr : lab.Name,
                        LabImage = labImagePath,
                        AvailableServices = availableServices,
                        ServiceAvailabilityMessage = availabilityMessage
                    };

                    labBranchDtos.Add(labBranchDto);
                }
            }

            response.Data = labBranchDtos;
            return response;
        }




        public async Task<IResponse<List<LabBranchDto>>> GetLabBranchesByServicesAndLocation(int labId, List<int> serviceIds, int? cityId, int? areaId, int typeId, string lang)
        {
            var response = new Response<List<LabBranchDto>>();
            var lab = await _labsRepository.GetAll().Where(l => l.Id == labId).FirstOrDefaultAsync();
            if (lab == null)
            {
                response.Message = "Lab not found";
                return response;
            }

            var labBranchesQuery = _labBranchesRepository.Where(b => b.LabId == labId);

            if (cityId.HasValue)
            {
                labBranchesQuery = labBranchesQuery.Where(b => b.CityId == cityId);
            }

            List<LabBranches> labBranches = new List<LabBranches>();

            if (areaId.HasValue)
            {
                labBranches = await labBranchesQuery.Where(b => b.AreaId == areaId).ToListAsync();

                if (!labBranches.Any())
                {
                    labBranches = await labBranchesQuery.Where(b => b.CityId == cityId).ToListAsync();
                }
            }
            else
            {
                labBranches = await labBranchesQuery.ToListAsync();
            }

            var labBranchDtos = new List<LabBranchDto>();

            foreach (var branch in labBranches)
            {
                var availableServices = await _labServicePriceRepository
                   .Where(lsp => lsp.LabId == lab.Id && serviceIds.Contains(lsp.ServiceId) && lsp.Service.Type == typeId)
                   .Select(lsp => new ServiceAvailabilityDto
                   {
                       ServiceId = lsp.ServiceId,
                       ServiceName = lang == "ar" ? lsp.Service.NameAr : lsp.Service.Name,
                       ServicePrice = lsp.ServicePrice
                   }).ToListAsync();

                if (availableServices.Any())
                {
                    string availabilityMessage = string.Empty;
                    if (availableServices.Count == serviceIds.Count)
                    {
                        availabilityMessage = lang == "ar" ? "كل التحاليل متوفرة" : "All tests are available";
                    }
                    else
                    {
                        availabilityMessage = lang == "ar" ? $"{availableServices.Count} من {serviceIds.Count} تحليل متوفر" : $"{availableServices.Count} out of {serviceIds.Count} tests available";
                    }

                    var labBranchDto = new LabBranchDto
                    {
                        BranchId = branch.Id,
                        BranchAddress = branch.BranchAddress,
                        CityName = lang == "ar" ? branch.City.NameAr : branch.City.Name,
                        AreaName = lang == "ar" ? branch.Area.NameAr : branch.Area.Name,
                        LabId = lab.Id,
                        LabName = lang == "ar" ? lab.NameAr : lab.Name,
                        LabImage = ImagePathHelper.ToBlobImageUrl(lab.Image),
                        AvailableServices = availableServices,
                        ServiceAvailabilityMessage = availabilityMessage
                    };

                    labBranchDtos.Add(labBranchDto);
                }
            }

            response.Data = labBranchDtos;
            return response;
        }

        public async Task<IResponse<List<LabAvailabilityDto>>> GetLabAvailabilityByLabId(int labId, string lang)
        {
            var response = new Response<List<LabAvailabilityDto>>();

            var labAvailabilities = await _labAvailabilityRepository
               .Where(l => l.LabId == labId)
               .Select(l => new LabAvailabilityDto
               {
                   Id = l.Id,
                   DayId = l.Day.Id,
                   DayName = lang == "ar" ? l.Day.NameAr : l.Day.Name,
                   StartTime = ConvertTo12HourFormat(l.StartTime),
                   EndTime = ConvertTo12HourFormat(l.EndTime)
               }).ToListAsync();

            response.Data = labAvailabilities;

            return response;
        }
        private static string ConvertTo12HourFormat(TimeSpan time)
        {
            var hours = time.Hours % 12;
            var ampm = time.Hours >= 12 ? "PM" : "AM";
            return $"{(hours == 0 ? 12 : hours)}:{time.Minutes:00} {ampm}";
        }


        public async Task<IResponse<AppointmentDto>> CreateAppointmentAsync(int userId, int labAvailabilityId, int branchId, List<int> serviceIds, DateTime appointmentDate)
        {
            var response = new Response<AppointmentDto>();

            try
            {
                var patient = await _patientRepository.GetAsync(p => p.UserId == userId);
                if (patient == null)
                {
                    response.Success = false;
                    response.Message = "Patient not found.";
                    return response;
                }

                var appointment = new Appointments
                {
                    PatientId = patient.Id,
                    LabAvailabilityId = labAvailabilityId,
                    BranchId = branchId,
                    AppointmentDate = appointmentDate,
                    Status = 0,
                    IsCancel = false,
                    IsComplete = false,
                    IsNoshow = false
                };

                await _appointmentRepository.AddAsync(appointment);

                _unitOfWork.Commit();

                foreach (var serviceId in serviceIds)
                {
                    var service = await _services_TestsRepository.GetAsync(s => s.Id == serviceId);
                    if (service == null)
                    {
                        response.Success = false;
                        response.Message = $"Service with ID {serviceId} not found.";
                        return response;
                    }

                    var appointmentDetail = new AppointmentDetails
                    {
                        AppointmentId = appointment.Id,
                        ServiceId = serviceId,
                        ServiceCost = service.ServicePrice
                    };

                    await _appointmentDetailsRepository.AddAsync(appointmentDetail);
                }

                _unitOfWork.Commit();

                var appointmentDto = new AppointmentDto
                {
                    AppointmentId = appointment.Id,
                    PatientId = patient.Id,
                    BranchId = branchId,
                    AppointmentDate = appointment.AppointmentDate,
                    Status = appointment.Status,
                    Services = serviceIds.Select(serviceId => new LabServiceDto
                    {
                        ServiceId = serviceId,
                        ServiceName = (_services_TestsRepository.GetAsync(s => s.Id == serviceId)).Result.Name,
                        ServiceCost = (_services_TestsRepository.GetAsync(s => s.Id == serviceId)).Result.ServicePrice
                    }).ToList()
                };

                var Patfcm = patient.User.FCM;
                if (!string.IsNullOrEmpty(Patfcm) && Patfcm.Length > 10)
                {
                    var labEntity = await _labsRepository.GetAsync(l => l.Id == branchId);
                    var address = labEntity != null && labEntity.LabBranches != null
                        ? string.Join(", ", labEntity.LabBranches.Select(b => b.BranchAddress))
                        : "عنوان غير متوفر";

                    var selectedServices = await _services_TestsRepository.GetAll()
                   .Where(s => serviceIds.Contains(s.Id))
                   .Select(s => s.NameAr)
                   .ToListAsync();
                    var arabicCulture = new CultureInfo("ar-EG");
                    arabicCulture.DateTimeFormat.Calendar = new GregorianCalendar();
                    var formattedDate = appointment.AppointmentDate.ToString("dddd، dd MMMM yyyy ", arabicCulture);
                    StringBuilder Patbody = new StringBuilder();
                    Patbody.Append("تم حجز موعد في المعمل.").AppendLine();
                    Patbody.Append("تاريخ الموعد: ").Append(formattedDate).AppendLine();
                    Patbody.Append("العنوان: ").Append(address).AppendLine();
                    Patbody.Append("الخدمات: ").Append(string.Join(", ", selectedServices)).AppendLine();

                    string title = "حجز موعد جديد";

                    await _notificationSrv.Sendreminder(title, Patbody.ToString(), Patfcm, patient.User.Id);
                }

                // Notify lab owner
                var labOwner = _labOwnerRepository.Where(o => o.BranchId == branchId).FirstOrDefault();
                if (labOwner != null)
                {
                    var labOwnerUser = await _userRepository.GetAsync(u => u.Id == labOwner.UserId);
                    if (labOwner != null && !string.IsNullOrEmpty(labOwnerUser?.FCM) && labOwnerUser.FCM.Length > 10)
                    {
                        var selectedServicesAr = await _services_TestsRepository.GetAll()
                            .Where(s => serviceIds.Contains(s.Id)).Select(s => s.NameAr).ToListAsync();
                        var arabicCulture2 = new CultureInfo("ar-EG");
                        arabicCulture2.DateTimeFormat.Calendar = new GregorianCalendar();
                        var formattedDate2 = appointment.AppointmentDate.ToString("dddd، dd MMMM yyyy", arabicCulture2);
                        var labBody = new StringBuilder();
                        labBody.Append("حجز موعد جديد في معملك.").AppendLine();
                        labBody.Append("تاريخ الموعد: ").Append(formattedDate2).AppendLine();
                        labBody.Append("الخدمات: ").Append(string.Join(", ", selectedServicesAr)).AppendLine();
                        await _notificationSrv.Sendreminder("حجز جديد", labBody.ToString(), labOwnerUser.FCM, labOwnerUser.Id);
                    }
                }

                response.Data = appointmentDto;
                response.Success = true;
                response.Message = "Appointment created successfully.";
            }
            catch (DbUpdateException dbEx)
            {
                response.Success = false;
                response.Message = $"Error: {dbEx.InnerException?.Message ?? dbEx.Message}";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }

        public async Task<IResponse<GetLabDashboardDto>> GetLabDashboard(int userId, string lang, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var response = new Response<GetLabDashboardDto>();
            var result = new GetLabDashboardDto();

            var labOwner = await _labOwnerRepository.GetAll()
                .FirstOrDefaultAsync(o => o.UserId == userId);

            if (labOwner == null)
            {
                response.Success = false;
                response.Message = "LabOwner not found for the user.";
                return response;
            }

            var roleId = labOwner.RoleId;

            if (roleId == 1)
            {
                var branches = await _labBranchesRepository.GetAll().Where(s => s.LabId == labOwner.LabId)
                    .Select(branch => new
                    {
                        branch.Id,
                        branch.BranchAddress,
                        BranchName = lang == "ar" ? branch.Lab.NameAr : branch.Lab.Name,
                        TotalAppointments = _appointmentRepository.GetAll().Count(a => a.BranchId == branch.Id),
                        TodayAppointments = _appointmentRepository.GetAll().Count(a => a.BranchId == branch.Id && a.AppointmentDate == DateTime.Today),
                        UpcomingAppointments = _appointmentRepository.GetAll().Count(a => a.BranchId == branch.Id && a.AppointmentDate > DateTime.Today)
                    }).ToListAsync();

                var singleBranch = branches.FirstOrDefault();
                result.TotalAppointmentCount = singleBranch?.TotalAppointments ?? 0;
                result.TodayAppointmentCount = singleBranch?.TodayAppointments ?? 0;
                result.UpComingAppointmentCount = singleBranch?.UpcomingAppointments ?? 0;
                result.BranchId = singleBranch?.Id ?? 0;
                result.BranchName = singleBranch?.BranchName;
                result.BranchAddress = singleBranch?.BranchAddress;
            }
            else if (roleId == 2)
            {

                var branch = await _labBranchesRepository.GetAll()
                    .Where(b => b.Id == labOwner.BranchId)
                    .Select(b => new
                    {
                        b.Id,
                        b.BranchAddress,
                        BranchName = lang == "ar" ? b.Lab.NameAr : b.Lab.Name,
                        TotalAppointments = _appointmentRepository.GetAll().Count(a => a.BranchId == b.Id),
                        TodayAppointments = _appointmentRepository.GetAll().Count(a => a.BranchId == b.Id && a.AppointmentDate == DateTime.Today),
                        UpcomingAppointments = _appointmentRepository.GetAll().Count(a => a.BranchId == b.Id && a.AppointmentDate > DateTime.Today)
                    }).FirstOrDefaultAsync();

                if (branch != null)
                {
                    result.TotalAppointmentCount = branch.TotalAppointments;
                    result.TodayAppointmentCount = branch.TodayAppointments;
                    result.UpComingAppointmentCount = branch.UpcomingAppointments;
                    result.BranchId = branch.Id;
                    result.BranchName = branch.BranchName;
                    result.BranchAddress = branch.BranchAddress;
                }
            }
            else
            {
                response.Success = false;
                response.Message = "Invalid role.";
                return response;
            }

            response.Data = result;
            return response;
        }


        public async Task<IResponse<List<BranchAppointmentsDto>>> GetBranchAppointments(int userId, string lang, string patientName = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            var response = new Response<List<BranchAppointmentsDto>>();

            var labOwner = await _labOwnerRepository.GetAll()
                .FirstOrDefaultAsync(o => o.UserId == userId);

            if (labOwner == null)
            {
                response.Success = false;
                response.Message = "LabOwner not found for the user.";
                return response;
            }


            var roleId = labOwner.RoleId;

            IQueryable<BranchAppointmentsDto> appointmentsQuery;

            if (roleId == 1)
            {
                appointmentsQuery = from appointment in _appointmentRepository.GetAll()
                                    join patient in _patientRepository.GetAll() on appointment.PatientId equals patient.Id
                                    join branch in _labBranchesRepository.GetAll() on appointment.BranchId equals branch.Id
                                    join lab in _labsRepository.GetAll() on branch.LabId equals lab.Id
                                    where branch.LabId == labOwner.LabId &&
                                          (string.IsNullOrEmpty(patientName) ||
                                          (lang == "ar" ? patient.FullNameAr.Contains(patientName) : patient.FullName.Contains(patientName))) &&
                                          (!dateFrom.HasValue || appointment.AppointmentDate >= dateFrom) &&
                                          (!dateTo.HasValue || appointment.AppointmentDate <= dateTo)
                                    select new BranchAppointmentsDto
                                    {
                                        AppointmentId = appointment.Id,
                                        PatientName = lang == "ar" ? patient.FullNameAr : patient.FullName,
                                        AppointmentDate = appointment.AppointmentDate,
                                        LabName = lang == "ar" ? lab.NameAr : lab.Name,
                                        BranchAddress = branch.BranchAddress,
                                        Status = appointment.Status,
                                        IsCancel = appointment.IsCancel,
                                        IsComplete = appointment.IsComplete,
                                        IsNoshow = appointment.IsNoshow
                                    };
            }
            else if (roleId == 2)
            {

                var branchId = labOwner.BranchId;

                if (branchId == null)
                {
                    response.Success = false;
                    response.Message = "Branch not found for the user.";
                    return response;
                }

                appointmentsQuery = from appointment in _appointmentRepository.GetAll()
                                    join patient in _patientRepository.GetAll() on appointment.PatientId equals patient.Id
                                    join branch in _labBranchesRepository.GetAll() on appointment.BranchId equals branch.Id
                                    join lab in _labsRepository.GetAll() on branch.LabId equals lab.Id
                                    where appointment.BranchId == branchId &&
                                          (string.IsNullOrEmpty(patientName) ||
                                          (lang == "ar" ? patient.FullNameAr.Contains(patientName) : patient.FullName.Contains(patientName))) &&
                                          (!dateFrom.HasValue || appointment.AppointmentDate >= dateFrom) &&
                                          (!dateTo.HasValue || appointment.AppointmentDate <= dateTo)
                                    select new BranchAppointmentsDto
                                    {
                                        AppointmentId = appointment.Id,
                                        PatientName = lang == "ar" ? patient.FullNameAr : patient.FullName,
                                        AppointmentDate = appointment.AppointmentDate,
                                        LabName = lang == "ar" ? lab.NameAr : lab.Name,
                                        BranchAddress = branch.BranchAddress,
                                        Status = appointment.Status,
                                        IsCancel = appointment.IsCancel,
                                        IsComplete = appointment.IsComplete,
                                        IsNoshow = appointment.IsNoshow
                                    };
            }
            else
            {
                response.Success = false;
                response.Message = "Invalid role.";
                return response;
            }

            response.Data = await appointmentsQuery.ToListAsync();
            response.Success = true;
            return response;
        }


        //public async Task<IResponse<List<BranchAppointmentsDto>>> GetBranchAppointments(
        //    int userId, string lang, string patientName = null, DateTime? dateFrom = null, DateTime? dateTo = null)
        //{
        //    var response = new Response<List<BranchAppointmentsDto>>();

        //    // جلب branchId بناءً على userId
        //    var branchId = (await _labOwnerRepository.GetAll().FirstOrDefaultAsync(o => o.UserId == userId))?.BranchId;

        //    if (branchId == null)
        //    {
        //        response.Success = false;
        //        response.Message = "Branch not found for the user.";
        //        return response;
        //    }

        //    var appointmentsQuery = from appointment in _appointmentRepository.GetAll()
        //                            join patient in _patientRepository.GetAll() on appointment.PatientId equals patient.Id
        //                            join branch in _labBranchesRepository.GetAll() on appointment.BranchId equals branch.Id
        //                            join lab in _labsRepository.GetAll() on branch.LabId equals lab.Id
        //                            where appointment.BranchId == branchId &&
        //                                  (string.IsNullOrEmpty(patientName) ||
        //                                   (lang == "ar" ? patient.FullNameAr.Contains(patientName) : patient.FullName.Contains(patientName))) &&
        //                                  (!dateFrom.HasValue || appointment.AppointmentDate >= dateFrom) &&
        //                                  (!dateTo.HasValue || appointment.AppointmentDate <= dateTo)
        //                            select new BranchAppointmentsDto
        //                            {
        //                                AppointmentId=appointment.Id,
        //                                PatientName = lang == "ar" ? patient.FullNameAr : patient.FullName,
        //                                AppointmentDate = appointment.AppointmentDate,
        //                                LabName = lang == "ar" ? lab.NameAr : lab.Name,
        //                                BranchAddress = branch.BranchAddress,
        //                                IsCancel = appointment.IsCancel,
        //                                IsComplete = appointment.IsComplete,
        //                                IsNoshow = appointment.IsNoshow,
        //                                //StatusName = lang == "ar"
        //                                //                         ? (appointment.IsComplete ? "تم الكشف" :
        //                                //                          appointment.IsCancel ? "تم الإلغاء" :
        //                                //                          appointment.IsNoshow ? "لم يحضر" :
        //                                //                          "قيد الانتظار")
        //                                //                       : (appointment.IsComplete ? "Completed" :
        //                                //                          appointment.IsCancel ? "Canceled" :
        //                                //                          appointment.IsNoshow ? "Noshow" :
        //                                //                         "Pending")
        //                            };

        //    response.Data = await appointmentsQuery.ToListAsync();
        //    response.Success = true;
        //    return response;
        //}


        public async Task<IResponse<OperationStatues>> ChangeAppointmentStatus(StatusDto appointmentStatusDto)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var appointment = await _appointmentRepository.GetByIdAsync(appointmentStatusDto.AppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment Does not exist";
                }
                else
                {
                    if (appointmentStatusDto.StatusID == (int)AppointmentStatus.NoShow)
                    {
                        appointment.IsNoshow = true;
                        appointment.IsComplete = false;
                        appointment.IsCancel = false;
                        appointment.Status = 3;
                    }
                    else if (appointmentStatusDto.StatusID == (int)AppointmentStatus.Completed)
                    {
                        appointment.IsComplete = true;
                        appointment.IsCancel = false;
                        appointment.IsNoshow = false;
                        appointment.Status = 1;
                    }
                    appointment.ChangeStatusDate = DateTime.Now.AddHours(3);

                    _unitOfWork.Commit();
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                }
            }
            catch (Exception ex)
            {

                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;

        }

        public async Task<IResponse<OperationStatues>> CancelAppointmentAsync(CancelAppointment cancelRequest)
        {
            var response = new Response<OperationStatues>();

            var appointment = await _appointmentRepository.GetByIdAsync(cancelRequest.AppointmentId);

            if (appointment == null)
            {
                response.Success = false;
                response.Message = "Appointment not found.";
                response.Data = new OperationStatues { Statues = false };
                return response;
            }

            appointment.IsCancel = true;
            appointment.IsNoshow = false;
            appointment.IsComplete = false;
            appointment.Status = 2;

            _unitOfWork.Commit();

            response.Data = new OperationStatues { Statues = true };
            response.Success = true;
            response.MessageCode = 200;
            return response;
        }
        public async Task<IResponse<List<AppointmentDto>>> GetAppointmentsByPatientIdAsync(int userId, string lang)
        {
            var response = new Response<List<AppointmentDto>>();
            try
            {

                var patient = await _patientRepository.GetAsync(p => p.UserId == userId);
                if (patient == null)
                {
                    response.Success = false;
                    response.Message = "Patient not found.";
                    return response;
                }


                var appointmentsQuery = from appointment in _appointmentRepository.GetAll()
                                        join branch in _labBranchesRepository.GetAll() on appointment.BranchId equals branch.Id
                                        join lab in _labsRepository.GetAll() on branch.LabId equals lab.Id
                                        where appointment.PatientId == patient.Id
                                        select new AppointmentDto
                                        {
                                            AppointmentId = appointment.Id,
                                            PatientId = appointment.PatientId,
                                            BranchId = appointment.BranchId,
                                            AppointmentDate = appointment.AppointmentDate,
                                            Status = appointment.Status,
                                            LabName = lang == "ar" ? lab.NameAr : lab.Name,
                                            BranchAddress = branch.BranchAddress,
                                            BranchImageUrl = branch.Lab.Image,
                                            Services = (from service in _services_TestsRepository.GetAll()
                                                        join appointmentService in _appointmentDetailsRepository.GetAll()
                                                        on service.Id equals appointmentService.ServiceId
                                                        where appointmentService.AppointmentId == appointment.Id
                                                        select new LabServiceDto
                                                        {
                                                            ServiceId = service.Id,
                                                            ServiceName = lang == "ar" ? service.NameAr : service.Name,
                                                            ServiceCost = service.ServicePrice
                                                        }).ToList()
                                        };

                var appointments = await appointmentsQuery.ToListAsync();

                foreach (var appointment in appointments)
                {
                    appointment.BranchImageUrl = ImagePathHelper.ToBlobImageUrl(appointment.BranchImageUrl);
                }

                response.Data = appointments;
                response.Success = true;
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }


        public async Task<IResponse<List<BranchDto>>> GetBranches(int userId, string lang)
        {
            var response = new Response<List<BranchDto>>();

            var labOwner = await _labOwnerRepository.GetAll()
                .FirstOrDefaultAsync(o => o.UserId == userId);

            if (labOwner == null)
            {
                response.Success = false;
                response.Message = "LabOwner not found for the user.";
                return response;
            }

            var roleId = labOwner.RoleId;

            IQueryable<BranchDto> branchesQuery;

            if (roleId == 1) // Admin
            {
                var labId = labOwner.LabId;

                if (labId == null)
                {
                    response.Success = false;
                    response.Message = "Lab not found for the user.";
                    return response;
                }

                branchesQuery = from branch in _labBranchesRepository.GetAll()
                                where branch.LabId == labId
                                select new BranchDto
                                {
                                    Id = branch.Id,
                                    Name = lang == "ar" ? branch.Lab.NameAr : branch.Lab.Name,
                                    Image = branch.Lab.Image,
                                    Address = branch.BranchAddress
                                };
            }
            else if (roleId == 2)
            {
                var branchId = labOwner.BranchId;

                if (branchId == null)
                {
                    response.Success = false;
                    response.Message = "Branch not found for the user.";
                    return response;
                }

                branchesQuery = from branch in _labBranchesRepository.GetAll()
                                where branch.Id == branchId
                                select new BranchDto
                                {
                                    Id = branch.Id,
                                    Name = lang == "ar" ? branch.Lab.NameAr : branch.Lab.Name,
                                    Address = branch.BranchAddress
                                };
            }
            else
            {
                response.Success = false;
                response.Message = "Invalid role.";
                return response;
            }

            var branches = await branchesQuery.ToListAsync();
            foreach (var branch in branches)
            {
                branch.Image = ImagePathHelper.ToBlobImageUrl(branch.Image);
            }

            response.Data = branches;
            response.Success = true;
            return response;
        }

        public async Task<IResponse<BranchDetailsDto>> GetBranchDetails(int branchId, string lang)
        {
            var response = new Response<BranchDetailsDto>();

            var branchExists = await _labBranchesRepository.GetAll()
                .AnyAsync(branch => branch.Id == branchId);

            if (!branchExists)
            {
                response.Success = false;
                response.Message = "Branch not found.";
                return response;
            }

            var labTests = await (from labService in _labServicePriceRepository.GetAll()
                                  join service in _services_TestsRepository.GetAll() on labService.ServiceId equals service.Id
                                  where labService.LabId == branchId
                                  select new LabTestDto
                                  {
                                      TestId = service.Id,
                                      TestName = lang == "ar" ? service.NameAr : service.Name,
                                      TestPrice = labService.ServicePrice
                                  }).ToListAsync();

            var availability = await (from LabAvailability in _labAvailabilityRepository.GetAll()
                                      join day in _dayRepository.GetAll() on LabAvailability.DayId equals day.Id
                                      where LabAvailability.LabId == branchId
                                      select new BranchAvailabilityDto
                                      {
                                          Day = lang == "ar" ? day.NameAr : day.Name,
                                          OpenTime = ConvertTo12HourFormat(LabAvailability.StartTime),
                                          CloseTime = ConvertTo12HourFormat(LabAvailability.EndTime)
                                      }).ToListAsync();

            response.Data = new BranchDetailsDto
            {
                LabTests = labTests,
                Availability = availability
            };

            response.Success = true;
            return response;
        }



        public async Task<IResponse<List<GetServiceTestsDto>>> GetLabServices(int labId, string lang)
        {
            var response = new Response<List<GetServiceTestsDto>>();
            var services = await _labServicesRepository
                .Where(ls => ls.LabId == labId)
                .Include(ls => ls.Service)
                .ToListAsync();

            response.Data = services.Select(ls => new GetServiceTestsDto
            {
                Id = ls.ServiceId,
                Name = lang == "ar" ? ls.Service?.NameAr : ls.Service?.Name,
                ServicePrice = ls.Service?.ServicePrice ?? 0,
                Type = ls.Service?.Type ?? 0
            }).ToList();

            response.Success = true;
            return response;
        }

        public async Task<IResponse<OperationStatues>> AddLabService(AddLabServiceDto service)
        {
            var response = new Response<OperationStatues>();


            var labExists = _labsRepository.GetAll().Where(l => l.Id == service.LabId);
            //if (!labExists)
            //{
            //    response.Success = false;
            //    response.Message = "Lab not found.";
            //    return response;
            //}

            var newService = new Services_Tests
            {
                Name = service.ServiceName,
                NameAr = service.ServiceNameAr,
                ServicePrice = service.ServicePrice,
                Type = labExists.Select(l => l.Type).FirstOrDefault(),
            };

            await _services_TestsRepository.AddAsync(newService);
            _unitOfWork.Commit();



            var labService = new LabServices
            {
                LabId = service.LabId,
                ServiceId = newService.Id
            };

            await _labServicesRepository.AddAsync(labService);
            _unitOfWork.Commit();


            var labServicePrice = new LabServicePrice
            {
                LabId = service.LabId,
                ServiceId = newService.Id,
                ServicePrice = service.ServicePrice
            };


            await _labServicePriceRepository.AddAsync(labServicePrice);
            _unitOfWork.Commit();

            response.Data = new OperationStatues { Statues = true };
            response.Success = true;
            response.Message = "Service added successfully.";
            response.MessageCode = 200;
            return response;
        }


        public async Task<IResponse<OperationStatues>> UpdateLabService(UpdateLabServiceDto service)
        {
            var response = new Response<OperationStatues>();

            var labExists = await _labsRepository.GetAll().AnyAsync(l => l.Id == service.LabId);
            if (!labExists)
            {
                response.Success = false;
                response.Message = "Lab not found.";
                return response;
            }

            var existingService = await _services_TestsRepository.GetAll()
               .FirstOrDefaultAsync(s => s.Id == service.ServiceId);

            if (existingService == null)
            {
                response.Success = false;
                response.Message = "Service not found.";
                return response;
            }

            if (existingService.Name != service.ServiceName)
            {
                existingService.Name = service.ServiceName;
            }

            if (existingService.NameAr != service.ServiceNameAr)
            {
                existingService.NameAr = service.ServiceNameAr;
            }

            var labServicePrice = await _labServicePriceRepository.GetAll()
               .FirstOrDefaultAsync(lsp => lsp.LabId == service.LabId && lsp.ServiceId == service.ServiceId);

            if (labServicePrice != null)
            {
                labServicePrice.ServicePrice = service.ServicePrice;
            }
            else
            {
                labServicePrice = new LabServicePrice
                {
                    LabId = service.LabId,
                    ServiceId = service.ServiceId,
                    ServicePrice = service.ServicePrice
                };
                await _labServicePriceRepository.AddAsync(labServicePrice);
            }

            _unitOfWork.Commit();

            response.Data = new OperationStatues { Statues = true };
            response.Success = true;
            response.Message = "Service updated successfully.";
            response.MessageCode = 200;
            return response;
        }


        public async Task<IResponse<OperationStatues>> DeleteLabService(int labId, int serviceId)
        {
            var response = new Response<OperationStatues>();

            var labExists = await _labsRepository.GetAll().AnyAsync(l => l.Id == labId);
            if (!labExists)
            {
                response.Success = false;
                response.Message = "Lab not found.";
                return response;
            }

            var existingService = await _services_TestsRepository.GetAll()
               .FirstOrDefaultAsync(s => s.Id == serviceId);

            if (existingService == null)
            {
                response.Success = false;
                response.Message = "Service not found.";
                return response;
            }

            var labServicePrice = await _labServicePriceRepository.GetAll()
               .FirstOrDefaultAsync(lsp => lsp.LabId == labId && lsp.ServiceId == serviceId);

            if (labServicePrice == null)
            {
                response.Success = false;
                response.Message = "Service price not found for the specified lab.";
                return response;
            }

            _labServicePriceRepository.Delete(labServicePrice);

            var labService = await _labServicesRepository.GetAll()
               .FirstOrDefaultAsync(ls => ls.LabId == labId && ls.ServiceId == serviceId);

            if (labService != null)
            {
                _labServicesRepository.Delete(labService);
            }

            _unitOfWork.Commit();


            response.Success = true;
            response.Data = new OperationStatues { Statues = true };
            response.Message = "Service deleted successfully.";
            response.MessageCode = 200;
            return response;
        }
        public async Task<IResponse<OperationStatues>> CreateLabAvailability(CreateLabAvailabilityDto createLabAvailabilityDto)
        {
            var response = new Response<OperationStatues>();



            var labExists = await _labsRepository.GetAll().AnyAsync(l => l.Id == createLabAvailabilityDto.LabId);
            if (!labExists)
            {
                response.Success = false;
                response.Message = "Lab not found.";
                return response;
            }

            if (!TimeSpan.TryParse(createLabAvailabilityDto.StartTime, out var startTime))
            {
                response.Success = false;
                response.Message = "Invalid StartTime format.";
                return response;
            }

            if (!TimeSpan.TryParse(createLabAvailabilityDto.EndTime, out var endTime))
            {
                response.Success = false;
                response.Message = "Invalid EndTime format.";
                return response;
            }

            var existingAvailability = await _labAvailabilityRepository.GetAll()
               .FirstOrDefaultAsync(la => la.LabId == createLabAvailabilityDto.LabId && la.DayId == createLabAvailabilityDto.DayId &&
                                           la.StartTime == startTime && la.EndTime == endTime);

            if (existingAvailability != null)
            {
                response.Success = false;
                response.Message = "The lab already has an availability during this time.";
                return response;
            }

            var newAvailability = new LabAvailability
            {
                LabId = createLabAvailabilityDto.LabId,
                DayId = createLabAvailabilityDto.DayId,
                StartTime = startTime,
                EndTime = endTime
            };

            await _labAvailabilityRepository.AddAsync(newAvailability);

            _unitOfWork.Commit();

            response.Success = true;
            response.Message = "Lab availability created successfully.";
            response.MessageCode = 200;
            return response;
        }

        public async Task<IResponse<OperationStatues>> EditLabAvailability(EditLabAvailabilityDto editLabAvailabilityDto)
        {
            var response = new Response<OperationStatues>
            {
                Data = new OperationStatues()
            };

            var existingAvailability = await _labAvailabilityRepository.GetAll()
               .FirstOrDefaultAsync(la => la.Id == editLabAvailabilityDto.Id);

            if (existingAvailability == null)
            {
                response.Success = false;
                response.Message = "Lab availability not found.";
                return response;
            }

            if (!TimeSpan.TryParse(editLabAvailabilityDto.StartTime, out var startTime))
            {
                response.Success = false;
                response.Message = "Invalid StartTime format.";
                return response;
            }

            if (!TimeSpan.TryParse(editLabAvailabilityDto.EndTime, out var endTime))
            {
                response.Success = false;
                response.Message = "Invalid EndTime format.";
                return response;
            }

            var conflictingAvailability = await _labAvailabilityRepository.GetAll()
               .FirstOrDefaultAsync(la => la.LabId == editLabAvailabilityDto.LabId &&
                                          la.DayId == editLabAvailabilityDto.DayId &&
                                          la.Id != editLabAvailabilityDto.Id &&
                                          la.StartTime == startTime && la.EndTime == endTime);

            if (conflictingAvailability != null)
            {
                response.Success = false;
                response.Message = "Another availability exists with the same time.";
                return response;
            }

            existingAvailability.LabId = editLabAvailabilityDto.LabId;
            existingAvailability.DayId = editLabAvailabilityDto.DayId;
            existingAvailability.StartTime = startTime;
            existingAvailability.EndTime = endTime;

            _labAvailabilityRepository.Update(existingAvailability);
            _unitOfWork.Commit();

            response.Success = true;
            response.Message = "Lab availability updated successfully.";
            response.MessageCode = 200;
            return response;
        }
        public async Task<IResponse<OperationStatues>> DeleteLabAvailability(int id)
        {
            var response = new Response<OperationStatues>
            {
                Data = new OperationStatues()
            };

            var existingAvailability = await _labAvailabilityRepository.GetAll()
                .FirstOrDefaultAsync(la => la.Id == id);

            if (existingAvailability == null)
            {
                response.Success = false;
                response.Message = "Lab availability not found.";
                return response;
            }

            var hasRelatedAppointments = await _appointmentRepository.GetAll()
                .AnyAsync(ad => ad.LabAvailabilityId == id);

            if (hasRelatedAppointments)
            {
                response.Success = false;
                response.Message = "Cannot delete Lab availability because it is linked to existing appointments.";
                return response;
            }

            _labAvailabilityRepository.Delete(existingAvailability);
            _unitOfWork.Commit();

            response.Success = true;
            response.Message = "Lab availability deleted successfully.";
            response.MessageCode = 200;
            return response;
        }


    

    public async Task<IResponse<OperationStatues>> CreateHealthEntityFromImport(HealthEntity healthEntity)
        {
            var response = new Response<OperationStatues>();
            try
            {
                // Set default values
                healthEntity.CreatedDate = DateTime.Now;
                healthEntity.Inactive = false;
                healthEntity.IsApproved = true;

                // Add the entity to the repository
                await _healthEntityRepository.AddAsync(healthEntity);
                _unitOfWork.Commit();

                response.Success = true;
                response.Message = "Health entity created successfully";
                response.MessageCode = 200;
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.Message = $"Error creating health entity: {ex.Message}";
                response.MessageCode = 500;
                response.Data = new OperationStatues { Statues = false };
                // Store the error message in the response.Message since OperationStatues doesn't have ErrorMessage
            }
            return response;
        }


        //public async Task<IResponse<List<AppointmentDto>>> GetAppointmentsByPatientIdAsync(int userId)
        //{
        //    var response = new Response<List<AppointmentDto>>();
        //    try
        //    {
        //         var patient = await _patientRepository.GetAsync(p => p.UserId == userId);
        //        if (patient == null)
        //        {
        //            response.Success = false;
        //            response.Message = "Patient not found.";
        //            return response;
        //        }

        //         var appointments =   _appointmentRepository.GetAll().Where(a => a.PatientId == patient.Id);

        //         var appointmentDtos = appointments.Select(a => new AppointmentDto
        //        {
        //            AppointmentId = a.Id,
        //            PatientId = a.PatientId,
        //            BranchId = a.BranchId,
        //            AppointmentDate = a.AppointmentDate,
        //            Status = a.Status,
        //         }).ToList();

        //         response.Data = appointmentDtos;
        //        response.Success = true;
        //        response.Message = "Appointments retrieved successfully.";
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Success = false;
        //        response.Message = $"Error: {ex.Message}";
        //    }

        //    return response;
        //}

        /// <summary>
        /// Update HealthEntity Address from Excel data based on NameAr
        /// </summary>
         public async Task<IResponse<UpdateHealthEntityAddressExcelResultDto>>
        UpdateHealthEntityAddressFromExcel(List<UpdateHealthEntityAddressDto> addressUpdates)
        {
            var response = new Response<UpdateHealthEntityAddressExcelResultDto>();
            var resultData = new UpdateHealthEntityAddressExcelResultDto();

            try
            {
                if (addressUpdates == null || addressUpdates.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No data provided to update";
                    return response;
                }

                foreach (var item in addressUpdates)
                {
                    var result = new UpdateHealthEntityAddressResultDto
                    {
                        Id = item.Id
                    };
                    try
                    {
                        // Validate input
                        if (item.Id <= 0)
                        {
                            result.IsUpdated = false;
                            result.Message = "Id is required";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        // Find by Id
                        var healthEntity = await _healthEntityRepository.GetAsync(he => he.Id == item.Id);

                        if (healthEntity == null)
                        {
                            result.IsUpdated = false;
                            result.Message = $"HealthEntity not found with Id: {item.Id}";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        // Update only Address (NVARCHAR(MAX) in DB)
                        healthEntity.Address = item.Address; // null مسموح لو العمود nullable

                        _healthEntityRepository.Update(healthEntity);

                        result.IsUpdated = true;
                        result.Message = "Address updated successfully";
                        resultData.Results.Add(result);
                        resultData.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.IsUpdated = false;
                        result.Message = $"Error: {ex.Message}";
                        resultData.Results.Add(result);
                        resultData.FailedCount++;
                    }
                }

                // ✅ Commit مرة واحدة فقط
                _unitOfWork.Commit();

                resultData.TotalProcessed = addressUpdates.Count;
                response.Data = resultData;
                response.Success = resultData.FailedCount == 0;
                response.Message = $"Processing completed. Success: {resultData.SuccessCount}, Failed: {resultData.FailedCount}";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error processing Excel data: {ex.Message}";
            }

            return response;
        }

        /// <summary>
        /// Update HealthEntity CityId/AreaId from Excel data based on Id, restricted to HealthEntityTypeId = 1
        /// </summary>
        public async Task<IResponse<UpdateHealthEntityCityAreaExcelResultDto>>
        UpdateHealthEntityCityAreaFromExcel(List<UpdateHealthEntityCityAreaDto> cityAreaUpdates)
        {
            var response = new Response<UpdateHealthEntityCityAreaExcelResultDto>();
            var resultData = new UpdateHealthEntityCityAreaExcelResultDto();

            try
            {
                if (cityAreaUpdates == null || cityAreaUpdates.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No data provided to update";
                    return response;
                }

                foreach (var item in cityAreaUpdates)
                {
                    var result = new UpdateHealthEntityCityAreaResultDto
                    {
                        Id = item.Id
                    };
                    try
                    {
                        if (item.Id <= 0)
                        {
                            result.IsUpdated = false;
                            result.Message = "Id is required";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        var healthEntity = await _healthEntityRepository.GetAsync(he => he.Id == item.Id && he.HealthEntityTypeId == 1);

                        if (healthEntity == null)
                        {
                            result.IsUpdated = false;
                            result.Message = $"HealthEntity not found with Id: {item.Id} and HealthEntityTypeId: 1";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        healthEntity.CityId = item.CityId;
                        healthEntity.AreaId = item.AreaId;

                        _healthEntityRepository.Update(healthEntity);

                        result.IsUpdated = true;
                        result.Message = "CityId/AreaId updated successfully";
                        resultData.Results.Add(result);
                        resultData.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.IsUpdated = false;
                        result.Message = $"Error: {ex.Message}";
                        resultData.Results.Add(result);
                        resultData.FailedCount++;
                    }
                }

                _unitOfWork.Commit();

                resultData.TotalProcessed = cityAreaUpdates.Count;
                response.Data = resultData;
                response.Success = resultData.FailedCount == 0;
                response.Message = $"Processing completed. Success: {resultData.SuccessCount}, Failed: {resultData.FailedCount}";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error processing Excel data: {ex.Message}";
            }

            return response;
        }

        public async Task<IResponse<UpdateDoctorHealthEntityAddressExcelResultDto>> UpdateDoctorHealthEntityAddressFromExcel(List<UpdateDoctorHealthEntityAddressDto> addressUpdates)
        {
            var response = new Response<UpdateDoctorHealthEntityAddressExcelResultDto>();
            var resultData = new UpdateDoctorHealthEntityAddressExcelResultDto();

            try
            {
                if (addressUpdates == null || addressUpdates.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No data provided to update";
                    return response;
                }

                foreach (var item in addressUpdates)
                {
                    var rowResult = new UpdateDoctorHealthEntityAddressResultDto
                    {
                        RowNumber = item?.RowNumber ?? 0
                    };

                    try
                    {
                        if (item == null)
                        {
                            rowResult.IsUpdated = false;
                            rowResult.Message = "Row data is missing.";
                            resultData.Results.Add(rowResult);
                            resultData.FailedCount++;
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(item.SyndicateId))
                        {
                            rowResult.IsUpdated = false;
                            rowResult.Message = "SyndicateId is required.";
                            resultData.Results.Add(rowResult);
                            resultData.FailedCount++;
                            continue;
                        }

                        var syndicateId = item.SyndicateId.Trim();
                        var doctor = await _doctorRepository.GetAsync(d => d.SyndicateId == syndicateId && d.StatusId == 1);
                        if (doctor == null)
                        {
                            rowResult.IsUpdated = false;
                            rowResult.Message = $"Doctor not found for SyndicateId: {syndicateId}";
                            resultData.Results.Add(rowResult);
                            resultData.FailedCount++;
                            continue;
                        }

                        rowResult.DoctorId = doctor.Id;

                        if (
                             string.IsNullOrWhiteSpace(item.CityNameAR)
                            && string.IsNullOrWhiteSpace(item.AreaNameAR))
                        {
                            rowResult.IsUpdated = false;
                            rowResult.Message = "At least one of HealthEntityName_EN, HealthEntityName_AR, CityName_AR, or AreaName_AR is required.";
                            resultData.Results.Add(rowResult);
                            resultData.FailedCount++;
                            continue;
                        }

                        var query = _healthEntityDoctorRepository.GetAll()
                            .Include(hed => hed.HealthEntity).ThenInclude(he => he.City)
                            .Include(hed => hed.HealthEntity).ThenInclude(he => he.Area)
                            .Where(hed => hed.DoctorId == doctor.Id && hed.HealthEntity != null);

                        var healthEntityDoctors = await query.ToListAsync();
                        if (!healthEntityDoctors.Any())
                        {
                            rowResult.IsUpdated = false;
                            rowResult.Message = "No health entity associations found for this doctor.";
                            resultData.Results.Add(rowResult);
                            resultData.FailedCount++;
                            continue;
                        }

                        var healthEntityDoctor = healthEntityDoctors.FirstOrDefault(hed => MatchesHealthEntity(hed.HealthEntity, item));
                        if (healthEntityDoctor == null)
                        {
                            rowResult.IsUpdated = false;
                            rowResult.Message = "No matching health entity found for this doctor with the provided name/city/area.";
                            resultData.Results.Add(rowResult);
                            resultData.FailedCount++;
                            continue;
                        }

                        static bool MatchesHealthEntity(HealthEntity healthEntity, UpdateDoctorHealthEntityAddressDto input)
                        {
                            if (healthEntity == null)
                                return false;

                            bool HasMatch(string source, string target)
                            {
                                if (string.IsNullOrWhiteSpace(target))
                                    return true;

                                if (string.IsNullOrWhiteSpace(source))
                                    return false;

                                string Normalize(string value)
                                {
                                    if (string.IsNullOrWhiteSpace(value))
                                        return string.Empty;

                                    var normalized = value.Trim().ToLowerInvariant();
                                    normalized = Regex.Replace(normalized, "\\s+", " ");
                                    normalized = Regex.Replace(normalized, "[^\\p{L}\\p{N}\\s]", " ");
                                    normalized = Regex.Replace(normalized, "\\s+", " ");
                                    return normalized;
                                }

                                return Normalize(source) == Normalize(target);
                            }

                            if (!HasMatch(healthEntity.City?.NameAr, input.CityNameAR))
                                return false;

                            if (!HasMatch(healthEntity.Area?.NameAr, input.AreaNameAR))
                                return false;

                            return true;
                        }

                        var healthEntity = healthEntityDoctor.HealthEntity;
                        rowResult.HealthEntityId = healthEntity.Id;

                        if (!string.IsNullOrWhiteSpace(item.Street))
                        {
                            healthEntity.Street = item.Street.Trim();
                        }
                        if (!string.IsNullOrWhiteSpace(item.AddressFull))
                        {
                            healthEntity.Address = item.AddressFull.Trim();
                        }

                        if (!string.IsNullOrWhiteSpace(item.BlockNo))
                        {
                            healthEntity.BlockNo = item.BlockNo.Trim();
                        }

                        //if (!string.IsNullOrWhiteSpace(item.FloorNo))
                        //{
                        //    if (int.TryParse(item.FloorNo.Trim(), out var floorNoValue))
                        //    {
                        //        healthEntity.FloorNo = floorNoValue;
                        //    }
                        //    else
                        //    {
                        //        rowResult.IsUpdated = false;
                        //        rowResult.Message = "FloorNo must be numeric.";
                        //        resultData.Results.Add(rowResult);
                        //        resultData.FailedCount++;
                        //        continue;
                        //    }
                        //}

                        if (!string.IsNullOrWhiteSpace(item.ApartmentNo))
                        {
                            healthEntity.ApartmentNo = item.ApartmentNo.Trim();
                        }

                        if (!string.IsNullOrWhiteSpace(item.AddressFull))
                        {
                            healthEntity.Address = item.AddressFull.Trim();
                        }
                        //else
                        //{
                        //    var addressParts = new List<string>();
                        //    if (!string.IsNullOrWhiteSpace(item.Street)) addressParts.Add(item.Street.Trim());
                        //    if (!string.IsNullOrWhiteSpace(item.BlockNo)) addressParts.Add($"Block {item.BlockNo.Trim()}");
                        //    if (!string.IsNullOrWhiteSpace(item.FloorNo)) addressParts.Add($"Floor {item.FloorNo.Trim()}");
                        //    if (!string.IsNullOrWhiteSpace(item.ApartmentNo)) addressParts.Add($"Apt {item.ApartmentNo.Trim()}");
                        //    if (!string.IsNullOrWhiteSpace(item.Landmark)) addressParts.Add(item.Landmark.Trim());
                        //    if (addressParts.Any())
                        //    {
                        //        healthEntity.Address = string.Join(", ", addressParts);
                        //    }
                        //}

                        _healthEntityRepository.Update(healthEntity);

                        rowResult.IsUpdated = true;
                        rowResult.Message = "Address updated successfully.";
                        resultData.Results.Add(rowResult);
                        resultData.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        rowResult.IsUpdated = false;
                        rowResult.Message = $"Error: {ex.Message}";
                        resultData.Results.Add(rowResult);
                        resultData.FailedCount++;
                    }
                }

                _unitOfWork.Commit();
                resultData.TotalProcessed = addressUpdates.Count;
                response.Data = resultData;
                response.Success = resultData.FailedCount == 0;
                response.Message = $"Processing completed. Success: {resultData.SuccessCount}, Failed: {resultData.FailedCount}";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error processing Excel data: {ex.Message}";
            }

            return response;
        }

        /// <summary>
        /// Update HealthEntity Name from Excel data based on Id
        /// </summary>
        public async Task<IResponse<UpdateHealthEntityNameExcelResultDto>>
       UpdateHealthEntityNameFromExcel(List<UpdateHealthEntityNameDto> nameUpdates)
        {
            var response = new Response<UpdateHealthEntityNameExcelResultDto>();
            var resultData = new UpdateHealthEntityNameExcelResultDto();

            try
            {
                if (nameUpdates == null || nameUpdates.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No data provided to update";
                    return response;
                }

                foreach (var item in nameUpdates)
                {
                    var result = new UpdateHealthEntityNameResultDto
                    {
                        Id = item.Id
                    };
                    try
                    {
                        // Validate input
                        if (item.Id <= 0)
                        {
                            result.IsUpdated = false;
                            result.Message = "Id is required";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(item.Name))
                        {
                            result.IsUpdated = false;
                            result.Message = "Name is required";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        // Find by Id
                        var healthEntity = await _healthEntityRepository.GetAsync(he => he.Id == item.Id);

                        if (healthEntity == null)
                        {
                            result.IsUpdated = false;
                            result.Message = $"HealthEntity not found with Id: {item.Id}";
                            resultData.Results.Add(result);
                            resultData.FailedCount++;
                            continue;
                        }

                        healthEntity.Name = item.Name.Trim();

                        _healthEntityRepository.Update(healthEntity);

                        result.IsUpdated = true;
                        result.Message = "Name updated successfully";
                        resultData.Results.Add(result);
                        resultData.SuccessCount++;
                    }
                    catch (Exception ex)
                    {
                        result.IsUpdated = false;
                        result.Message = $"Error: {ex.Message}";
                        resultData.Results.Add(result);
                        resultData.FailedCount++;
                    }
                }

                _unitOfWork.Commit();

                resultData.TotalProcessed = nameUpdates.Count;
                response.Data = resultData;
                response.Success = resultData.FailedCount == 0;
                response.Message = $"Processing completed. Success: {resultData.SuccessCount}, Failed: {resultData.FailedCount}";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error processing Excel data: {ex.Message}";
            }

            return response;
        }

        // ── Lab Registration ──────────────────────────────────────────────────────────

        public async Task<IResponse<LabOwnerIdDto>> CreateLabOwner(CreateLabOwnerDto dto, string idFrontImagePath, string idBackImagePath)
        {
            var response = new Response<LabOwnerIdDto>();
            try
            {
                var userId = dto.UserId;

                // Check if owner already exists for this user
                var existing = _labOwnerRepository.Where(o => o.UserId == userId).FirstOrDefault();
                if (existing != null)
                {
                    response.Data = new LabOwnerIdDto { LabOwnerId = existing.Id, UserId = userId, ProfileStatus = 1 };
                    response.Success = true;
                    response.MessageCode = 200;
                    return response;
                }

                var owner = new LabOwner
                {
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    IdNumber = dto.IdNumber,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Mobile1 = dto.Mobile1,
                    Mobile2 = dto.Mobile2,
                    UserId = userId,
                    RoleId = 1,
                    IdImageFront = ImagePathHelper.ToBlobImageUrl(idFrontImagePath),
                    IdImageBack = ImagePathHelper.ToBlobImageUrl(idBackImagePath),
                    LabId = 0,
                    BranchId = 0
                };

                await _labOwnerRepository.AddAsync(owner);
                _unitOfWork.Commit();

                response.Data = new LabOwnerIdDto { LabOwnerId = owner.Id, UserId = userId, ProfileStatus = 1 };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<LabOwnerIdDto>> CreateLabOwnerBackImg(int labOwnerId, string idBackImagePath)
        {
            var response = new Response<LabOwnerIdDto>();
            try
            {
                var owner = await _labOwnerRepository.GetByIdAsync(labOwnerId);
                if (owner == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                    return response;
                }

                owner.IdImageBack = ImagePathHelper.ToBlobImageUrl(idBackImagePath);
                _unitOfWork.Commit();

                response.Data = new LabOwnerIdDto { LabOwnerId = owner.Id, UserId = owner.UserId, ProfileStatus = 2 };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<LabInfoIdDto>> CreateLabInfo(CreateLabInfoDto dto, string logoPath)
        {
            var response = new Response<LabInfoIdDto>();
            try
            {
                var owner = await _labOwnerRepository.GetByIdAsync(dto.OwnerId);
                if (owner == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Lab owner not found";
                    return response;
                }

                var lab = new Labs
                {
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    Type = dto.Type,
                    Image = ImagePathHelper.ToBlobImageUrl(logoPath)
                };

                await _labsRepository.AddAsync(lab);
                _unitOfWork.Commit();

                var branch = new LabBranches
                {
                    LabId = lab.Id,
                    CityId = dto.CityId,
                    AreaId = dto.AreaId,
                    BranchAddress = dto.BranchAddress
                };

                await _labBranchesRepository.AddAsync(branch);

                // Link owner to lab and branch
                owner.LabId = lab.Id;
                owner.BranchId = branch.Id;
                _unitOfWork.Commit();

                response.Data = new LabInfoIdDto { LabId = lab.Id, BranchId = branch.Id, ProfileStatus = 3 };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<LabInfoIdDto>> UploadLabLogo(int labId, string logoPath)
        {
            var response = new Response<LabInfoIdDto>();
            try
            {
                var lab = await _labsRepository.GetByIdAsync(labId);
                if (lab == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Lab not found";
                    return response;
                }

                lab.Image = ImagePathHelper.ToBlobImageUrl(logoPath);
                _unitOfWork.Commit();

                response.Data = new LabInfoIdDto { LabId = labId, ProfileStatus = 3 };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetLabInfoDto>> GetLabInfo(int userId)
        {
            var response = new Response<GetLabInfoDto>();
            try
            {
                var owner = _labOwnerRepository.Where(o => o.UserId == userId).FirstOrDefault();
                if (owner == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Lab owner not found for this user";
                    return response;
                }

                var lab = await _labsRepository.GetByIdAsync(owner.LabId);
                if (lab == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Lab not found";
                    return response;
                }

                var branch = _labBranchesRepository.Where(b => b.LabId == lab.Id)
                    .Include(b => b.City).Include(b => b.Area).FirstOrDefault();

                response.Data = new GetLabInfoDto
                {
                    LabId = lab.Id,
                    BranchId = branch?.Id ?? 0,
                    Name = lab.Name,
                    NameAr = lab.NameAr,
                    Image = ImagePathHelper.ToBlobImageUrl(lab.Image),
                    Type = lab.Type,
                    BranchAddress = branch?.BranchAddress,
                    CityName = branch?.City?.Name,
                    AreaName = branch?.Area?.Name
                };

                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;
        }


    }
}

