using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.Hospital
{
    public class HospitalOwnerDTO
    {
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string IdNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public int UserType { get; set; }
        public int UserID { get; set; }
    }

    public class GetHospitalOwnerDto
    {
        public int OwnerId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string IdNumber { get; set; }
        public string IdImageFront { get; set; }
        public string IdImageBack { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
        public int UserType { get; set; }
        public int UserID { get; set; }
    }

    public class HospitalInfoDTO
    {
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string CommercialRecNo { get; set; }
        public string TaxCertificateNo { get; set; }
        public string BioAr { get; set; }
        public string BioEn { get; set; }
        public int OwnerID { get; set; }
        public int? UserID { get; set; }
        public int? Status { get; set; }

        // HealthEntity fields
        public string Email { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public List<string> Phones { get; set; }
        public List<int> ServiceIds { get; set; }
        public List<string> InsuranceIds { get; set; }
        public List<int> Features { get; set; }
    }

    /// <summary>Update hospital info. Owner and user never change, so they are not part of this model.</summary>
    public class UpdateHospitalInfoDTO
    {
        /// <summary>The hospital's HealthEntity.</summary>
        [Required] public int HealthEntityId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string CommercialRecNo { get; set; }
        public string TaxCertificateNo { get; set; }
        public string BioAr { get; set; }
        public string BioEn { get; set; }
        public int? Status { get; set; }

        public string Email { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        /// <summary>Lists are replaced only when sent; send an empty list to clear.</summary>
        public List<string> Phones { get; set; }
        public List<int> ServiceIds { get; set; }
        public List<string> InsuranceIds { get; set; }
        public List<int> Features { get; set; }
    }

    public class GetHospitalDashboardDto
    {
        public int HospitalId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Logo { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalClinics { get; set; }
        public int TodayAppointmentCount { get; set; }
        public int TotalAppointmentCount { get; set; }
        public int UpComingAppointmentCount { get; set; }
    }

    public class CreateHospitalClinicDto
    {
        /// <summary>The hospital's HealthEntity id. When sent, the clinic is created under it directly.</summary>
        public int? HospitalId { get; set; }
        /// <summary>Optional. Links this doctor to the new clinic; also used to find the hospital when HospitalId is not sent.
        /// More doctors can be added later via AssignDoctorToHospitalClinic / AddDoctorToHospital (ClinicId).</summary>
        public int? DoctorId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
        public decimal? FixedFee { get; set; }
        public List<string> Phones { get; set; }
        public string InfoEn { get; set; }
        public string InfoAr { get; set; }
        /// <summary>Ids from the "features" lookup table.</summary>
        public List<int> FeatureIds { get; set; }
        /// <summary>Ids from the "Service" lookup table.</summary>
        public List<int> ServiceIds { get; set; }
    }

    // ── Clinic Gallery ────────────────────────────────────────────
    public class AddClinicGalleryImagesDto
    {
        [Required] public int ClinicId { get; set; }
    }

    public class DeleteClinicGalleryImageDto
    {
        [Required] public int GalleryImageId { get; set; }
    }

    public class GetClinicGalleryImageDto
    {
        public int Id { get; set; }
        public int ClinicId { get; set; }
        public string ImageUrl { get; set; }
    }

    public class GetHospitalClinicDto
    {
        public int ClinicId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
        public string Logo { get; set; }
        public decimal? FixedFee { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public int? Hospital_InfoID { get; set; }
        public int? FollowUp_Period { get; set; }
        public bool Inactive { get; set; }
        public int? userID { get; set; }
        public List<string> Phones { get; set; }
        public string InfoEn { get; set; }
        public string InfoAr { get; set; }
        public List<string> Features { get; set; }
        public List<string> Services { get; set; }
        public List<string> Gallery { get; set; }
    }

    // ── Input DTOs ────────────────────────────────────────────────

    public class CreateHospitalDto
    {
        [Required] public string Name { get; set; }
        [Required] public string NameAr { get; set; }
        public string Email { get; set; }
        public int? CountryId { get; set; } = 1;
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int? SubAreaID { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Street { get; set; }
        public List<string> Phones { get; set; }
        public List<int> ServiceIds { get; set; }
        public List<string> InsuranceIds { get; set; }
        public int StatusId { get; set; } = 4; // default: InReview
    }

    public class UpdateHospitalDto : CreateHospitalDto
    {
        [Required] public int HospitalId { get; set; }
        public bool Inactive { get; set; }
    }

    public class CreateHospitalDepartmentDto
    {
        [Required] public int HospitalId { get; set; }
        [Required] public string Name { get; set; }
        [Required] public string NameAr { get; set; }
        public int? SpecialistId { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public int StatusId { get; set; } = 4; // default: InReview
    }

    public class UpdateHospitalDepartmentDto : CreateHospitalDepartmentDto
    {
        [Required] public int DepartmentId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    /// <summary>Full doctor edit by DoctorId (hospital admin flow) — every field is optional and only
    /// updated when sent, except DoctorId. Send an empty DoctorSubSpecialist list to clear it.</summary>
    public class UpdateDoctorByIdDto
    {
        [Required] public int DoctorId { get; set; }

        // Linked account
        public string Phone { get; set; }
        public string Email { get; set; }

        // Doctor Info
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public int? GenderId { get; set; }
        public int? SpecialistId { get; set; }
        public int? SeniorityLevelId { get; set; }
        public DateTime? Birthday { get; set; }
        public int? NationalityId { get; set; }
        public string NationalId { get; set; }
        public string SyndicateId { get; set; }
        public string LicenseNumber { get; set; }
        public string FacebookAccount { get; set; }
        public string Website { get; set; }
        public string DoctorInfo { get; set; }
        public string DoctorInfoAr { get; set; }
        public string NickName { get; set; }
        public string NickNameAr { get; set; }
        public List<int> DoctorSubSpecialist { get; set; }
        public int? StatusId { get; set; }
    }

    public class AddDoctorToDepartmentDto
    {
        [Required] public int HospitalId { get; set; }
        /// <summary>Optional hospital clinic id. When sent, the new doctor is also linked to this clinic (must belong to HospitalId).</summary>
        public int? ClinicId { get; set; }

        // User Account
        [Required] public string Phone { get; set; }
        public string Email { get; set; }

        // Doctor Info
        [Required] public string FullName { get; set; }
        [Required] public string FullNameAr { get; set; }
        public int GenderId { get; set; } = 1;
        public int? SpecialistId { get; set; }
        public int? SeniorityLevelId { get; set; }
        public DateTime? Birthday { get; set; }
        public string NationalId { get; set; }
        public string SyndicateId { get; set; }
        public string LicenseNumber { get; set; }
        public string DoctorInfo { get; set; }
        public string DoctorInfoAr { get; set; }
        public List<int> DoctorSubSpecialist { get; set; }

        public int StatusId { get; set; } = 4; // default: InReview
    }

    // ── Output DTOs ───────────────────────────────────────────────

    public class GetHospitalDto
    {
        public int HospitalInfoId { get; set; }
        public int HospitalId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Logo { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public bool Inactive { get; set; }
        public int? StatusId { get; set; }
        public string Bio { get; set; }
        public List<string> Phones { get; set; }
        public List<string> Services { get; set; }
        public List<string> Insurance { get; set; }
        public List<string> Features { get; set; }
        public List<GetHospitalBranchDto> Branches { get; set; }
        public List<GetDepartmentDoctorDto> Doctors { get; set; }
    }

    public class GetHospitalDepartmentDto
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public int? SpecialistId { get; set; }
        public string SpecialistName { get; set; }
        public bool IsActive { get; set; }
        public int? StatusId { get; set; }
        public List<GetDepartmentDoctorDto> Doctors { get; set; }
    }

    public class GetDepartmentDoctorDto
    {
        public int HealthEntityDoctorId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string DoctorNameAr { get; set; }
        public string DoctorImage { get; set; }
        public int? SpecialistId { get; set; }
        public string SpecialistName { get; set; }
        public List<string> SubSpecialistName { get; set; }
        public int? SeniorityLevelId { get; set; }
        public string SeniorityLevelName { get; set; }
        public int? StatusId { get; set; }
        public decimal AvgRate { get; set; }
        public int RateCount { get; set; }
    }

    public class UpdateDoctorScheduleDto
    {
        [Required] public int WorkingDayTimeId { get; set; }
        public int? DayId { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public decimal? Fees { get; set; }
        public decimal? FollowUpFees { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public int? DurationMedicalExaminationId { get; set; }
        /// <summary>Global examination type lookup id (MedicalExaminationType.Id) — e.g. Consultation, Follow-up.
        /// The per-doctor mapping row (DoctorMedicalExaminationType) is looked up or created automatically.</summary>
        public int? MedicalExaminationTypeId { get; set; }
    }

    /// <summary>AddClinicToHospital input — the CreateDoctorClinic fields without the system ones
    /// (Code, ZohoRecordId, Poly_infoID, Hospital_InfoID are set by the server).</summary>
    public class AddClinicToHospitalDto
    {
        [Required] public int HospitalId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
        public int? CountryId { get; set; } = 1;
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int? SubAreaID { get; set; }
        public string Address { get; set; }
        public string Street { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public decimal? FixedFee { get; set; }
        public int? FollowUp_Period { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public int? Area_PackageID { get; set; }
        public List<string> HealthEntityPhoneDtos { get; set; }
        public List<int> HealthEntityServiceDtos { get; set; }
        public List<int> HealthEntityFeaturesDtos { get; set; }
        public List<string> insurance_CompaniesID { get; set; }
        public List<string> insurance_CompaniesNames { get; set; }
    }

    public class AssignDoctorToHospitalClinicDto
    {
        [Required] public int ClinicId { get; set; }
        [Required] public int DoctorId { get; set; }
    }

    public class UpdateHospitalClinicDto
    {
        [Required] public int ClinicId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
        public decimal? FixedFee { get; set; }
        public int? FollowUp_Period { get; set; }
        public List<string> Phones { get; set; }
        public string InfoEn { get; set; }
        public string InfoAr { get; set; }
        /// <summary>When provided, replaces the clinic's current features entirely.</summary>
        public List<int> FeatureIds { get; set; }
        /// <summary>When provided, replaces the clinic's current services entirely.</summary>
        public List<int> ServiceIds { get; set; }
    }

    public class GetDoctorScheduleDto
    {
        public int WorkingDayTimeId { get; set; }
        public int WorkingDayId { get; set; }
        public int HealthEntityDoctorId { get; set; }
        public int DayId { get; set; }
        public string DayName { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public decimal Fees { get; set; }
        public decimal? FollowUpFees { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
    }

    public class GetClinicTimeSlotDto
    {
        public int WorkingDayTimeId { get; set; }
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string DoctorNameAr { get; set; }
        public string DoctorImage { get; set; }
        public int DayId { get; set; }
        public string DayName { get; set; }
        public DateTime Date { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public decimal Fees { get; set; }
        public decimal? FollowUpFees { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public int BookedCount { get; set; }
        public int AvailableSlots { get; set; }
    }

    // ── Branches ─────────────────────────────────────────────────
    public class CreateHospitalBranchDto
    {
        [Required] public int HospitalId { get; set; }
        [Required] public string Name { get; set; }
        [Required] public string NameAr { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Phone { get; set; }
        /// <summary>Marks this as the main branch; any other main branch of the hospital is unset.</summary>
        public bool IsMain { get; set; }
    }

    public class UpdateHospitalBranchDto : CreateHospitalBranchDto
    {
        [Required] public int BranchId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class GetHospitalBranchDto
    {
        public int BranchId { get; set; }
        public int HospitalId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public int? CityId { get; set; }
        public string CityName { get; set; }
        public int? AreaId { get; set; }
        public string AreaName { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Phone { get; set; }
        public bool IsMain { get; set; }
        public bool IsActive { get; set; }
    }
}
