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
        /// <summary>The owner linked to this hospital's HealthEntity (via Hospital_Info.OwnerID).</summary>
        Task<IResponse<GetHospitalOwnerDto>> GetHospitalOwnerAsync(int hospitalId);
        Task<IResponse<InfoIDDto>> CreateHospitalInfoAsync(HospitalInfoDTO info, string taxCertImagePath);
        Task<IResponse<GetHospitalDto>> GetHospitalInfoByIdAsync(int infoId, string lang);
        Task<IResponse<OwnerIdDto>> UpdateHospitalOwnerAsync(HospitalOwnerDTO ownerDTO, string idFrontPath, string idBackPath);
        Task<IResponse<InfoIDDto>> UpdateHospitalInfoAsync(UpdateHospitalInfoDTO info, string taxCertImagePath);
        Task<IResponse<bool>> UpdateHospitalInfoImageAsync(int infoId, string taxCertImagePath);
        Task<IResponse<bool>> UpdateHospitalLogoAsync(int hospitalInfoId, string logoPath);

        // ── Hospital (commented - replaced by Owner/Info flow) ────
        //Task<IResponse<GetHospitalDto>> CreateHospitalAsync(CreateHospitalDto dto);
        //Task<IResponse<GetHospitalDto>> UpdateHospitalAsync(UpdateHospitalDto dto);
        //Task<IResponse<GetHospitalDto>> GetHospitalByIdAsync(int hospitalId, string lang);
        Task<IResponse<List<GetHospitalDto>>> GetAllHospitalsAsync(string lang, int? cityId, int? areaId, string searchByName, int? specialistId = null);

        // ── Departments ───────────────────────────────────────────
        Task<IResponse<GetHospitalDepartmentDto>> CreateDepartmentAsync(CreateHospitalDepartmentDto dto);
        Task<IResponse<GetHospitalDepartmentDto>> UpdateDepartmentAsync(UpdateHospitalDepartmentDto dto);
        Task<IResponse<List<GetHospitalDepartmentDto>>> GetDepartmentsByHospitalAsync(int hospitalId, string lang);
        Task<IResponse<bool>> DeleteDepartmentAsync(int departmentId);

        // ── Branches ──────────────────────────────────────────────
        Task<IResponse<GetHospitalBranchDto>> CreateBranchAsync(CreateHospitalBranchDto dto, string lang);
        Task<IResponse<GetHospitalBranchDto>> UpdateBranchAsync(UpdateHospitalBranchDto dto, string lang);
        Task<IResponse<List<GetHospitalBranchDto>>> GetBranchesByHospitalAsync(int hospitalId, string lang);
        Task<IResponse<bool>> DeleteBranchAsync(int branchId);

        // ── Doctors ───────────────────────────────────────────────
        Task<IResponse<bool>> UpdateDoctorByIdAsync(UpdateDoctorByIdDto dto, string imageUrl, string lang);
        Task<IResponse<int>> AddDoctorToDepartmentAsync(AddDoctorToDepartmentDto dto);
        Task<IResponse<bool>> RemoveDoctorFromDepartmentAsync(int healthEntityDoctorId);
        Task<IResponse<bool>> RemoveDoctorFromHospitalAsync(int hospitalId, int doctorId);
        Task<IResponse<List<GetDepartmentDoctorDto>>> GetDoctorsByDepartmentAsync(int hospitalId, string lang);

        // ── Doctor Schedule ───────────────────────────────────────
        Task<IResponse<OperationStatues>> AddDoctorScheduleAsync(CreateDoctorClinicWorkingSchedualDto dto, int? doctorId, int? doctorUserId);
        Task<IResponse<GetDoctorScheduleDto>> UpdateDoctorScheduleAsync(UpdateDoctorScheduleDto dto);
        Task<IResponse<bool>> DeleteDoctorScheduleAsync(int workingDayTimeId);
        Task<IResponse<List<GetDoctorScheduleDto>>> GetDoctorScheduleAsync(int healthEntityId);
        Task<IResponse<List<GetHospitalClinicDto>>> GetClinicByDoctorIdAsync(int doctorId, string lang);
        Task<IResponse<GetHospitalClinicDto>> UpdateHospitalClinicAsync(UpdateHospitalClinicDto dto, string lang);

        // ── Patient-facing ────────────────────────────────────────
        Task<IResponse<bool>> UpdateDoctorImageAsync(int doctorId, string imageUrl);
        Task<IResponse<List<GetDoctorDto>>> GetHospitalDoctorsAsync(int hospitalId, string lang, int? specialistId = null, string searchByDoctorName = null);
        Task<IResponse<List<GetClinicTimeSlotDto>>> GetClinicTimeSlotsAsync(int healthEntityId, int dayId, DateTime bookDate, string lang);

        // ── Clinics ───────────────────────────────────────────────
        Task<IResponse<GetDoctorClinicIdDto>> CreateHospitalClinicAsync(CreateHospitalClinicDto dto, string logoPath, int userId);
        Task<IResponse<bool>> UpdateHospitalClinicLogoAsync(int clinicId, string logoPath);
        Task<IResponse<List<GetHospitalClinicDto>>> GetHospitalClinicListAsync(int healthEntityId, string lang);
        Task<IResponse<int>> AssignDoctorToHospitalClinicAsync(AssignDoctorToHospitalClinicDto dto);
        Task<IResponse<DoctorProfileStatusDto>> AddDoctorToClinicAsync(createProfileDto createProfileDto, int userId, string imageUrl, int clinicId);
        Task<IResponse<bool>> DeleteDoctorFromClinicAsync(int clinicId, int doctorId);
        Task<IResponse<GetDoctorClinicIdDto>> AddClinicToHospitalAsync(CreateHealthEntityDoctorDto dto, int hospitalId, string logoPath);

        // ── Clinic Gallery ───────────────────────────────────────────
        Task<IResponse<List<GetClinicGalleryImageDto>>> AddClinicGalleryImagesAsync(int clinicId, List<string> imageUrls);
        Task<IResponse<bool>> DeleteClinicGalleryImageAsync(int galleryImageId);
        Task<IResponse<List<GetClinicGalleryImageDto>>> GetClinicGalleryAsync(int clinicId);
    }
}
