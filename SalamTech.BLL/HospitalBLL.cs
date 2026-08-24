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

        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<HealthEntity> _healthEntityRepo;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepo;
        private readonly IRepository<HealthEntityPhone> _healthEntityPhoneRepo;
        private readonly IRepository<HealthEntityService> _healthEntityServiceRepo;
        private readonly IRepository<HealthEntity_InsuranceCompanies> _insuranceRepo;
        private readonly IRepository<HospitalDepartment> _departmentRepo;
        private readonly IRepository<Doctor> _doctorRepo;
        private readonly IRepository<City> _cityRepo;
        private readonly IRepository<Area> _areaRepo;
        private readonly IUserBLL _userBLL;
        private readonly IRepository<Hospital_Owner> _hospitalOwnerRepo;
        private readonly IRepository<Hospital_Info> _hospitalInfoRepo;

        public HospitalBLL(
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IRepository<HealthEntity> healthEntityRepo,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepo,
            IRepository<HealthEntityPhone> healthEntityPhoneRepo,
            IRepository<HealthEntityService> healthEntityServiceRepo,
            IRepository<HealthEntity_InsuranceCompanies> insuranceRepo,
            IRepository<HospitalDepartment> departmentRepo,
            IRepository<Doctor> doctorRepo,
            IRepository<City> cityRepo,
            IRepository<Area> areaRepo,
            IUserBLL userBLL,
            IRepository<Hospital_Owner> hospitalOwnerRepo,
            IRepository<Hospital_Info> hospitalInfoRepo) : base(mapper)
        {
            _unitOfWork = unitOfWork;
            _healthEntityRepo = healthEntityRepo;
            _healthEntityDoctorRepo = healthEntityDoctorRepo;
            _healthEntityPhoneRepo = healthEntityPhoneRepo;
            _healthEntityServiceRepo = healthEntityServiceRepo;
            _insuranceRepo = insuranceRepo;
            _departmentRepo = departmentRepo;
            _doctorRepo = doctorRepo;
            _cityRepo = cityRepo;
            _areaRepo = areaRepo;
            _userBLL = userBLL;
            _hospitalOwnerRepo = hospitalOwnerRepo;
            _hospitalInfoRepo = hospitalInfoRepo;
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

        public async Task<IResponse<InfoIDDto>> CreateHospitalInfoAsync(HospitalInfoDTO dto, string taxCertImagePath)
        {
            var response = new Response<InfoIDDto>();
            try
            {
                var existing = _hospitalInfoRepo.Where(i => i.OwnerID == dto.OwnerID).FirstOrDefault();
                if (existing != null)
                {
                    response.Data = new InfoIDDto { ID = existing.Id, ProfileStatus = 2 };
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
                    CityId = dto.CityId,
                    AreaId = dto.AreaId,
                    Address = dto.Address,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Inactive = false,
                    StatusId = 4,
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

                response.Data = new InfoIDDto { ID = info.Id, ProfileStatus = 2 };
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

                response.Data = new GetHospitalDto
                {
                    HospitalId = info.Id,
                    Name = info.Name,
                    NameAr = info.NameAr,
                    Logo = he?.Logo,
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

        public async Task<IResponse<InfoIDDto>> UpdateHospitalInfoAsync(HospitalInfoDTO dto, string taxCertImagePath)
        {
            var response = new Response<InfoIDDto>();
            try
            {
                var info = await _hospitalInfoRepo.Where(i => i.OwnerID == dto.OwnerID).FirstOrDefaultAsync();
                if (info == null) { response.Success = false; response.MessageCode = 404; response.Message = "Hospital info not found"; return response; }

                info.Name = dto.Name;
                info.NameAr = dto.NameAr;
                info.CommercialRecNo = dto.CommercialRecNo;
                info.TaxCertificateNo = dto.TaxCertificateNo;
                info.BioAr = dto.BioAr;
                info.BioEn = dto.BioEn;
                info.Status = dto.Status;
                if (!string.IsNullOrWhiteSpace(taxCertImagePath))
                    info.TaxCertificateImage1 = taxCertImagePath;

                _unitOfWork.Commit();

                response.Data = new InfoIDDto { ID = info.Id, ProfileStatus = 2 };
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

                var depts = await _departmentRepo
                    .Where(d => d.HealthEntityId == healthEntityId && d.IsActive)
                    .Include(d => d.HealthEntityDoctors)
                    .ToListAsync();

                var hedIds = depts.SelectMany(d => d.HealthEntityDoctors.Select(h => h.DoctorId)).Distinct().ToList();

                var appsQuery = _healthEntityDoctorRepo
                    .Where(h => h.HealthEntityId == healthEntityId)
                    .SelectMany(h => h.DoctorWorkingDays)
                    .SelectMany(w => w.DoctorWorkingDayTimes)
                    .SelectMany(t => t.PatientAppointments);

                var totalApps = await appsQuery.CountAsync();
                var completedApps = await appsQuery.Where(a => a.IsCompleted == true || a.IsCancel || a.IsNoShow == true).CountAsync();

                // Departments summary
                var deptSummary = new List<HospitalDashboardDepartmentDto>();
                foreach (var dept in depts)
                {
                    var deptDoctorIds = dept.HealthEntityDoctors.Where(h => !h.Inactive).Select(h => h.DoctorId).ToList();
                    deptSummary.Add(new HospitalDashboardDepartmentDto
                    {
                        DepartmentId = dept.Id,
                        DepartmentName = lang == "ar" ? dept.NameAr : dept.Name,
                        DoctorCount = deptDoctorIds.Count,
                        AppointmentCount = 0 // يتحسب لو محتاج
                    });
                }

                var ret = new GetHospitalDashboardDto
                {
                    TodayAppointmentCount = totalApps,
                    TotalAppointmentCount = completedApps,
                    UpComingAppointmentCount = totalApps - completedApps,
                    TotalDoctors = hedIds.Count,
                    TotalDepartments = depts.Count,
                    Departments = deptSummary
                };

                response.Data = ret;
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

        public async Task<IResponse<List<GetHospitalDto>>> GetAllHospitalsAsync(string lang, int? cityId, int? areaId, string searchByName)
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
                    .Where(d => d.HealthEntityId == hospitalId && d.IsActive && d.StatusId == 1)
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
        // Doctors
        // ═══════════════════════════════════════════════════════════

        public async Task<IResponse<bool>> AddDoctorToDepartmentAsync(AddDoctorToDepartmentDto dto)
        {
            var response = new Response<bool>();
            try
            {
                // 1) Create User account
                var userResult = await _userBLL.Create(new CreateUserDto
                {
                    Phone = dto.Phone,
                    Password = dto.Password,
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
                    NationalityId = 1,
                    StatusId = dto.StatusId,
                    ProfileStatus = 4,
                    CreatedDate = DateTime.Now
                };

                _doctorRepo.Add(doctor);
                _unitOfWork.Commit();

                // 3) Link Doctor to Hospital Department
                var link = new HealthEntityDoctor
                {
                    HealthEntityId = dto.HospitalId,
                    DoctorId = doctor.Id,
                    DepartmentId = dto.DepartmentId,
                    Inactive = false,
                    StatusId = dto.StatusId
                };

                _healthEntityDoctorRepo.Add(link);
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

        public async Task<IResponse<List<GetDepartmentDoctorDto>>> GetDoctorsByDepartmentAsync(int departmentId, string lang)
        {
            var response = new Response<List<GetDepartmentDoctorDto>>();
            try
            {
                var doctors = await _healthEntityDoctorRepo
                    .Where(h => h.DepartmentId == departmentId && !h.Inactive && h.StatusId == 1)
                    .Include(h => h.Doctor).ThenInclude(d => d.Specialist)
                    .ToListAsync();

                response.Data = doctors.Select(h => new GetDepartmentDoctorDto
                {
                    HealthEntityDoctorId = h.Id,
                    DoctorId = h.DoctorId,
                    DoctorName = h.Doctor?.FullName,
                    DoctorNameAr = h.Doctor?.FullNameAr,
                    DoctorImage = h.Doctor?.Image,
                    SpecialistName = lang == "ar" ? h.Doctor?.Specialist?.NameAr : h.Doctor?.Specialist?.Name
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
                var clinic = new HealthEntity
                {
                    HealthEntityTypeId = HospitalTypeId,
                    Name = dto.Name,
                    NameAr = dto.NameAr,
                    Email = dto.Email,
                    Hospital_InfoID = dto.Hospital_InfoID,
                    Logo = logoPath,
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
                    userID = info?.Owner?.UserID ?? 0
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

            return new GetHospitalDto
            {
                HospitalId = h.Id,
                HealthEntityId = h.Id,
                Name = lang == "ar" ? h.NameAr : h.Name,
                NameAr = h.NameAr,
                Logo = h.Logo,
                Email = h.Email,
                Address = h.Address,
                CityName = lang == "ar" ? h.City?.NameAr : h.City?.Name,
                AreaName = lang == "ar" ? h.Area?.NameAr : h.Area?.Name,
                Latitude = h.Latitude,
                Longitude = h.Longitude,
                Inactive = h.Inactive ?? false,
                StatusId = h.StatusId,
                Phones = h.HealthEntityPhones?.Select(p => p.Phone).ToList() ?? new(),
                Services = h.HealthEntityServices?.Select(s => lang == "ar" ? s.ClinicService?.NameAr : s.ClinicService?.Name).Where(s => s != null).ToList() ?? new(),
                Insurance = insurance.Select(i => i.InsCompanyID).ToList(),
                Departments = depts.Select(d => new GetHospitalDepartmentDto
                {
                    DepartmentId = d.Id,
                    Name = d.Name,
                    NameAr = d.NameAr,
                    Description = d.Description,
                    DescriptionAr = d.DescriptionAr,
                    SpecialistId = d.SpecialistId,
                    SpecialistName = lang == "ar" ? d.Specialist?.NameAr : d.Specialist?.Name,
                    IsActive = d.IsActive,
                    StatusId = d.StatusId,
                    Doctors = d.HealthEntityDoctors?.Where(hed => !hed.Inactive && hed.StatusId == 1).Select(hed => new GetDepartmentDoctorDto
                    {
                        HealthEntityDoctorId = hed.Id,
                        DoctorId = hed.DoctorId,
                        DoctorName = hed.Doctor?.FullName,
                        DoctorNameAr = hed.Doctor?.FullNameAr,
                        DoctorImage = hed.Doctor?.Image,
                        SpecialistName = lang == "ar" ? hed.Doctor?.Specialist?.NameAr : hed.Doctor?.Specialist?.Name,
                        StatusId = hed.StatusId
                    }).ToList() ?? new()
                }).ToList()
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
