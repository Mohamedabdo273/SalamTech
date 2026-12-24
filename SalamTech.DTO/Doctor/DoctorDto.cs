using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{

    public class ProfileDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string FirstNameAr { get; set; }
        [Required]
        public string MiddelName { get; set; }
        [Required]
        public string MiddelNameAr { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string LastNameAr { get; set; }
        [Required]
        public int GenderId { get; set; }
        public int? SpecialistId { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}")]
        public DateTime Birthday { get; set; }
        public string BirthdayStr { get; set; }

        public int? SeniorityLevelId { get; set; }
        //public string Image { get; set; }
        public string Website { get; set; }
        public string DoctorInfo { get; set; }
        public string DoctorInfoAr { get; set; }

        public int NationalityId { get; set; }

        public string NationalId { get; set; }

        public string SyndicateId { get; set; }
        public string LicenseNumber { get; set; }
        public string FacebookAccount { get; set; }
        public string? NickName { get; set; }
        public string? NickNameAr { get; set; }
        public List<int> DoctorSubSpecialist { get; set; }



    }
    public class CreateExtraInfo
    {
        [Required]
        public int SpecialistId { get; set; }
        [Required]
        public int SeniorityLevelId { get; set; }
        [Required]
        public List<int> DoctorSubSpecialist { get; set; }
        public string DoctorInfo { get; set; }
        public string DoctorInfoAr { get; set; }
        public int? DoctorID { get; set; }

    }
    public class createProfileDto : ProfileDto
    {
        //[Required]
        //public int UserId { get; set; }
        // public int StatusId { get; set; }




    }
    public class createProfileByCSDto : createProfileDto
    {
        [Required]
        public int UserId { get; set; }
        public int? ProfileStatus { get; set; }


    }
    public class GetDoctorProfileDto : UpdateDoctorProfileDto
    {

        public int Id { get; set; }
        public string Code { get; set; }
        public string Image { get; set; }
        public int ProfileStatus { get; set; }
        public int StatusId { get; set; }
        public string SpecialistName { get; set; }
        public string NationalityName { get; set; }
        public List<string> SubSpecialistName { get; set; } = new List<string>();
        public List<MedicalExamationTypeDto> MedicalExamationTypes { get; set; }
        public List<Sub_SpecialistList> Sub_SpecialistList { get; set; }
        public string GenderName { get; set; }
        public string SeniorityLevelName { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string StatusName { get; set; }
        public bool IsFavoiritDoctor { get; set; }
        public List<GetDoctorClinicDto> clinicDtos { get; set; }
        public decimal? FeesFrom { get; set; }
        public decimal? FeesTo { get; set; }
        public List<FeatureDto> Features { get; set; } = new List<FeatureDto>();
        public int RateCount { get; set; }
        public double Rate { get; set; }

    }
    public class GetDoctorProfileAndClinicDto : GetDoctorProfileDto
    {
        public GetDoctorClinicDto CurrentClinicDtos { get; set; }
    }
    public class UpdateDoctorCSProfileDto : ProfileDto
    {
        public int Id { get; set; }
        public int ProfileStatus { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public int StatusId { get; set; }



    }
    public class UpdateDoctorProfileDto : ProfileDto
    {


        public string Email { get; set; }


    }
    public class UpdateDoctorProfile
    {



        [Required]
        public string FirstName { get; set; }
        [Required]
        public string FirstNameAr { get; set; }
        [Required]
        public string MiddelName { get; set; }
        [Required]
        public string MiddelNameAr { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string LastNameAr { get; set; }
        [Required]
        public int GenderId { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}")]
        public DateTime Birthday { get; set; }
        public int NationalityId { get; set; }

        public string NationalId { get; set; }

        public string SyndicateId { get; set; }
        public string LicenseNumber { get; set; }
        public string FacebookAccount { get; set; }
        public string Website { get; set; }



    }
    public class DoctorSearchDto : PagedResultRequestDto
    {
        public string Search { get; set; }
    }
    public class DoctorProfileStatusDto
    {
        public int Id { get; set; }
        public int ProfileStatus { get; set; }

    }
    public class DoctorSubSpecialistDto
    {
        public int DoctorId { get; set; }
        public int SubSpecialistId { get; set; }

    }
    public class DoctorCertificateDto
    {
        //[Required]
        //public int DoctorId { get; set; }
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }
        [Required]

        public string TitleAr { get; set; }

        public string DescriptionAr { get; set; }

        public int? Year { get; set; }


    }

    public class CreateDoctorCertificatePolyclinicDto : DoctorCertificateDto
    {
        [Required]
        public int DoctorID { get; set; }
    }
    public class CreateDoctorCertificateDto : DoctorCertificateDto
    {

    }
    public class CreateDoctorCertificateByCSDto : CreateDoctorCertificateDto
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public int DoctorID { get; set; }
    }
    public class UpdateDoctorCertificateDto : DoctorCertificateDto
    {
        public int CertificateId { get; set; }
    }
    public class GetDoctorCertificateDto : DoctorCertificateDto
    {
        public int Id { get; set; }
        public string CertificateUrl { get; set; }
        public int ProfileStatus { get; set; }


    }
    public class DoctorDocumentDto
    {
        //[Required]
        //public int DoctorId { get; set; }
        [Required]
        public int LegalDocumentTypeId { get; set; }
        public int? DocumentOrder { get; set; }

    }
    public class updateDoctorDocumentDto
    {
        public int Id { get; set; }


    }
    public class CreateDoctorDocumentDto : DoctorDocumentDto
    {

    }
    public class CreateDoctorDocumentPolyClinicDto : DoctorDocumentDto
    {
        [Required]
        public int DoctorID { get; set; }
    }
    public class CreateDoctorDocumentByCSDto : CreateDoctorDocumentDto
    {
        [Required]
        public int UserId { get; set; }


    }
    public class GetDoctorDocumentDto : DoctorDocumentDto
    {
        public int Id { get; set; }
        public List<DocumentURL> URLs { get; set; }
        public string DocumentUrl { get; set; }
        public string DocumentUrl2 { get; set; }
        public string Doc_Desc { get; set; }

        public string LegalDocumentTypeName { get; set; }
        public int? RequiredImages { get; set; }
        public int? ImageCount { get; set; }
        public int ProfileStatus { get; set; }
        public bool? IsPolyClinic { get; set; }
    }
    public class DocumentURL
    {

        public int id { get; set; }
        public string URL { get; set; }
        public int? DocumentOrder { get; set; }


    }
    public class GetDoctorDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string GenderName { get; set; }
        public int? SpecialistId { get; set; }
        public string SpecialistName { get; set; }
        public List<string> SubSpecialistName { get; set; }
        public string SeniorityLevelName { get; set; }
        public string Image { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public DateTime Birthday { get; set; }
        public int UserId { get; set; }
        public int? ClinicID { get; set; }
        public int? RateCount { get; set; }
        public double? Rate { get; set; }

        public int StatusId { get; set; }
        public decimal? Fees { get; set; }
        public string StatusName { get; set; }
        public string CreatedByName { get; set; }
        public DateTime LastNotification { get; set; }
        public DateTime ChangeDate { get; set; }
        public bool? IsSeen { get; set; }
        public string? NickName { get; set; }
        public string? NickNameAr { get; set; }
        public string? AreaName { get; set; }
        public string? CityName { get; set; }
        public string? HealthEntityName { get; set; }
        public string? HealthEntityNameAr { get; set; }
        public List<MedicalExamationTypeDto> MedicalExamationTypes { get; set; }
    }
    public class GetDoctorExportDto
    {

        public string FullName { get; set; }
        public string Phone { get; set; }
        public string SpecialistName { get; set; }

        public List<string> ClinicPhones { get; set; }
        public List<string> ClinicAreas { get; set; }
        public string ClinicFees { get; set; }
        public List<string> ClinicNames { get; set; }

        public string StatusName { get; set; }


    }
    public class DoctorInputDto
    {
        [Required]
        public int DoctorId { get; set; }
    }
    public class Doctor_ClinicInputDto : DoctorInputDto
    {
        [Required]
        public int ClinicId { get; set; }
    }

    public class CertificateInputDto
    {
        [Required]
        public int CertificateId { get; set; }
    }

    public class DocumentInputDto
    {
        [Required]
        public int DocumentId { get; set; }
    }

    public class ClinicInputDto
    {
        [Required]
        public int ClinicId { get; set; }
        public int? SpecID { get; set; }
        public bool IsApproved { get; set; } = false;
        public int? MedicalExaminationTypeId { get; set; }
    }
    public class PolyClinicInputDto
    {
        [Required]
        public int ClinicId { get; set; }
        [Required]
        public int DoctorID { get; set; }
    }
    public class ClinicInput
    {

        public int ClinicId { get; set; }
    }
    public class ClinicSchedualInputDto
    {
        [Required]
        public int ClinicId { get; set; }

        public int DayId { get; set; }

        public int? MedicalExaminationTypeId { get; set; }
        public string BookDate { get; set; }
        /// <summary>Optional: only this doctor's schedules (needed when the clinic has more than one doctor).</summary>
        public int? DoctorId { get; set; }
    }

    public class PolyClinicSchedualInputDto
    {
        [Required]
        public int ClinicId { get; set; }
        [Required]
        public int DoctorID { get; set; }
        public int DayId { get; set; }


        public string BookDate { get; set; }
    }
    public class ClinicGalleryInputDto
    {
        [Required]
        public int ClinicGalleryId { get; set; }
    }
    public class DoctorShortDTO
    {

        public int Id { get; set; }
        public string Fullname { get; set; }
        public string FullNameAR { get; set; }
        public string DoctorSpeciality { get; set; }
        // public List<int> Clinics { get; set; }
    }
    public class DoctorClinicsShortDTO
    {

        public int HealthEntityId { get; set; }

        // public List<int> Clinics { get; set; }
    }
    public class ClinicVideoInputDto
    {
        [Required]
        public int ClinicVideoId { get; set; }
    }
    public class ClinicGalleryCSInputDto
    {
        [Required]
        public int ClinicGalleryId { get; set; }
        [Required]
        public int Doctor_UserID { get; set; }
    }
    public class DoctorPopularFilterDto
    {
        public int? SpecialityId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
    }
}
