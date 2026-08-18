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
    }

    public class GetHospitalDashboardDto
    {
        public int TodayAppointmentCount { get; set; }
        public int TotalAppointmentCount { get; set; }
        public int UpComingAppointmentCount { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalDepartments { get; set; }
        public List<HospitalDashboardDepartmentDto> Departments { get; set; }
    }

    public class HospitalDashboardDepartmentDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public int AppointmentCount { get; set; }
        public int DoctorCount { get; set; }
    }

    public class CreateHospitalClinicDto
    {
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
        public int? Hospital_InfoID { get; set; }
        public List<string> Phones { get; set; }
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

    public class AddDoctorToDepartmentDto
    {
        [Required] public int HospitalId { get; set; }
        [Required] public int DepartmentId { get; set; }

        // User Account
        [Required] public string Phone { get; set; }
        [Required] public string Password { get; set; }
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

        public int StatusId { get; set; } = 4; // default: InReview
    }

    // ── Output DTOs ───────────────────────────────────────────────

    public class GetHospitalDto
    {
        public int HospitalId { get; set; }
        public int HealthEntityId { get; set; }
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
        public List<string> Phones { get; set; }
        public List<string> Services { get; set; }
        public List<string> Insurance { get; set; }
        public List<GetHospitalDepartmentDto> Departments { get; set; }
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
        public string SpecialistName { get; set; }
        public int? StatusId { get; set; }
    }
}
