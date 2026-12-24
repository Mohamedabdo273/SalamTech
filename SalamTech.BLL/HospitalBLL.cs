using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Hospital;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.BLL.Extensions;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class HospitalBLL : BaseBLL, IHospitalBLL
    {
        private const int HospitalTypeId = 2; // HealthEntityTypeId = Hospital
        private const string DefaultDoctorPassword = "Salamtak@2024"; // fixed initial password for doctors added via AddDoctorToHospital

        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<HealthEntity> _healthEntityRepo;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepo;
        private readonly IRepository<HealthEntityPhone> _healthEntityPhoneRepo;
        private readonly IRepository<HealthEntityService> _healthEntityServiceRepo;
        private readonly IRepository<HealthEntity_InsuranceCompanies> _insuranceRepo;
        private readonly IRepository<HospitalDepartment> _departmentRepo;
        private readonly IRepository<HospitalBranch> _branchRepo;
        private readonly IRepository<Doctor> _doctorRepo;
        private readonly IRepository<City> _cityRepo;
        private readonly IRepository<Area> _areaRepo;
        private readonly IUserBLL _userBLL;
        private readonly IRepository<Hospital_Owner> _hospitalOwnerRepo;
        private readonly IRepository<Hospital_Info> _hospitalInfoRepo;
        private readonly IRepository<DoctorWorkingDay> _doctorWorkingDayRepo;
        private readonly IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepo;
        private readonly IRepository<PatientAppointment> _appointmentRepo;
        private readonly IRepository<DoctorMedicalExaminationType> _doctorMedicalExaminationTypeRepo;
        private readonly IRepository<HealthEntityFeatures> _healthEntityFeaturesRepo;
        private readonly IRepository<HealthEntityGallery> _healthEntityGalleryRepo;
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepo;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IMapper _mapper;
        private readonly IRepository<Insurance_Companies> _insuranceCompaniesRepo;

        public HospitalBLL(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IRepository<HealthEntity> healthEntityRepo,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepo,
            IRepository<HealthEntityPhone> healthEntityPhoneRepo,
            IRepository<HealthEntityService> healthEntityServiceRepo,
            IRepository<HealthEntity_InsuranceCompanies> insuranceRepo,
            IRepository<HospitalDepartment> departmentRepo,
            IRepository<HospitalBranch> branchRepo,
            IRepository<Doctor> doctorRepo,
            IRepository<City> cityRepo,
            IRepository<Area> areaRepo,
            IUserBLL userBLL,
            IRepository<Hospital_Owner> hospitalOwnerRepo,
            IRepository<Hospital_Info> hospitalInfoRepo,
            IRepository<DoctorWorkingDay> doctorWorkingDayRepo,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepo,
            IRepository<PatientAppointment> appointmentRepo,
            IRepository<DoctorMedicalExaminationType> doctorMedicalExaminationTypeRepo,
            IRepository<HealthEntityFeatures> healthEntityFeaturesRepo,
            IRepository<HealthEntityGallery> healthEntityGalleryRepo,
            IRepository<User> userRepo,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepo,
            IDoctorBLL doctorBLL,
            IRepository<Insurance_Companies> insuranceCompaniesRepo) : base(mapper)
        {
            _mapper = mapper;
            _insuranceCompaniesRepo = insuranceCompaniesRepo;
            _unitOfWork = unitOfWork;
            _healthEntityRepo = healthEntityRepo;
            _healthEntityDoctorRepo = healthEntityDoctorRepo;
            _healthEntityPhoneRepo = healthEntityPhoneRepo;
            _healthEntityServiceRepo = healthEntityServiceRepo;
            _insuranceRepo = insuranceRepo;
            _departmentRepo = departmentRepo;
            _branchRepo = branchRepo;
            _doctorRepo = doctorRepo;
            _cityRepo = cityRepo;
            _areaRepo = areaRepo;
            _userBLL = userBLL;
            _hospitalOwnerRepo = hospitalOwnerRepo;
            _hospitalInfoRepo = hospitalInfoRepo;
            _doctorWorkingDayRepo = doctorWorkingDayRepo;
            _doctorWorkingDayTimeRepo = doctorWorkingDayTimeRepo;
            _appointmentRepo = appointmentRepo;
            _doctorMedicalExaminationTypeRepo = doctorMedicalExaminationTypeRepo;
            _healthEntityFeaturesRepo = healthEntityFeaturesRepo;
            _healthEntityGalleryRepo = healthEntityGalleryRepo;
            _userRepo = userRepo;
            _doctorSubSpecialistRepo = doctorSubSpecialistRepo;
            _doctorBLL = doctorBLL;
        }

        private async Task<int?> GetOrCreateDoctorMedicalExaminationTypeIdAsync(int doctorId, int? medicalExaminationTypeId)
        {
            if (!medicalExaminationTypeId.HasValue)
                return null;

            var existing = await _doctorMedicalExaminationTypeRepo
                .Where(m => m.DoctorId == doctorId && m.MedicalExaminationTypeId == medicalExaminationTypeId.Value)
                .FirstOrDefaultAsync();

            if (existing != null)
                return existing.Id;

            var created = new DoctorMedicalExaminationType
            {
                DoctorId = doctorId,
                MedicalExaminationTypeId = medicalExaminationTypeId.Value
            };
            await _doctorMedicalExaminationTypeRepo.AddAsync(created);
            _unitOfWork.Commit();

            return created.Id;
        }

        // ═══════════════════════════════════════════════════════════
        // Registration Flow
        // ═══════════════════════════════════════════════════════════

        public async Task<IResponse<OwnerIdDto>> CreateHospitalOwnerAsync(HospitalOwnerDTO dto, string idFrontPath, string idBackPath)
        {
            var response = new Response<OwnerIdDto>();
            try
            {
                var existing = _hospitalOwnerRepo.Where(o => o.UserID == dto.UserID).FirstOrDefault();
                if (existing != null)
                {
                    response.Data = new OwnerIdDto { OwnerID = existing.Id, ProfileStatus = 1 };
                    response.Success = true;
                    response.MessageCode = 200;
                    return response;
                }

                var owner = new Hospital_Owner
                {
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    IdNumber = dto.IdNumber,
                    IdImageFront = idFrontPath,
                    IdImageBack = idBackPath,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Mobile1 = dto.Mobile1,
                    Mobile2 = dto.Mobile2,
                    UserType = dto.UserType,
                    UserID = dto.UserID
                };

                _hospitalOwnerRepo.Add(owner);
                _unitOfWork.Commit();

                response.Data = new OwnerIdDto { OwnerID = owner.Id, ProfileStatus = 1 };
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

        /// <summary>The owner linked to this hospital's HealthEntity, via Hospital_Info.OwnerID.</summary>
        public async Task<IResponse<GetHospitalOwnerDto>> GetHospitalOwnerAsync(int hospitalId)
        {
            var response = new Response<GetHospitalOwnerDto>();
            try
            {
                var info = await _hospitalInfoRepo.Where(i => i.HealthEntityId == hospitalId).FirstOrDefaultAsync();
                if (info == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital info not found";
                    return response;
                }

                var owner = await _hospitalOwnerRepo.Where(o => o.Id == info.OwnerID).FirstOrDefaultAsync();
                if (owner == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital owner not found";
                    return response;
                }

                response.Data = new GetHospitalOwnerDto
                {
                    OwnerId = owner.Id,
                    Name = owner.Name,
                    NameAr = owner.NameAr,
                    IdNumber = owner.IdNumber,
                    IdImageFront = ImagePathHelper.ToBlobImageUrl(owner.IdImageFront),
                    IdImageBack = ImagePathHelper.ToBlobImageUrl(owner.IdImageBack),
                    Email = owner.Email,
                    Phone = owner.Phone,
                    Mobile1 = owner.Mobile1,
                    Mobile2 = owner.Mobile2,
                    UserType = owner.UserType,
                    UserID = owner.UserID
                };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<InfoIDDto>> CreateHospitalInfoAsync(HospitalInfoDTO dto, string taxCertImagePath)
        {
            var response = new Response<InfoIDDto>();
            try
            {
                var existing = _hospitalInfoRepo.Where(i => i.OwnerID == dto.OwnerID).FirstOrDefault();
                if (existing != null)
                {
                    response.Data = new InfoIDDto { InfoID = existing.Id, ProfileStatus = 2 };
                    response.Success = true;
                    response.MessageCode = 200;
                    return response;
                }

                var healthEntity = new HealthEntity
                {
                    HealthEntityTypeId = HospitalTypeId,
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    Email = dto.Email,
                    BioAr = dto.BioAr,
                    BioEn = dto.BioEn,
                    CityId = dto.CityId,
                    AreaId = dto.AreaId,
                    Address = dto.Address,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Inactive = false,
                    StatusId = 1,
                    CreatedDate = DateTime.Now,
                    Code = Guid.NewGuid()
                };
                _healthEntityRepo.Add(healthEntity);
                _unitOfWork.Commit();

                if (dto.Phones != null)
                    foreach (var phone in dto.Phones.Where(p => !string.IsNullOrWhiteSpace(p)))
                        _healthEntityPhoneRepo.Add(new HealthEntityPhone { HealthEntityId = healthEntity.Id, Phone = phone });

                if (dto.ServiceIds != null)
                    foreach (var sId in dto.ServiceIds)
                        _healthEntityServiceRepo.Add(new HealthEntityService { HealthEntityId = healthEntity.Id, ClinicServiceId = sId });

                if (dto.InsuranceIds != null)
                    foreach (var insId in dto.InsuranceIds.Where(i => !string.IsNullOrWhiteSpace(i)))
                        _insuranceRepo.Add(new HealthEntity_InsuranceCompanies { HealthEntityID = healthEntity.Id, InsCompanyID = insId });

                if (dto.Features != null)
                    foreach (var FeaturesId in dto.Features.Distinct())
                        _healthEntityFeaturesRepo.Add(new HealthEntityFeatures { HealthEntityID = healthEntity.Id, featureID = FeaturesId });


                _unitOfWork.Commit();

                var info = new Hospital_Info
                {
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    CommercialRecNo = dto.CommercialRecNo,
                    TaxCertificateNo = dto.TaxCertificateNo,
                    TaxCertificateImage1 = taxCertImagePath,
                    BioAr = dto.BioAr,
                    BioEn = dto.BioEn,
                    OwnerID = dto.OwnerID,
                    UserID = dto.UserID,
                    Code = Guid.NewGuid(),
                    Status = dto.Status,
                    HealthEntityId = healthEntity.Id
                };

                _hospitalInfoRepo.Add(info);
                _unitOfWork.Commit();

                response.Data = new InfoIDDto { InfoID = info.Id, HospitalID= healthEntity.Id, ProfileStatus = 2 };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalDto>> GetHospitalInfoByIdAsync(int infoId, string lang)
        {
            var response = new Response<GetHospitalDto>();
            try
            {
                var info = await _hospitalInfoRepo.Where(i => i.Id == infoId)
                    .Include(i => i.Owner)
                    .FirstOrDefaultAsync();

                if (info == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital not found";
                    return response;
                }

                HealthEntity he = null;
                if (info.HealthEntityId.HasValue)
                {
                    he = await _healthEntityRepo
                        .Where(h => h.Id == info.HealthEntityId.Value)
                        .Include(h => h.City)
                        .Include(h => h.Area)
                        .Include(h => h.HealthEntityPhones)
                        .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                        .FirstOrDefaultAsync();
                }

                var phones = he?.HealthEntityPhones?.Select(p => p.Phone).ToList();
                var services = he?.HealthEntityServices?.Select(s => lang == "ar" ? s.ClinicService?.NameAr : s.ClinicService?.Name).ToList();
                var insurance = await _insuranceRepo.Where(i => i.HealthEntityID == (he != null ? he.Id : 0)).Select(i => i.InsCompanyID).ToListAsync();

                // Load doctors linked directly to the hospital HealthEntity
                List<GetDepartmentDoctorDto> doctors = new();
                if (he != null)
                {
                    var links = (await _healthEntityDoctorRepo
                        .Where(h => h.HealthEntityId == he.Id)
                        .Include(h => h.Doctor).ThenInclude(d => d.Specialist)
                        .Include(h => h.Doctor).ThenInclude(d => d.SeniorityLevel)
                        .ToListAsync())
                        .Where(h => h.Inactive == false || h.Inactive == null)
                        .ToList();

                    doctors = links.Select(h => new GetDepartmentDoctorDto
                    {
                        HealthEntityDoctorId = h.Id,
                        DoctorId = h.DoctorId,
                        DoctorName = lang == "ar" ? h.Doctor?.FullNameAr : h.Doctor?.FullName,
                        DoctorNameAr = h.Doctor?.FullNameAr,
                        DoctorImage = ImagePathHelper.ToBlobImageUrl(h.Doctor?.Image),
                        SpecialistId = h.Doctor?.SpecialistId,
                        SpecialistName = lang == "ar" ? h.Doctor?.Specialist?.NameAr : h.Doctor?.Specialist?.Name,
                        SeniorityLevelId = h.Doctor?.SeniorityLevelId,
                        SeniorityLevelName = h.Doctor?.SeniorityLevel?.Name,
                        StatusId = h.StatusId
                    }).ToList();
                }

                response.Data = new GetHospitalDto
                {
                    HospitalInfoId = info.Id,
                    HospitalId = he?.Id ?? 0,
                    Name = info.Name,
                    NameAr = info.NameAr,
                    Logo = ImagePathHelper.ToBlobImageUrl(he?.Logo),
                    Email = he?.Email,
                    Address = he?.Address,
                    CityName = lang == "ar" ? he?.City?.NameAr : he?.City?.Name,
                    AreaName = lang == "ar" ? he?.Area?.NameAr : he?.Area?.Name,
                    Latitude = he?.Latitude,
                    Longitude = he?.Longitude,
                    Inactive = he?.Inactive ?? false,
                    StatusId = he?.StatusId,
                    Phones = phones,
                    Services = services,
                    Insurance = insurance,
                    Doctors = doctors
                };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        public async Task<IResponse<OwnerIdDto>> UpdateHospitalOwnerAsync(HospitalOwnerDTO dto, string idFrontPath, string idBackPath)
        {
            var response = new Response<OwnerIdDto>();
            try
            {
                var owner = await _hospitalOwnerRepo.Where(o => o.UserID == dto.UserID).FirstOrDefaultAsync();
                if (owner == null) { response.Success = false; response.MessageCode = 404; response.Message = "Owner not found"; return response; }

                owner.Name = dto.Name;
                owner.NameAr = dto.NameAr;
                owner.IdNumber = dto.IdNumber;
                owner.Email = dto.Email;
                owner.Phone = dto.Phone;
                owner.Mobile1 = dto.Mobile1;
                owner.Mobile2 = dto.Mobile2;
                if (!string.IsNullOrWhiteSpace(idFrontPath))
                    owner.IdImageFront = idFrontPath;
                if (!string.IsNullOrWhiteSpace(idBackPath))
                    owner.IdImageBack = idBackPath;

                _unitOfWork.Commit();

                response.Data = new OwnerIdDto { OwnerID = owner.Id, ProfileStatus = 1 };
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

        public async Task<IResponse<InfoIDDto>> UpdateHospitalInfoAsync(UpdateHospitalInfoDTO dto, string taxCertImagePath)
        {
            var response = new Response<InfoIDDto>();
            try
            {
                var info = await _hospitalInfoRepo.Where(i => i.HealthEntityId == dto.HealthEntityId).FirstOrDefaultAsync();
                if (info == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital info not found"; return response; }

                if (dto.Name != null) info.Name = dto.Name;
                if (dto.NameAr != null) info.NameAr = dto.NameAr;
                if (dto.CommercialRecNo != null) info.CommercialRecNo = dto.CommercialRecNo;
                if (dto.TaxCertificateNo != null) info.TaxCertificateNo = dto.TaxCertificateNo;
                if (dto.BioAr != null) info.BioAr = dto.BioAr;
                if (dto.BioEn != null) info.BioEn = dto.BioEn;
                if (dto.Status.HasValue) info.Status = dto.Status;
                if (!string.IsNullOrWhiteSpace(taxCertImagePath))
                    info.TaxCertificateImage1 = taxCertImagePath;

                // Update the hospital's HealthEntity (only the values that were sent)
                {
                    var he = await _healthEntityRepo
                        .Where(h => h.Id == dto.HealthEntityId && h.HealthEntityTypeId == HospitalTypeId)
                        .FirstOrDefaultAsync();
                    if (he == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital not found"; return response; }

                    if (dto.Name != null) he.Name = dto.Name;
                    if (dto.NameAr != null) he.NameAr = dto.NameAr;
                    if (dto.Email != null) he.Email = dto.Email;
                    if (dto.BioAr != null) he.BioAr = dto.BioAr;
                    if (dto.BioEn != null) he.BioEn = dto.BioEn;
                    if (dto.CityId.HasValue) he.CityId = dto.CityId;
                    if (dto.AreaId.HasValue) he.AreaId = dto.AreaId;
                    if (dto.Address != null) he.Address = dto.Address;
                    if (dto.Latitude != null) he.Latitude = dto.Latitude;
                    if (dto.Longitude != null) he.Longitude = dto.Longitude;

                    // Lists are replaced only when sent
                    if (dto.Phones != null)
                    {
                        foreach (var p in await _healthEntityPhoneRepo.Where(x => x.HealthEntityId == he.Id).ToListAsync())
                            _healthEntityPhoneRepo.Delete(p);
                        foreach (var phone in dto.Phones.Where(p => !string.IsNullOrWhiteSpace(p)))
                            _healthEntityPhoneRepo.Add(new HealthEntityPhone { HealthEntityId = he.Id, Phone = phone });
                    }

                    if (dto.ServiceIds != null)
                    {
                        foreach (var s in await _healthEntityServiceRepo.Where(x => x.HealthEntityId == he.Id).ToListAsync())
                            _healthEntityServiceRepo.Delete(s);
                        foreach (var sId in dto.ServiceIds.Distinct())
                            _healthEntityServiceRepo.Add(new HealthEntityService { HealthEntityId = he.Id, ClinicServiceId = sId });
                    }

                    if (dto.InsuranceIds != null)
                    {
                        foreach (var i in await _insuranceRepo.Where(x => x.HealthEntityID == he.Id).ToListAsync())
                            _insuranceRepo.Delete(i);
                        foreach (var insId in dto.InsuranceIds.Where(i => !string.IsNullOrWhiteSpace(i)))
                            _insuranceRepo.Add(new HealthEntity_InsuranceCompanies { HealthEntityID = he.Id, InsCompanyID = insId });
                    }

                    if (dto.Features != null)
                    {
                        foreach (var f in await _healthEntityFeaturesRepo.Where(x => x.HealthEntityID == he.Id).ToListAsync())
                            _healthEntityFeaturesRepo.Delete(f);
                        foreach (var featureId in dto.Features.Distinct())
                            _healthEntityFeaturesRepo.Add(new HealthEntityFeatures { HealthEntityID = he.Id, featureID = featureId });
                    }
                }

                _unitOfWork.Commit();

                response.Data = new InfoIDDto { InfoID = info.Id, ProfileStatus = 2 };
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

        public async Task<IResponse<bool>> UpdateHospitalInfoImageAsync(int infoId, string taxCertImagePath)
        {
            var response = new Response<bool>();
            try
            {
                var info = await _hospitalInfoRepo.GetByIdAsync(infoId);
                if (info == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital info not found"; return response; }

                info.TaxCertificateImage1 = taxCertImagePath;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalDashboardDto>> GetHospitalDashboardAsync(int hospitalInfoId, string lang)
        {
            var response = new Response<GetHospitalDashboardDto>();
            try
            {
                var info = await _hospitalInfoRepo.Where(i => i.Id == hospitalInfoId).FirstOrDefaultAsync();
                if (info == null || info.HealthEntityId == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital not found";
                    return response;
                }

                var healthEntityId = info.HealthEntityId.Value;

                var he = await _healthEntityRepo
                    .Where(h => h.Id == healthEntityId)
                    .Include(h => h.City)
                    .Include(h => h.Area)
                    .FirstOrDefaultAsync();

                // Doctors linked directly to hospital
                var allLinks = await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == healthEntityId)
                    .ToListAsync();
                var totalDoctors = allLinks.Count(h => !h.Inactive);

                // Clinics linked to this hospital via Hospital_InfoID
                var clinics = await _healthEntityRepo
                    .Where(h => h.Hospital_InfoID == hospitalInfoId && (h.Inactive == null || h.Inactive == false))
                    .ToListAsync();
                var totalClinics = clinics.Count;

                // Appointments across all clinics
                var clinicIds = clinics.Select(c => c.Id).ToList();
                var today = DateTime.Now.Date;

                var appsQuery = _healthEntityDoctorRepo
                    .Where(h => clinicIds.Contains(h.HealthEntityId))
                    .SelectMany(h => h.DoctorWorkingDays)
                    .SelectMany(w => w.DoctorWorkingDayTimes)
                    .SelectMany(t => t.PatientAppointments);

                var totalApps = await appsQuery.CountAsync();
                var todayApps = await appsQuery.Where(a => a.AppointmentDate.Date == today).CountAsync();
                var upcomingApps = await appsQuery.Where(a => a.AppointmentDate.Date > today && (a.IsCancel == null || a.IsCancel == false)).CountAsync();

                response.Data = new GetHospitalDashboardDto
                {
                    HospitalId = hospitalInfoId,
                    Name = he?.Name,
                    NameAr = he?.NameAr,
                    Logo = ImagePathHelper.ToBlobImageUrl(he?.Logo),
                    Address = he?.Address,
                    CityName = lang == "ar" ? he?.City?.NameAr : he?.City?.Name,
                    AreaName = lang == "ar" ? he?.Area?.NameAr : he?.Area?.Name,
                    TotalDoctors = totalDoctors,
                    TotalClinics = totalClinics,
                    TodayAppointmentCount = todayApps,
                    TotalAppointmentCount = totalApps,
                    UpComingAppointmentCount = upcomingApps
                };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Hospital CRUD
        // ═══════════════════════════════════════════════════════════

        public async Task<IResponse<GetHospitalDto>> CreateHospitalAsync(CreateHospitalDto dto)
        {
            var response = new Response<GetHospitalDto>();
            try
            {
                var hospital = new HealthEntity
                {
                    HealthEntityTypeId = HospitalTypeId,
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    Email = dto.Email,
                    CountryId = dto.CountryId ?? 1,
                    CityId = dto.CityId,
                    AreaId = dto.AreaId,
                    SubAreaID = dto.SubAreaID,
                    Address = dto.Address,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Street = dto.Street,
                    Inactive = false,
                    StatusId = dto.StatusId,
                    CreatedDate = DateTime.Now
                };

                _healthEntityRepo.Add(hospital);
                _unitOfWork.Commit();

                // Phones
                if (dto.Phones?.Any() == true)
                    foreach (var phone in dto.Phones)
                        _healthEntityPhoneRepo.Add(new HealthEntityPhone { HealthEntityId = hospital.Id, Phone = phone });

                // Services
                if (dto.ServiceIds?.Any() == true)
                    foreach (var sId in dto.ServiceIds)
                        _healthEntityServiceRepo.Add(new HealthEntityService { HealthEntityId = hospital.Id, ClinicServiceId = sId });

                // Insurance
                if (dto.InsuranceIds?.Any() == true)
                    foreach (var insId in dto.InsuranceIds)
                        _insuranceRepo.Add(new HealthEntity_InsuranceCompanies { HealthEntityID = hospital.Id, InsCompanyID = insId });

                _unitOfWork.Commit();

                response.Data = await BuildHospitalDtoAsync(hospital, "ar");
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalDto>> UpdateHospitalAsync(UpdateHospitalDto dto)
        {
            var response = new Response<GetHospitalDto>();
            try
            {
                var hospital = await _healthEntityRepo.Where(h => h.Id == dto.HospitalId && h.HealthEntityTypeId == HospitalTypeId).FirstOrDefaultAsync();
                if (hospital == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital not found"; return response; }

                hospital.Name = dto.Name;
                hospital.NameAr = dto.NameAr;
                hospital.Email = dto.Email;
                hospital.CityId = dto.CityId;
                hospital.AreaId = dto.AreaId;
                hospital.SubAreaID = dto.SubAreaID;
                hospital.Address = dto.Address;
                hospital.Latitude = dto.Latitude;
                hospital.Longitude = dto.Longitude;
                hospital.Street = dto.Street;
                hospital.Inactive = dto.Inactive;
                hospital.StatusId = dto.StatusId;

                // Phones - replace
                var oldPhones = _healthEntityPhoneRepo.Where(p => p.HealthEntityId == dto.HospitalId).ToList();
                foreach (var p in oldPhones) _healthEntityPhoneRepo.Delete(p);
                if (dto.Phones?.Any() == true)
                    foreach (var phone in dto.Phones)
                        _healthEntityPhoneRepo.Add(new HealthEntityPhone { HealthEntityId = hospital.Id, Phone = phone });

                // Services - replace
                var oldServices = _healthEntityServiceRepo.Where(s => s.HealthEntityId == dto.HospitalId).ToList();
                foreach (var s in oldServices) _healthEntityServiceRepo.Delete(s);
                if (dto.ServiceIds?.Any() == true)
                    foreach (var sId in dto.ServiceIds)
                        _healthEntityServiceRepo.Add(new HealthEntityService { HealthEntityId = hospital.Id, ClinicServiceId = sId });

                // Insurance - replace
                var oldIns = _insuranceRepo.Where(i => i.HealthEntityID == dto.HospitalId).ToList();
                foreach (var i in oldIns) _insuranceRepo.Delete(i);
                if (dto.InsuranceIds?.Any() == true)
                    foreach (var insId in dto.InsuranceIds)
                        _insuranceRepo.Add(new HealthEntity_InsuranceCompanies { HealthEntityID = hospital.Id, InsCompanyID = insId });

                _unitOfWork.Commit();

                response.Data = await BuildHospitalDtoAsync(hospital, "ar");
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalDto>> GetHospitalByIdAsync(int hospitalId, string lang)
        {
            var response = new Response<GetHospitalDto>();
            try
            {
                var hospital = await _healthEntityRepo
                    .Where(h => h.Id == hospitalId && h.HealthEntityTypeId == HospitalTypeId)
                    .Include(h => h.City).Include(h => h.Area)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .FirstOrDefaultAsync();

                if (hospital == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital not found"; return response; }

                response.Data = await BuildHospitalDtoAsync(hospital, lang);
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetHospitalDto>>> GetAllHospitalsAsync(string lang, int? cityId, int? areaId, string searchByName, int? specialistId = null)
        {
            var response = new Response<List<GetHospitalDto>>();
            try
            {
                var query = _healthEntityRepo.GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == HospitalTypeId && h.StatusId == 1);

                if (cityId.HasValue) query = query.Where(h => h.CityId == cityId);
                if (areaId.HasValue) query = query.Where(h => h.AreaId == areaId);
                if (!string.IsNullOrWhiteSpace(searchByName))
                    query = query.Where(h => h.Name.Contains(searchByName) || h.NameAr.Contains(searchByName));
                if (specialistId.HasValue)
                    query = query.Where(h => h.HealthEntityDoctors.Any(hed =>
                        hed.Doctor != null &&
                        hed.Doctor.SpecialistId == specialistId.Value));

                var hospitals = await query
                    .Include(h => h.City).Include(h => h.Area)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .OrderBy(h => h.Name)
                    .ToListAsync();

                var result = new List<GetHospitalDto>();
                foreach (var h in hospitals)
                    result.Add(await BuildHospitalDtoAsync(h, lang));

                response.Data = result;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Departments
        // ═══════════════════════════════════════════════════════════

        public async Task<IResponse<GetHospitalDepartmentDto>> CreateDepartmentAsync(CreateHospitalDepartmentDto dto)
        {
            var response = new Response<GetHospitalDepartmentDto>();
            try
            {
                var dept = new HospitalDepartment
                {
                    HealthEntityId = dto.HospitalId,
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    SpecialistId = dto.SpecialistId,
                    Description = dto.Description,
                    DescriptionAr = dto.DescriptionAr,
                    IsActive = true,
                    StatusId = dto.StatusId,
                    CreatedDate = DateTime.Now 
                };

                _departmentRepo.Add(dept);
                _unitOfWork.Commit();

                response.Data = await BuildDepartmentDtoAsync(dept, "ar");
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalDepartmentDto>> UpdateDepartmentAsync(UpdateHospitalDepartmentDto dto)
        {
            var response = new Response<GetHospitalDepartmentDto>();
            try
            {
                var dept = await _departmentRepo.Where(d => d.Id == dto.DepartmentId).FirstOrDefaultAsync();
                if (dept == null) { response.Success = false; response.MessageCode = 404; response.Message = "Department not found"; return response; }

                dept.Name = dto.Name;
                dept.NameAr = dto.NameAr;
                dept.SpecialistId = dto.SpecialistId;
                dept.Description = dto.Description;
                dept.DescriptionAr = dto.DescriptionAr;
                dept.IsActive = dto.IsActive;
                dept.StatusId = dto.StatusId;

                _unitOfWork.Commit();

                response.Data = await BuildDepartmentDtoAsync(dept, "ar");
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetHospitalDepartmentDto>>> GetDepartmentsByHospitalAsync(int hospitalId, string lang)
        {
            var response = new Response<List<GetHospitalDepartmentDto>>();
            try
            {
                var depts = await _departmentRepo
                    .Where(d => d.HealthEntityId == hospitalId && d.IsActive)
                    .Include(d => d.Specialist)
                    .Include(d => d.HealthEntityDoctors).ThenInclude(hed => hed.Doctor)
                    .OrderBy(d => d.NameAr)
                    .ToListAsync();

                var result = new List<GetHospitalDepartmentDto>();
                foreach (var d in depts)
                    result.Add(await BuildDepartmentDtoAsync(d, lang));

                response.Data = result;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> DeleteDepartmentAsync(int departmentId)
        {
            var response = new Response<bool>();
            try
            {
                var dept = await _departmentRepo.Where(d => d.Id == departmentId).FirstOrDefaultAsync();
                if (dept == null) { response.Success = false; response.MessageCode = 404; response.Message = "Department not found"; return response; }

                dept.IsActive = false;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Branches
        // ═══════════════════════════════════════════════════════════

        private static GetHospitalBranchDto ToBranchDto(HospitalBranch b, string lang)
        {
            return new GetHospitalBranchDto
            {
                BranchId = b.Id,
                HospitalId = b.HealthEntityId,
                Name = b.Name,
                NameAr = b.NameAr,
                CityId = b.CityId,
                CityName = lang == "ar" ? b.City?.NameAr : b.City?.Name,
                AreaId = b.AreaId,
                AreaName = lang == "ar" ? b.Area?.NameAr : b.Area?.Name,
                Address = b.Address,
                Latitude = b.Latitude,
                Longitude = b.Longitude,
                Phone = b.Phone,
                IsMain = b.IsMain,
                IsActive = b.IsActive
            };
        }

        /// <summary>Keeps a single main branch per hospital.</summary>
        private async Task ClearMainBranchAsync(int hospitalId, int exceptBranchId)
        {
            var others = await _branchRepo
                .Where(b => b.HealthEntityId == hospitalId && b.IsMain && b.Id != exceptBranchId)
                .ToListAsync();
            foreach (var other in others)
                other.IsMain = false;
        }

        public async Task<IResponse<GetHospitalBranchDto>> CreateBranchAsync(CreateHospitalBranchDto dto, string lang)
        {
            var response = new Response<GetHospitalBranchDto>();
            try
            {
                var hospital = await _healthEntityRepo
                    .Where(h => h.Id == dto.HospitalId && h.HealthEntityTypeId == HospitalTypeId)
                    .FirstOrDefaultAsync();
                if (hospital == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital not found"; return response; }

                var branch = new HospitalBranch
                {
                    HealthEntityId = dto.HospitalId,
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    CityId = dto.CityId,
                    AreaId = dto.AreaId,
                    Address = dto.Address,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Phone = dto.Phone,
                    IsMain = dto.IsMain,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };

                if (dto.IsMain)
                    await ClearMainBranchAsync(dto.HospitalId, 0);

                _branchRepo.Add(branch);
                _unitOfWork.Commit();

                var saved = await _branchRepo.Where(b => b.Id == branch.Id)
                    .Include(b => b.City).Include(b => b.Area)
                    .FirstOrDefaultAsync();

                response.Data = ToBranchDto(saved ?? branch, lang);
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalBranchDto>> UpdateBranchAsync(UpdateHospitalBranchDto dto, string lang)
        {
            var response = new Response<GetHospitalBranchDto>();
            try
            {
                var branch = await _branchRepo.Where(b => b.Id == dto.BranchId).FirstOrDefaultAsync();
                if (branch == null) { response.Success = false; response.MessageCode = 404; response.Message = "Branch not found"; return response; }

                branch.Name = dto.Name;
                branch.NameAr = dto.NameAr;
                branch.CityId = dto.CityId;
                branch.AreaId = dto.AreaId;
                branch.Address = dto.Address;
                branch.Latitude = dto.Latitude;
                branch.Longitude = dto.Longitude;
                branch.Phone = dto.Phone;
                branch.IsMain = dto.IsMain;
                branch.IsActive = dto.IsActive;

                if (dto.IsMain)
                    await ClearMainBranchAsync(branch.HealthEntityId, branch.Id);

                _unitOfWork.Commit();

                var saved = await _branchRepo.Where(b => b.Id == branch.Id)
                    .Include(b => b.City).Include(b => b.Area)
                    .FirstOrDefaultAsync();

                response.Data = ToBranchDto(saved ?? branch, lang);
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetHospitalBranchDto>>> GetBranchesByHospitalAsync(int hospitalId, string lang)
        {
            var response = new Response<List<GetHospitalBranchDto>>();
            try
            {
                var branches = await _branchRepo
                    .Where(b => b.HealthEntityId == hospitalId && b.IsActive)
                    .Include(b => b.City).Include(b => b.Area)
                    .OrderByDescending(b => b.IsMain).ThenBy(b => b.NameAr)
                    .ToListAsync();

                response.Data = branches.Select(b => ToBranchDto(b, lang)).ToList();
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> DeleteBranchAsync(int branchId)
        {
            var response = new Response<bool>();
            try
            {
                var branch = await _branchRepo.Where(b => b.Id == branchId).FirstOrDefaultAsync();
                if (branch == null) { response.Success = false; response.MessageCode = 404; response.Message = "Branch not found"; return response; }

                branch.IsActive = false;
                branch.IsMain = false;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Doctors
        // ═══════════════════════════════════════════════════════════

        /// <summary>Full doctor edit by DoctorId (hospital admin). Every field is optional and only
        /// applied when sent; DoctorSubSpecialist replaces the whole list when sent (empty list clears it).</summary>
        public async Task<IResponse<bool>> UpdateDoctorByIdAsync(UpdateDoctorByIdDto dto, string imageUrl, string lang)
        {
            var response = new Response<bool>();
            try
            {
                var doctor = await _doctorRepo
                    .Where(d => d.Id == dto.DoctorId)
                    .Include(d => d.DoctorSubSpecialists)
                    .FirstOrDefaultAsync();

                if (doctor == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = lang == "ar" ? "الطبيب غير موجود" : "Doctor not found";
                    return response;
                }

                if (dto.FullName != null) doctor.FullName = dto.FullName;
                if (dto.FullNameAr != null) doctor.FullNameAr = dto.FullNameAr;
                if (dto.GenderId.HasValue) doctor.GenderId = dto.GenderId.Value;
                if (dto.SpecialistId.HasValue) doctor.SpecialistId = dto.SpecialistId;
                if (dto.SeniorityLevelId.HasValue) doctor.SeniorityLevelId = dto.SeniorityLevelId;
                if (dto.Birthday.HasValue) doctor.Birthday = dto.Birthday;
                if (dto.NationalityId.HasValue) doctor.NationalityId = dto.NationalityId.Value;
                if (dto.NationalId != null) doctor.NationalId = dto.NationalId;
                if (dto.SyndicateId != null) doctor.SyndicateId = dto.SyndicateId;
                if (dto.LicenseNumber != null) doctor.LicenseNumber = dto.LicenseNumber;
                if (dto.FacebookAccount != null) doctor.FacebookAccount = dto.FacebookAccount;
                if (dto.Website != null) doctor.Website = dto.Website;
                if (dto.DoctorInfo != null) doctor.DoctorInfo = dto.DoctorInfo;
                if (dto.DoctorInfoAr != null) doctor.DoctorInfoAr = dto.DoctorInfoAr;
                if (dto.NickName != null) doctor.NickName = dto.NickName;
                if (dto.NickNameAr != null) doctor.NickNameAr = dto.NickNameAr;
                if (dto.StatusId.HasValue) doctor.StatusId = dto.StatusId.Value;
                if (!string.IsNullOrWhiteSpace(imageUrl)) doctor.Image = imageUrl;
                doctor.UpdatedDate = DateTime.Now;

                // Linked user account (phone/email)
                if (!string.IsNullOrWhiteSpace(dto.Phone) || !string.IsNullOrWhiteSpace(dto.Email))
                {
                    var user = await _userRepo.GetByIdAsync(doctor.UserId);
                    if (user != null)
                    {
                        if (!string.IsNullOrWhiteSpace(dto.Phone)) user.Phone = dto.Phone;
                        if (!string.IsNullOrWhiteSpace(dto.Email)) user.Email = dto.Email;
                    }
                }

                // Sub-specialists: replace the whole list only when sent
                if (dto.DoctorSubSpecialist != null)
                {
                    foreach (var existing in doctor.DoctorSubSpecialists.ToList())
                        _doctorSubSpecialistRepo.Delete(existing);

                    foreach (var subSpecialistId in dto.DoctorSubSpecialist.Distinct())
                        _doctorSubSpecialistRepo.Add(new DoctorSubSpecialist { DoctorId = doctor.Id, SubSpecialistId = subSpecialistId });
                }

                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<int>> AddDoctorToDepartmentAsync(AddDoctorToDepartmentDto dto)
        {
            var response = new Response<int>();
            try
            {
                // 0) Validate the clinic (if sent) before creating anything
                if (dto.ClinicId.HasValue && !await IsClinicOfHospitalAsync(dto.ClinicId.Value, dto.HospitalId))
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = "Clinic not found in this hospital";
                    return response;
                }

                // 1) Create User account
                var userResult = await _userBLL.Create(new CreateUserDto
                {
                    Phone = dto.Phone,
                    Password = DefaultDoctorPassword,
                    Email = dto.Email,
                    Name = dto.FullName,
                    UserTypeId = 2 // Doctor
                }, true);

                if (!userResult.Success || userResult.Data == null)
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = userResult.Message ?? "Failed to create user account";
                    return response;
                }

                // 2) Create Doctor
                var doctor = new Doctor
                {
                    UserId = userResult.Data.Id,
                    Code = Guid.NewGuid().ToString(),
                    FullName = dto.FullName,
                    FullNameAr = dto.FullNameAr,
                    GenderId = dto.GenderId,
                    Birthday = dto.Birthday,
                    SpecialistId = dto.SpecialistId,
                    SeniorityLevelId = dto.SeniorityLevelId,
                    NationalId = dto.NationalId,
                    SyndicateId = dto.SyndicateId,
                    LicenseNumber = dto.LicenseNumber,
                    DoctorInfo = dto.DoctorInfo,
                    DoctorInfoAr = dto.DoctorInfoAr,
                    Image = "",
                    NationalityId = 1,
                    StatusId = dto.StatusId,
                    ProfileStatus = 4,
                    CreatedDate = DateTime.Now
                };

                if (dto.DoctorSubSpecialist != null)
                {
                    for (int i = 0; i < dto.DoctorSubSpecialist.Count; i++)
                    {
                        doctor.DoctorSubSpecialists.Add(new DoctorSubSpecialist
                        {
                            SubSpecialistId = dto.DoctorSubSpecialist[i]
                        });
                    }
                }

                _doctorRepo.Add(doctor);
                _unitOfWork.Commit();

                // 3) Link Doctor to Hospital HealthEntity
                var link = new HealthEntityDoctor
                {
                    HealthEntityId = dto.HospitalId,
                    DoctorId = doctor.Id,
                    Inactive = false,
                    StatusId = dto.StatusId
                };

                _healthEntityDoctorRepo.Add(link);

                // 4) Link Doctor to the hospital clinic (if sent)
                if (dto.ClinicId.HasValue)
                {
                    _healthEntityDoctorRepo.Add(new HealthEntityDoctor
                    {
                        HealthEntityId = dto.ClinicId.Value,
                        DoctorId = doctor.Id,
                        Inactive = false,
                        StatusId = dto.StatusId
                    });
                }
                _unitOfWork.Commit();

                response.Data = doctor.Id;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> RemoveDoctorFromDepartmentAsync(int healthEntityDoctorId)
        {
            var response = new Response<bool>();
            try
            {
                var link = await _healthEntityDoctorRepo.Where(h => h.Id == healthEntityDoctorId).FirstOrDefaultAsync();
                if (link == null) { response.Success = false; response.MessageCode = 404; response.Message = "Not found"; return response; }

                link.Inactive = true;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> RemoveDoctorFromHospitalAsync(int hospitalId, int doctorId)
        {
            var response = new Response<bool>();
            try
            {
                var link = await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == hospitalId && h.DoctorId == doctorId)
                    .FirstOrDefaultAsync();

                if (link == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Doctor is not linked to this hospital";
                    return response;
                }

                link.Inactive = true;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetDepartmentDoctorDto>>> GetDoctorsByDepartmentAsync(int hospitalId, string lang)
        {
            var response = new Response<List<GetDepartmentDoctorDto>>();
            try
            {
                var doctors = (await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == hospitalId)
                    .Include(h => h.Doctor).ThenInclude(d => d.Specialist)
                    .Include(h => h.Doctor).ThenInclude(d => d.SeniorityLevel)
                    .Include(h => h.Doctor).ThenInclude(d => d.DoctorSubSpecialists).ThenInclude(ds => ds.SubSpecialist)
                    .Include(h => h.Doctor).ThenInclude(d => d.DoctorRates)
                    .ToListAsync())
                    .Where(h => !h.Inactive)
                    .ToList();

                response.Data = doctors.Select(h => new GetDepartmentDoctorDto
                {
                    HealthEntityDoctorId = h.Id,
                    DoctorId = h.DoctorId,
                    DoctorName = h.Doctor?.FullName,
                    DoctorNameAr = h.Doctor?.FullNameAr,
                    DoctorImage = h.Doctor?.Image,
                    SpecialistId = h.Doctor?.SpecialistId,
                    SpecialistName = lang == "ar" ? h.Doctor?.Specialist?.NameAr : h.Doctor?.Specialist?.Name,
                    SubSpecialistName = h.Doctor?.DoctorSubSpecialists?
                        .Select(ds => lang == "ar" ? ds.SubSpecialist?.NameAr : ds.SubSpecialist?.Name)
                        .ToList(),
                    SeniorityLevelId = h.Doctor?.SeniorityLevelId,
                    SeniorityLevelName = lang == "ar" ? h.Doctor?.SeniorityLevel?.NameAr : h.Doctor?.SeniorityLevel?.Name,
                    AvgRate = 8,
                    RateCount = h.Doctor?.DoctorRates?.Count ?? 0
                }).ToList();

                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Clinics
        // ═══════════════════════════════════════════════════════════

        public async Task<IResponse<GetDoctorClinicIdDto>> CreateHospitalClinicAsync(CreateHospitalClinicDto dto, string logoPath, int userId)
        {
            var response = new Response<GetDoctorClinicIdDto>();
            try
            {
                int? hospitalInfoId = null;
                if (dto.HospitalId.HasValue)
                {
                    var hospitalInfo = await _hospitalInfoRepo
                        .Where(i => i.HealthEntityId == dto.HospitalId.Value)
                        .FirstOrDefaultAsync();
                    hospitalInfoId = hospitalInfo?.Id;
                }
                else if (dto.DoctorId.HasValue)
                {
                    // Get Hospital_InfoID from the doctor's hospital link
                    var doctorLinks = await _healthEntityDoctorRepo
                        .Where(h => h.DoctorId == dto.DoctorId.Value && !h.Inactive)
                        .Select(h => h.HealthEntityId)
                        .ToListAsync();
                    var hospitalInfo = await _hospitalInfoRepo
                        .Where(i => i.HealthEntityId.HasValue && doctorLinks.Contains(i.HealthEntityId.Value))
                        .FirstOrDefaultAsync();
                    hospitalInfoId = hospitalInfo?.Id;
                }

                if (hospitalInfoId == null)
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = "Hospital not found. Send a valid HospitalId (or a DoctorId already linked to a hospital).";
                    return response;
                }

                var clinic = new HealthEntity
                {
                    HealthEntityTypeId = HospitalTypeId,
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    Email = dto.Email,
                    Hospital_InfoID = hospitalInfoId,
                    Logo = logoPath,
                    FixedFee = dto.FixedFee,
                    BioEn = dto.InfoEn,
                    BioAr = dto.InfoAr,
                    Inactive = false,
                    StatusId = 4,
                    CreatedDate = DateTime.Now,
                    Code = Guid.NewGuid()
                };

                _healthEntityRepo.Add(clinic);
                _unitOfWork.Commit();

                if (dto.Phones?.Any() == true)
                    foreach (var phone in dto.Phones)
                        _healthEntityPhoneRepo.Add(new HealthEntityPhone { HealthEntityId = clinic.Id, Phone = phone });

                if (dto.FeatureIds?.Any() == true)
                    foreach (var featureId in dto.FeatureIds.Distinct())
                        _healthEntityFeaturesRepo.Add(new HealthEntityFeatures { HealthEntityID = clinic.Id, featureID = featureId });

                if (dto.ServiceIds?.Any() == true)
                    foreach (var serviceId in dto.ServiceIds.Distinct())
                        _healthEntityServiceRepo.Add(new HealthEntityService { HealthEntityId = clinic.Id, ClinicServiceId = serviceId });

                if (dto.DoctorId.HasValue)
                {
                    _healthEntityDoctorRepo.Add(new HealthEntityDoctor
                    {
                        HealthEntityId = clinic.Id,
                        DoctorId = dto.DoctorId.Value,
                        Inactive = false,
                        StatusId = 4
                    });
                }

                _unitOfWork.Commit();

                response.Data = new GetDoctorClinicIdDto { ClinicId = clinic.Id };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        /// <summary>Adds a clinic to a hospital using the same input as DoctorClinic/CreateDoctorClinic
        /// (hospitalId = the hospital's HealthEntity id). Doctors are added afterwards with AddDoctorToClinic.</summary>
        public async Task<IResponse<GetDoctorClinicIdDto>> AddClinicToHospitalAsync(CreateHealthEntityDoctorDto dto, int hospitalId, string logoPath)
        {
            var response = new Response<GetDoctorClinicIdDto>();
            var validation = new Validation.DoctorHealthEntityDtoValidation().Validate(dto);
            if (!validation.IsValid)
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = string.Join(",", validation.Errors.Select(e => e.ErrorMessage));
                return response;
            }

            try
            {
                var hospitalInfo = await _hospitalInfoRepo.Where(i => i.HealthEntityId == hospitalId).FirstOrDefaultAsync();
                if (hospitalInfo == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital not found";
                    return response;
                }

                var clinic = _mapper.Map<HealthEntity>(dto);
                clinic.HealthEntityTypeId = HospitalTypeId;
                clinic.Hospital_InfoID = hospitalInfo.Id;
                clinic.Poly_infoID = null;
                clinic.Logo = ImagePathHelper.ToBlobImageUrl(logoPath);
                clinic.Inactive = false;
                clinic.IsApproved = true;
                clinic.StatusId = 4;
                clinic.CreatedDate = DateTime.Now;
                if (clinic.Code == Guid.Empty)
                    clinic.Code = Guid.NewGuid();

                if (dto.HealthEntityPhoneDtos != null)
                    foreach (var phone in dto.HealthEntityPhoneDtos.Where(p => !string.IsNullOrWhiteSpace(p)))
                        clinic.HealthEntityPhones.Add(new HealthEntityPhone { Phone = phone });

                if (dto.HealthEntityFeaturesDtos != null)
                    foreach (var featureId in dto.HealthEntityFeaturesDtos.Distinct())
                        clinic.HealthEntityFeatures.Add(new HealthEntityFeatures { featureID = featureId });

                if (dto.HealthEntityServiceDtos != null)
                    foreach (var serviceId in dto.HealthEntityServiceDtos.Distinct())
                        clinic.HealthEntityServices.Add(new HealthEntityService { ClinicServiceId = serviceId });

                _healthEntityRepo.Add(clinic);
                _unitOfWork.Commit();

                if (dto.insurance_CompaniesID != null)
                {
                    for (int i = 0; i < dto.insurance_CompaniesID.Count; i++)
                    {
                        var insId = dto.insurance_CompaniesID[i];
                        if (string.IsNullOrWhiteSpace(insId)) continue;

                        if (!await _insuranceCompaniesRepo.Where(c => c.ID == insId).AnyAsync())
                        {
                            _insuranceCompaniesRepo.Add(new Insurance_Companies
                            {
                                ID = insId,
                                Name = dto.insurance_CompaniesNames != null && i < dto.insurance_CompaniesNames.Count ? dto.insurance_CompaniesNames[i] : null
                            });
                            _unitOfWork.Commit();
                        }
                        _insuranceRepo.Add(new HealthEntity_InsuranceCompanies { HealthEntityID = clinic.Id, InsCompanyID = insId });
                    }
                    _unitOfWork.Commit();
                }

                response.Data = _mapper.Map<GetDoctorClinicIdDto>(clinic);
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        /// <summary>True when the clinic is a clinic of this hospital (hospitalId = the hospital's HealthEntity id).</summary>
        private async Task<bool> IsClinicOfHospitalAsync(int clinicId, int hospitalId)
        {
            var hospitalInfo = await _hospitalInfoRepo.Where(i => i.HealthEntityId == hospitalId).FirstOrDefaultAsync();
            if (hospitalInfo == null) return false;
            return await _healthEntityRepo.Where(h => h.Id == clinicId && h.Hospital_InfoID == hospitalInfo.Id).AnyAsync();
        }

        /// <summary>Links an existing hospital doctor to one of the hospital's clinics (a clinic can have many doctors).
        /// Returns the HealthEntityDoctor id.</summary>
        public async Task<IResponse<int>> AssignDoctorToHospitalClinicAsync(AssignDoctorToHospitalClinicDto dto)
        {
            var response = new Response<int>();
            try
            {
                var clinic = await _healthEntityRepo.Where(h => h.Id == dto.ClinicId).FirstOrDefaultAsync();
                var hospitalInfo = clinic?.Hospital_InfoID == null
                    ? null
                    : await _hospitalInfoRepo.Where(i => i.Id == clinic.Hospital_InfoID).FirstOrDefaultAsync();
                if (hospitalInfo?.HealthEntityId == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital clinic not found";
                    return response;
                }

                var isHospitalDoctor = await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == hospitalInfo.HealthEntityId.Value && h.DoctorId == dto.DoctorId && !h.Inactive)
                    .AnyAsync();
                if (!isHospitalDoctor)
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = "Doctor is not linked to this hospital";
                    return response;
                }

                var link = await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == dto.ClinicId && h.DoctorId == dto.DoctorId)
                    .FirstOrDefaultAsync();
                if (link != null && !link.Inactive)
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = "Doctor is already linked to this clinic";
                    return response;
                }

                if (link != null)
                {
                    link.Inactive = false;
                }
                else
                {
                    link = new HealthEntityDoctor
                    {
                        HealthEntityId = dto.ClinicId,
                        DoctorId = dto.DoctorId,
                        Inactive = false,
                        StatusId = 4
                    };
                    _healthEntityDoctorRepo.Add(link);
                }
                _unitOfWork.Commit();

                response.Data = link.Id;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        /// <summary>The hospital's HealthEntity id for a hospital clinic, or null when the clinic is not a hospital clinic.</summary>
        private async Task<int?> GetHospitalIdOfClinicAsync(int clinicId)
        {
            var clinic = await _healthEntityRepo.Where(h => h.Id == clinicId).FirstOrDefaultAsync();
            if (clinic?.Hospital_InfoID == null) return null;
            var hospitalInfo = await _hospitalInfoRepo.Where(i => i.Id == clinic.Hospital_InfoID).FirstOrDefaultAsync();
            return hospitalInfo?.HealthEntityId;
        }

        /// <summary>Adds a doctor to a hospital clinic — same as DoctorBLL.CreateDoctorToPolyClinic (the user account must exist).
        /// If the user already has a doctor profile, that doctor is linked to the clinic instead of creating a new one.
        /// The doctor is also linked to the hospital itself so he shows in the hospital doctor list.</summary>
        public async Task<IResponse<DoctorProfileStatusDto>> AddDoctorToClinicAsync(createProfileDto createProfileDto, int userId, string imageUrl, int clinicId)
        {
            var response = new Response<DoctorProfileStatusDto>();
            try
            {
                var hospitalId = await GetHospitalIdOfClinicAsync(clinicId);
                if (hospitalId == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital clinic not found";
                    return response;
                }

                var doctor = await _doctorRepo.Where(d => d.UserId == userId).FirstOrDefaultAsync();
                if (doctor == null)
                {
                    var created = await _doctorBLL.CreateDoctorToPolyClinic(createProfileDto, userId, imageUrl, clinicId);
                    if (!created.Success || created.Data == null)
                        return created;

                    doctor = await _doctorRepo.Where(d => d.Id == created.Data.Id).FirstOrDefaultAsync();
                }
                else
                {
                    await LinkDoctorAsync(clinicId, doctor.Id);
                }

                await LinkDoctorAsync(hospitalId.Value, doctor.Id);
                _unitOfWork.Commit();

                response.Data = new DoctorProfileStatusDto { Id = doctor.Id, ProfileStatus = doctor.ProfileStatus };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        /// <summary>Adds an active HealthEntityDoctor link (or re-activates an old one). Caller commits.</summary>
        private async Task LinkDoctorAsync(int healthEntityId, int doctorId)
        {
            var link = await _healthEntityDoctorRepo
                .Where(h => h.HealthEntityId == healthEntityId && h.DoctorId == doctorId)
                .FirstOrDefaultAsync();
            if (link == null)
                _healthEntityDoctorRepo.Add(new HealthEntityDoctor { HealthEntityId = healthEntityId, DoctorId = doctorId, Inactive = false, StatusId = 4 });
            else if (link.Inactive)
                link.Inactive = false;
        }

        /// <summary>Removes a doctor from a hospital clinic (soft: the clinic link and its schedules become inactive).
        /// The doctor stays in the hospital and his other clinics.</summary>
        public async Task<IResponse<bool>> DeleteDoctorFromClinicAsync(int clinicId, int doctorId)
        {
            var response = new Response<bool>();
            try
            {
                if (await GetHospitalIdOfClinicAsync(clinicId) == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Hospital clinic not found";
                    return response;
                }

                var link = await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == clinicId && h.DoctorId == doctorId && !h.Inactive)
                    .FirstOrDefaultAsync();
                if (link == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Doctor is not linked to this clinic";
                    return response;
                }

                link.Inactive = true;

                var workingDays = await _doctorWorkingDayRepo.Where(w => w.HealthEntityDoctorId == link.Id).ToListAsync();
                foreach (var day in workingDays)
                    day.Inactive = true;

                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ── Clinic Gallery ───────────────────────────────────────────
        public async Task<IResponse<List<GetClinicGalleryImageDto>>> AddClinicGalleryImagesAsync(int clinicId, List<string> imageUrls)
        {
            var response = new Response<List<GetClinicGalleryImageDto>>();
            try
            {
                if (imageUrls?.Any() == true)
                {
                    foreach (var imageUrl in imageUrls)
                        await _healthEntityGalleryRepo.AddAsync(new HealthEntityGallery { HealthEntityId = clinicId, ImageUrl = imageUrl });

                    _unitOfWork.Commit();
                }

                var gallery = await _healthEntityGalleryRepo.Where(g => g.HealthEntityId == clinicId).ToListAsync();
                response.Data = gallery.Select(g => new GetClinicGalleryImageDto
                {
                    Id = g.Id,
                    ClinicId = g.HealthEntityId,
                    ImageUrl = ImagePathHelper.ToBlobImageUrl(g.ImageUrl)
                }).ToList();
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> DeleteClinicGalleryImageAsync(int galleryImageId)
        {
            var response = new Response<bool>();
            try
            {
                var image = _healthEntityGalleryRepo.GetById(galleryImageId);
                if (image == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Gallery image not found";
                    return response;
                }

                _healthEntityGalleryRepo.Delete(image);
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetClinicGalleryImageDto>>> GetClinicGalleryAsync(int clinicId)
        {
            var response = new Response<List<GetClinicGalleryImageDto>>();
            try
            {
                var gallery = await _healthEntityGalleryRepo.Where(g => g.HealthEntityId == clinicId).ToListAsync();
                response.Data = gallery.Select(g => new GetClinicGalleryImageDto
                {
                    Id = g.Id,
                    ClinicId = g.HealthEntityId,
                    ImageUrl = ImagePathHelper.ToBlobImageUrl(g.ImageUrl)
                }).ToList();
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> UpdateHospitalLogoAsync(int hospitalInfoId, string logoPath)
        {
            var response = new Response<bool>();
            try
            {
                var info = await _hospitalInfoRepo.GetByIdAsync(hospitalInfoId);
                if (info == null || info.HealthEntityId == null)
                {
                    response.Success = false; response.MessageCode = 404; response.Message = "Hospital not found";
                    return response;
                }

                var he = await _healthEntityRepo.GetByIdAsync(info.HealthEntityId.Value);
                if (he == null) { response.Success = false; response.MessageCode = 404; response.Message = "Health entity not found"; return response; }

                he.Logo = logoPath;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        public async Task<IResponse<bool>> UpdateHospitalClinicLogoAsync(int clinicId, string logoPath)
        {
            var response = new Response<bool>();
            try
            {
                var clinic = await _healthEntityRepo.GetByIdAsync(clinicId);
                if (clinic == null) { response.Success = false; response.MessageCode = 404; response.Message = "Clinic not found"; return response; }

                clinic.Logo = logoPath;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.InnerException?.Message ?? ex.Message;
            }
            return response;
        }

        public async Task<IResponse<List<GetHospitalClinicDto>>> GetHospitalClinicListAsync(int healthEntityId, string lang)
        {
            var response = new Response<List<GetHospitalClinicDto>>();
            try
            {
                var info = await _hospitalInfoRepo.Where(i => i.HealthEntityId == healthEntityId)
                    .Include(i => i.Owner)
                    .FirstOrDefaultAsync();

                var hospitalInfoId = info?.Id ?? 0;

                var clinics = await _healthEntityRepo
                    .Where(h => h.Hospital_InfoID == hospitalInfoId)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityFeatures).ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityGalleries)
                    .ToListAsync();

                var list = clinics.Select(c => new GetHospitalClinicDto
                {
                    ClinicId = c.Id,
                    Name = lang == "ar" ? c.NameAr : c.Name,
                    NameAr = c.NameAr,
                    Email = c.Email,
                    FixedFee = c.FixedFee,
                    FollowUp_Period = c.FollowUp_Period,
                    Inactive = c.Inactive ?? false,
                    Hospital_InfoID = hospitalInfoId,
                    Logo = ImagePathHelper.ToBlobImageUrl(c.Logo),
                    Phones = c.HealthEntityPhones?.Select(p => p.Phone).ToList() ?? new(),
                    userID = info?.Owner?.UserID ?? 0,
                    InfoEn = c.BioEn,
                    InfoAr = c.BioAr,
                    Features = c.HealthEntityFeatures?
                        .Select(f => lang == "ar" ? f.Feature?.NameAr : f.Feature?.Name)
                        .Where(n => n != null).ToList() ?? new(),
                    Services = c.HealthEntityServices?
                        .Select(s => lang == "ar" ? s.ClinicService?.NameAr : s.ClinicService?.Name)
                        .Where(n => n != null).ToList() ?? new(),
                    Gallery = c.HealthEntityGalleries?
                        .Select(g => ImagePathHelper.ToBlobImageUrl(g.ImageUrl)).ToList() ?? new()
                }).ToList();

                response.Data = list;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Doctor Schedule
        // ═══════════════════════════════════════════════════════════

        /// <summary>Adds a doctor schedule in a hospital clinic — same as DoctorClinic/CreateDoctorClinicSchedual
        /// (same validation, overlap rules and change log). The doctor is doctorId when sent, otherwise the doctor of doctorUserId (the token).</summary>
        public async Task<IResponse<OperationStatues>> AddDoctorScheduleAsync(CreateDoctorClinicWorkingSchedualDto dto, int? doctorId, int? doctorUserId)
        {
            if (doctorId.HasValue)
            {
                var doctor = await _doctorRepo.Where(d => d.Id == doctorId.Value).FirstOrDefaultAsync();
                if (doctor == null)
                {
                    return new Response<OperationStatues>
                    {
                        Data = new OperationStatues { Statues = false },
                        Success = false,
                        MessageCode = 404,
                        Message = "Doctor not found"
                    };
                }
                doctorUserId = doctor.UserId;
            }

            // CreateDoctorClinicWorkingSchedual resolves the doctor from his UserId (like the token in CreateDoctorClinicSchedual)
            return await _doctorBLL.CreateDoctorClinicWorkingSchedual(dto, doctorUserId ?? 0);
        }

        public async Task<IResponse<GetDoctorScheduleDto>> UpdateDoctorScheduleAsync(UpdateDoctorScheduleDto dto)
        {
            var response = new Response<GetDoctorScheduleDto>();
            try
            {
                var wdt = await _doctorWorkingDayTimeRepo
                    .Where(t => t.Id == dto.WorkingDayTimeId)
                    .Include(t => t.DoctorWorkingDay).ThenInclude(w => w.Day)
                    .Include(t => t.DoctorWorkingDay).ThenInclude(w => w.HealthEntityDoctor)
                    .FirstOrDefaultAsync();

                if (wdt == null)
                {
                    response.Success = false;
                    response.Message = "Schedule not found";
                    response.MessageCode = 404;
                    return response;
                }

                if (!string.IsNullOrWhiteSpace(dto.TimeFrom))
                    wdt.TimeFrom = TimeSpan.Parse(dto.TimeFrom);
                if (!string.IsNullOrWhiteSpace(dto.TimeTo))
                    wdt.TimeTo = TimeSpan.Parse(dto.TimeTo);
                if (dto.Fees.HasValue)
                    wdt.Fees = dto.Fees.Value;
                if (dto.FollowUpFees.HasValue)
                    wdt.FollowUp_Fees = dto.FollowUpFees;
                if (dto.MaxNoOfPatients.HasValue)
                    wdt.MaxNoOfPatients = dto.MaxNoOfPatients;
                if (dto.DurationMedicalExaminationId.HasValue)
                    wdt.DurationMedicalExaminationId = dto.DurationMedicalExaminationId;

                if (dto.DayId.HasValue && wdt.DoctorWorkingDay != null)
                    wdt.DoctorWorkingDay.DayId = dto.DayId.Value;

                if (dto.MedicalExaminationTypeId.HasValue && wdt.DoctorWorkingDay?.HealthEntityDoctor != null)
                {
                    var doctorMedicalExaminationTypeId = await GetOrCreateDoctorMedicalExaminationTypeIdAsync(
                        wdt.DoctorWorkingDay.HealthEntityDoctor.DoctorId, dto.MedicalExaminationTypeId);
                    wdt.DoctorWorkingDay.DoctorMedicalExaminationTypeId = doctorMedicalExaminationTypeId;
                }

                _unitOfWork.Commit();

                var wd = wdt.DoctorWorkingDay;
                response.Data = new GetDoctorScheduleDto
                {
                    WorkingDayTimeId = wdt.Id,
                    WorkingDayId = wd?.Id ?? 0,
                    HealthEntityDoctorId = wd?.HealthEntityDoctorId ?? 0,
                    DayId = wd?.DayId ?? 0,
                    DayName = wd?.Day?.Name ?? "",
                    TimeFrom = wdt.TimeFrom.ToString(@"hh\:mm"),
                    TimeTo = wdt.TimeTo.ToString(@"hh\:mm"),
                    Fees = wdt.Fees,
                    FollowUpFees = wdt.FollowUp_Fees,
                    MaxNoOfPatients = wdt.MaxNoOfPatients,
                    MedicalExaminationTypeId = wd?.DoctorMedicalExaminationType?.MedicalExaminationTypeId
                };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> DeleteDoctorScheduleAsync(int workingDayTimeId)
        {
            var response = new Response<bool>();
            try
            {
                var wdt = await _doctorWorkingDayTimeRepo
                    .Where(t => t.Id == workingDayTimeId)
                    .FirstOrDefaultAsync();

                if (wdt == null)
                {
                    response.Success = false;
                    response.Message = "Schedule not found";
                    response.MessageCode = 404;
                    return response;
                }

                wdt.Inactive = true;
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetHospitalClinicDto>>> GetClinicByDoctorIdAsync(int doctorId, string lang)
        {
            var response = new Response<List<GetHospitalClinicDto>>();
            try
            {
                var links = (await _healthEntityDoctorRepo
                    .Where(h => h.DoctorId == doctorId)
                    .Include(h => h.HealthEntity).ThenInclude(e => e.HealthEntityPhones)
                    .Include(h => h.HealthEntity).ThenInclude(e => e.HealthEntityFeatures).ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntity).ThenInclude(e => e.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntity).ThenInclude(e => e.HealthEntityGalleries)
                    .ToListAsync())
                    .Where(h => h.Inactive == false || h.Inactive == null)
                    .ToList();

                var list = links
                    .Where(h => h.HealthEntity != null
                             && h.HealthEntity.Hospital_InfoID != null
                             && (h.HealthEntity.Inactive == null || h.HealthEntity.Inactive == false))
                    .Select(h => new GetHospitalClinicDto
                    {
                        ClinicId = h.HealthEntity.Id,
                        Name = lang == "ar" ? h.HealthEntity.NameAr : h.HealthEntity.Name,
                        NameAr = h.HealthEntity.NameAr,
                        Email = h.HealthEntity.Email,
                        FixedFee = h.HealthEntity.FixedFee,
                        FollowUp_Period = h.HealthEntity.FollowUp_Period,
                        Inactive = h.HealthEntity.Inactive ?? false,
                        Hospital_InfoID = h.HealthEntity.Hospital_InfoID,
                        Logo = ImagePathHelper.ToBlobImageUrl(h.HealthEntity.Logo),
                        Phones = h.HealthEntity.HealthEntityPhones?.Select(p => p.Phone).ToList() ?? new(),
                        InfoEn = h.HealthEntity.BioEn,
                        InfoAr = h.HealthEntity.BioAr,
                        Features = h.HealthEntity.HealthEntityFeatures?
                            .Select(f => lang == "ar" ? f.Feature?.NameAr : f.Feature?.Name)
                            .Where(n => n != null).ToList() ?? new(),
                        Services = h.HealthEntity.HealthEntityServices?
                            .Select(s => lang == "ar" ? s.ClinicService?.NameAr : s.ClinicService?.Name)
                            .Where(n => n != null).ToList() ?? new(),
                        Gallery = h.HealthEntity.HealthEntityGalleries?
                            .Select(g => ImagePathHelper.ToBlobImageUrl(g.ImageUrl)).ToList() ?? new()
                    }).ToList();

                response.Data = list;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<List<GetDoctorScheduleDto>>> GetDoctorScheduleAsync(int healthEntityId)
        {
            var response = new Response<List<GetDoctorScheduleDto>>();
            try
            {
                var links = await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == healthEntityId)
                    .Select(h => h.Id)
                    .ToListAsync();

                var workingDays = await _doctorWorkingDayRepo
                    .Where(w => links.Contains(w.HealthEntityDoctorId.Value) && !w.Inactive)
                    .Include(w => w.Day)
                    .Include(w => w.DoctorWorkingDayTimes)
                    .ToListAsync();

                var list = new List<GetDoctorScheduleDto>();
                foreach (var wd in workingDays)
                {
                    foreach (var wdt in wd.DoctorWorkingDayTimes.Where(t => !t.Inactive))
                    {
                        list.Add(new GetDoctorScheduleDto
                        {
                            WorkingDayTimeId = wdt.Id,
                            WorkingDayId = wd.Id,
                            HealthEntityDoctorId = wd.HealthEntityDoctorId ?? 0,
                            DayId = wd.DayId ?? 0,
                            DayName = wd.Day?.Name ?? "",
                            TimeFrom = wdt.TimeFrom.ToString(@"hh\:mm"),
                            TimeTo = wdt.TimeTo.ToString(@"hh\:mm"),
                            Fees = wdt.Fees,
                            FollowUpFees = wdt.FollowUp_Fees,
                            MaxNoOfPatients = wdt.MaxNoOfPatients
                        });
                    }
                }

                response.Data = list;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<GetHospitalClinicDto>> UpdateHospitalClinicAsync(UpdateHospitalClinicDto dto, string lang)
        {
            var response = new Response<GetHospitalClinicDto>();
            try
            {
                var clinic = await _healthEntityRepo
                    .Where(h => h.Id == dto.ClinicId)
                    .Include(h => h.HealthEntityPhones)
                    .FirstOrDefaultAsync();

                if (clinic == null)
                {
                    response.Success = false;
                    response.Message = "Clinic not found";
                    response.MessageCode = 404;
                    return response;
                }

                if (!string.IsNullOrWhiteSpace(dto.Name)) clinic.Name = dto.Name;
                if (!string.IsNullOrWhiteSpace(dto.NameAr)) clinic.NameAr = dto.NameAr;
                if (!string.IsNullOrWhiteSpace(dto.Email)) clinic.Email = dto.Email;
                if (dto.FixedFee.HasValue) clinic.FixedFee = dto.FixedFee;
                if (dto.FollowUp_Period.HasValue) clinic.FollowUp_Period = dto.FollowUp_Period;
                if (dto.InfoEn != null) clinic.BioEn = dto.InfoEn;
                if (dto.InfoAr != null) clinic.BioAr = dto.InfoAr;

                if (dto.Phones != null && dto.Phones.Count > 0)
                {
                    var existing = await _healthEntityPhoneRepo.Where(p => p.HealthEntityId == clinic.Id).ToListAsync();
                    foreach (var p in existing)
                        _healthEntityPhoneRepo.Delete(p);
                    foreach (var phone in dto.Phones)
                        await _healthEntityPhoneRepo.AddAsync(new HealthEntityPhone { HealthEntityId = clinic.Id, Phone = phone });
                }

                if (dto.FeatureIds != null)
                {
                    var existingFeatures = await _healthEntityFeaturesRepo.Where(f => f.HealthEntityID == clinic.Id).ToListAsync();
                    foreach (var f in existingFeatures)
                        _healthEntityFeaturesRepo.Delete(f);
                    foreach (var featureId in dto.FeatureIds.Distinct())
                        await _healthEntityFeaturesRepo.AddAsync(new HealthEntityFeatures { HealthEntityID = clinic.Id, featureID = featureId });
                }

                if (dto.ServiceIds != null)
                {
                    var existingServices = await _healthEntityServiceRepo.Where(s => s.HealthEntityId == clinic.Id).ToListAsync();
                    foreach (var s in existingServices)
                        _healthEntityServiceRepo.Delete(s);
                    foreach (var serviceId in dto.ServiceIds.Distinct())
                        await _healthEntityServiceRepo.AddAsync(new HealthEntityService { HealthEntityId = clinic.Id, ClinicServiceId = serviceId });
                }

                _unitOfWork.Commit();

                var phones = await _healthEntityPhoneRepo.Where(p => p.HealthEntityId == clinic.Id).ToListAsync();
                var features = await _healthEntityFeaturesRepo.Where(f => f.HealthEntityID == clinic.Id).Include(f => f.Feature).ToListAsync();
                var services = await _healthEntityServiceRepo.Where(s => s.HealthEntityId == clinic.Id).Include(s => s.ClinicService).ToListAsync();
                var gallery = await _healthEntityGalleryRepo.Where(g => g.HealthEntityId == clinic.Id).ToListAsync();

                response.Data = new GetHospitalClinicDto
                {
                    ClinicId = clinic.Id,
                    Name = lang == "ar" ? clinic.NameAr : clinic.Name,
                    NameAr = clinic.NameAr,
                    Email = clinic.Email,
                    FixedFee = clinic.FixedFee,
                    FollowUp_Period = clinic.FollowUp_Period,
                    Inactive = clinic.Inactive ?? false,
                    Hospital_InfoID = clinic.Hospital_InfoID,
                    Logo = ImagePathHelper.ToBlobImageUrl(clinic.Logo),
                    Phones = phones.Select(p => p.Phone).ToList(),
                    InfoEn = clinic.BioEn,
                    InfoAr = clinic.BioAr,
                    Features = features.Select(f => lang == "ar" ? f.Feature?.NameAr : f.Feature?.Name).Where(n => n != null).ToList(),
                    Services = services.Select(s => lang == "ar" ? s.ClinicService?.NameAr : s.ClinicService?.Name).Where(n => n != null).ToList(),
                    Gallery = gallery.Select(g => ImagePathHelper.ToBlobImageUrl(g.ImageUrl)).ToList()
                };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        public async Task<IResponse<bool>> UpdateDoctorImageAsync(int doctorId, string imageUrl)
        {
            var response = new Response<bool>();
            try
            {
                var doctor = await _doctorRepo.Where(d => d.Id == doctorId).FirstOrDefaultAsync();
                if (doctor == null) { response.Success = false; response.MessageCode = 404; response.Message = "Doctor not found"; return response; }
                doctor.Image = imageUrl;
                _unitOfWork.Commit();
                response.Data = true;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex) { response.Success = false; response.Message = ex.InnerException?.Message ?? ex.Message; response.MessageCode = 500; }
            return response;
        }

        public async Task<IResponse<List<GetDoctorDto>>> GetHospitalDoctorsAsync(int hospitalId, string lang, int? specialistId = null, string searchByDoctorName = null)
        {
            // Reuses the exact same shape/logic as Doctor/GetDoctorByClinicId
            // (SubSpecialistName, Rate, RateCount, Fees, MedicalExamationTypes, ...).
            return await _doctorBLL.GetDoctorByClinicId(hospitalId, lang, specialistId, false, searchByDoctorName);
        }

        public async Task<IResponse<List<GetClinicTimeSlotDto>>> GetClinicTimeSlotsAsync(int healthEntityId, int dayId, DateTime bookDate, string lang)
        {
            var response = new Response<List<GetClinicTimeSlotDto>>();
            try
            {
                var activeHeds = (await _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == healthEntityId)
                    .Include(h => h.Doctor)
                    .ToListAsync())
                    .Where(h => h.Inactive != true).ToList();

                var hedIdList = activeHeds.Select(h => h.Id).ToList();

                var workingDays = await _doctorWorkingDayRepo
                    .Where(wd => wd.HealthEntityDoctorId.HasValue
                              && hedIdList.Contains(wd.HealthEntityDoctorId.Value)
                              && wd.DayId == dayId
                              && !wd.Inactive)
                    .Include(wd => wd.Day)
                    .Include(wd => wd.DoctorWorkingDayTimes)
                    .ToListAsync();

                var allWdtIds = workingDays.SelectMany(wd => wd.DoctorWorkingDayTimes)
                    .Where(t => !t.Inactive)
                    .Select(t => t.Id).ToList();

                var appointments = await _appointmentRepo
                    .Where(a => a.DoctorWorkingDayTimeId.HasValue
                             && allWdtIds.Contains(a.DoctorWorkingDayTimeId.Value)
                             && !a.IsCancel
                             && a.AppointmentDate.Date == bookDate.Date)
                    .ToListAsync();

                var slots = new List<GetClinicTimeSlotDto>();

                foreach (var wd in workingDays)
                {
                    var hed = activeHeds.FirstOrDefault(h => h.Id == wd.HealthEntityDoctorId.GetValueOrDefault());
                    if (hed == null) continue;

                    foreach (var wdt in wd.DoctorWorkingDayTimes.Where(t => !t.Inactive))
                    {
                        var booked = appointments.Count(a => a.DoctorWorkingDayTimeId == wdt.Id);
                        var available = wdt.MaxNoOfPatients.HasValue
                            ? Math.Max(0, wdt.MaxNoOfPatients.Value - booked)
                            : -1;

                        slots.Add(new GetClinicTimeSlotDto
                        {
                            WorkingDayTimeId = wdt.Id,
                            DoctorId = hed.DoctorId,
                            DoctorName = hed.Doctor?.FullName,
                            DoctorNameAr = hed.Doctor?.FullNameAr,
                            DoctorImage = ImagePathHelper.ToBlobImageUrl(hed.Doctor?.Image),
                            DayId = dayId,
                            DayName = lang == "ar" ? wd.Day?.NameAr : wd.Day?.Name,
                            Date = bookDate.Date,
                            TimeFrom = wdt.TimeFrom.ToString(@"hh\:mm"),
                            TimeTo = wdt.TimeTo.ToString(@"hh\:mm"),
                            Fees = wdt.Fees,
                            FollowUpFees = wdt.FollowUp_Fees,
                            MaxNoOfPatients = wdt.MaxNoOfPatients,
                            BookedCount = booked,
                            AvailableSlots = available
                        });
                    }
                }

                response.Data = slots;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.InnerException?.Message ?? ex.Message;
                response.MessageCode = 500;
            }
            return response;
        }

        // ═══════════════════════════════════════════════════════════
        // Helpers
        // ═══════════════════════════════════════════════════════════

        private async Task<GetHospitalDto> BuildHospitalDtoAsync(HealthEntity h, string lang)
        {
            var depts = await _departmentRepo
                .Where(d => d.HealthEntityId == h.Id && d.IsActive)
                .Include(d => d.Specialist)
                .Include(d => d.HealthEntityDoctors).ThenInclude(hed => hed.Doctor).ThenInclude(d => d.Specialist)
                .ToListAsync();

            var insurance = await _insuranceRepo.Where(i => i.HealthEntityID == h.Id).ToListAsync();

            var features = await _healthEntityFeaturesRepo
                .Where(f => f.HealthEntityID == h.Id)
                .Include(f => f.Feature)
                .ToListAsync();

            var branches = await _branchRepo
                .Where(b => b.HealthEntityId == h.Id && b.IsActive)
                .Include(b => b.City).Include(b => b.Area)
                .OrderByDescending(b => b.IsMain).ThenBy(b => b.NameAr)
                .ToListAsync();

            return new GetHospitalDto
            {
                HospitalId = h.Id,
                Name = lang == "ar" ? h.NameAr : h.Name,
                NameAr = h.NameAr,
                Logo = ImagePathHelper.ToBlobImageUrl(h.Logo),
                Email = h.Email,
                Address = h.Address,
                CityName = lang == "ar" ? h.City?.NameAr : h.City?.Name,
                AreaName = lang == "ar" ? h.Area?.NameAr : h.Area?.Name,
                Latitude = h.Latitude,
                Longitude = h.Longitude,
                Inactive = h.Inactive ?? false,
                StatusId = h.StatusId,
                Bio = lang == "ar" ? h.BioAr : h.BioEn,
                Phones = h.HealthEntityPhones?.Select(p => p.Phone).ToList() ?? new(),
                Services = h.HealthEntityServices?.Select(s => lang == "ar" ? s.ClinicService?.NameAr : s.ClinicService?.Name).Where(s => s != null).ToList() ?? new(),
                Insurance = insurance.Select(i => i.InsCompanyID).ToList(),
                Features = features.Select(f => lang == "ar" ? f.Feature?.NameAr : f.Feature?.Name).Where(n => n != null).ToList(),
                Branches = branches.Select(b => ToBranchDto(b, lang)).ToList(),
                Doctors = new()
            };
        }

        private async Task<GetHospitalDepartmentDto> BuildDepartmentDtoAsync(HospitalDepartment d, string lang)
        {
            var doctors = (await _healthEntityDoctorRepo
                .Where(h => h.DepartmentId == d.Id)
                .Include(h => h.Doctor).ThenInclude(doc => doc.Specialist)
                .ToListAsync())
                .Where(h => !h.Inactive)
                .ToList();

            return new GetHospitalDepartmentDto
            {
                DepartmentId = d.Id,
                Name = d.Name,
                NameAr = d.NameAr,
                Description = d.Description,
                DescriptionAr = d.DescriptionAr,
                SpecialistId = d.SpecialistId,
                IsActive = d.IsActive,
                Doctors = doctors.Select(h => new GetDepartmentDoctorDto
                {
                    HealthEntityDoctorId = h.Id,
                    DoctorId = h.DoctorId,
                    DoctorName = h.Doctor?.FullName,
                    DoctorNameAr = h.Doctor?.FullNameAr,
                    DoctorImage = h.Doctor?.Image,
                    SpecialistName = lang == "ar" ? h.Doctor?.Specialist?.NameAr : h.Doctor?.Specialist?.Name
                }).ToList()
            };
        }
    }
}
