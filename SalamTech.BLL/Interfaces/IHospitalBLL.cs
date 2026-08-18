using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Hospital;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    public interface IHospitalBLL
    {
        // ── Registration Flow ─────────────────────────────────────
        Task<IResponse<OwnerIdDto>> CreateHospitalOwnerAsync(HospitalOwnerDTO ownerDTO, string idFrontPath, string idBackPath);
        Task<IResponse<InfoIDDto>> CreateHospitalInfoAsync(HospitalInfoDTO info, string taxCertImagePath);
        Task<IResponse<GetHospitalDto>> GetHospitalInfoByIdAsync(int infoId, string lang);
        Task<IResponse<OwnerIdDto>> UpdateHospitalOwnerAsync(HospitalOwnerDTO ownerDTO, string idFrontPath, string idBackPath);
        Task<IResponse<InfoIDDto>> UpdateHospitalInfoAsync(HospitalInfoDTO info, string taxCertImagePath);
        Task<IResponse<bool>> UpdateHospitalInfoImageAsync(int infoId, string taxCertImagePath);
        Task<IResponse<bool>> UpdateHospitalLogoAsync(int hospitalInfoId, string logoPath);

        // ── Hospital (commented - replaced by Owner/Info flow) ────
        //Task<IResponse<GetHospitalDto>> CreateHospitalAsync(CreateHospitalDto dto);
        //Task<IResponse<GetHospitalDto>> UpdateHospitalAsync(UpdateHospitalDto dto);
        //Task<IResponse<GetHospitalDto>> GetHospitalByIdAsync(int hospitalId, string lang);
        Task<IResponse<List<GetHospitalDto>>> GetAllHospitalsAsync(string lang, int? cityId, int? areaId, string searchByName);

        // ── Departments ───────────────────────────────────────────
        Task<IResponse<GetHospitalDepartmentDto>> CreateDepartmentAsync(CreateHospitalDepartmentDto dto);
        Task<IResponse<GetHospitalDepartmentDto>> UpdateDepartmentAsync(UpdateHospitalDepartmentDto dto);
        Task<IResponse<List<GetHospitalDepartmentDto>>> GetDepartmentsByHospitalAsync(int hospitalId, string lang);
        Task<IResponse<bool>> DeleteDepartmentAsync(int departmentId);

        // ── Doctors ───────────────────────────────────────────────
        Task<IResponse<bool>> AddDoctorToDepartmentAsync(AddDoctorToDepartmentDto dto);
        Task<IResponse<bool>> RemoveDoctorFromDepartmentAsync(int healthEntityDoctorId);
        Task<IResponse<List<GetDepartmentDoctorDto>>> GetDoctorsByDepartmentAsync(int departmentId, string lang);

        // ── Clinics ───────────────────────────────────────────────
        Task<IResponse<GetDoctorClinicIdDto>> CreateHospitalClinicAsync(CreateHospitalClinicDto dto, string logoPath, int userId);
        Task<IResponse<bool>> UpdateHospitalClinicLogoAsync(int clinicId, string logoPath);
        Task<IResponse<List<GetHospitalClinicDto>>> GetHospitalClinicListAsync(int healthEntityId, string lang);
    }
}
