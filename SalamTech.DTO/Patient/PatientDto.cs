using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalamTech.DTO.Patient
{
    //public class CreatePatientEmrDetailsAllDTO
    //{
    //    public string Title { get; set; }
    //    public string Description { get; set; }
    //}

    public class AgoraObject
    {
        public int AppointmentId { get; set; }
        public string channelName { get; set; }
        public string appCertificate { get; set; }
        public string appID { get; set; }
        public string Token { get; set; }
        public string Token2 { get; set; }
        public string PatientName { get; set; }
        public string PatientImage { get; set; }
        public string ThreadID { get; set; }
    }
    public class profileDto
    {
     //   public string Image { get; set; }

        [Required]
        public string FirstName { get; set; }
        [Required]
        public string FirstNameAr { get; set; }
        [Required]
        public string MiddelName { get; set; }
        [Required]
        public string MiddelNameAr { get; set; }
        [Required]
        public string FamilyName { get; set; }
        [Required]
        public string FamilyNameAr { get; set; }
        public string EmergencyContact { get; set; }
        [Required]
        public int GenderId { get; set; }
       
        public string? OccupationId { get; set; }
         public int NationalityId { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}")]
        public DateTime Birthdate { get; set; }
         public int CountryId { get; set; }
        [Required]
        public int CityId { get; set; }
        [Required]
        public int AreaId { get; set; }
        [Required]
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string ApartmentNo { get; set; }


    }
    public class CreatePatientProfileDto
    {
        [Required]
        
        public string FullName { get; set; }
        [Required]
        public string FullNameAr { get; set; }
       
        public string? OccupationId { get; set; }
    
        public int GenderId { get; set; }
      
        [DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}")]
        public DateTime Birthdate { get; set; }
  
        public int NationalityId { get; set; }
        [Required]
        public int CityId { get; set; }
        [Required]
        public int AreaId { get; set; }
    }
    public class CreateExtraInfoInPatientProfileDto
    {
        [Required]
        public int CountryId { get; set; }
        [Required]
        public int CityId { get; set; }
        [Required]
        public int AreaId { get; set; }
        
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public string EmergencyContact { get; set; }
    }
    public class UpdatePatientProfileFirstStepDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        public string FullNameAr { get; set; }
       
        public string? OccupationId { get; set; }
  
        public int GenderId { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/mm/yyyy}")]
        public DateTime Birthdate { get; set; }
 
        public int NationalityId { get; set; }
        [Required]
        public int CityId { get; set; }
        [Required]
        public int AreaId { get; set; }
    }
    public class CreateProfileDto : profileDto
    {

    }
    public class createPatientProfileByCSDto : CreateProfileDto
    {
        [Required]
        public int UserId { get; set; }

    }
    public class PatientProfileStatusDto
    {
        public int Id { get; set; }
        public int ProfileStatus { get; set; }

    }
    public class GetDoctorId
    {
        public int DoctorId { get; set; }
     }
    public class GetProfileDto : profileDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Image { get; set; }
        public string NationalityName { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public string OccupationName { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
    }
    public class GetPatientProfileDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string GenderName { get; set; }
        public DateTime PatientBirthDate { get; set; }
        public int PatientAge { get; set; }
        public string PatientPhone { get; set; }
        public string Address { get; set; }
        public string Image { get; set; }

    }
    public class PatienttSearch : PagedResultRequestDto
    {
        public string Search { get; set; }
    }

    public class updatePatient : profileDto
    {

    }

    public class UpdatePatientProfileDto: profileDto
    {
        [Required]
        public int Id { get; set; }
       
    }
    
    public class PatientMedicallInfoDto
    {
        
        public int? Height { get; set; }
        
        public int? Weight { get; set; }
      
        public string Pressure { get; set; }
       
        public string SugarLevel { get; set; }
        
        public int? BloodTypeId { get; set; }
       
        public string OtherAllergies { get; set; }
        public string Prescriptions { get; set; }
        public string CurrentMedication { get; set; }
        public string PastMedication { get; set; }
        public string ChronicDiseases { get; set; }
        public string Iinjuries { get; set; }
        public string Surgeries { get; set; }
        public  List<int> PatientFoodAllergiesDto { get; set; }
      
        public List<int> PatientMedicineAllergiesDto { get; set; }

    }

    public class CreatePatientMedicallInfoDto:PatientMedicallInfoDto
    {
         
    }
    public class CreatePatientMedicallInfoDtoByCS : CreatePatientMedicallInfoDto
    {
        [Required]
        public int UserId { get; set; }
    }
    public class GetPatientMedicalInfoDto:PatientMedicallInfoDto
    {
        //public int Id { get; set; }
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string BloodName { get; set; }
        public List<string> PatientFoodAllergiesName { get; set; } = new List<string>();

        public List<string> PatientMedicineAllergiesName { get; set; } = new List<string>();

    }
    public class UpdatePatientMedicalInfo:PatientMedicallInfoDto
    {
        [Required]
        public int Id { get; set; }
      
    }

    public class CreatePatientFavoirtDoctorDto
    {
        //[Required]
        //public int PatientId { get; set; }
        [Required]
        public int DoctorId { get; set; }
        [Required]
        public bool IsFavoirt { get; set; }
        
    }
    
    public class GetPatientFavoirtDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string SpecialistName { get; set; }
        
        public GetDoctorProfileDto getDoctor { get; set; }
    }

    //public class GetPatientDto
    //{
    //    public int Id { get; set; }
    //    public string FullName { get; set; }
    //    public string FullNameAr { get; set; }
    //}
    public class CreatePatientAppointmentWebDto:PatientAppointmentDto
    {
          public int? PatientID { get; set; }
    }
  
    public class PatientAppointmentDto
    {
        public int DoctorId { get; set; }
        public int? DoctorWorkingDayTimeId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal Fees { get; set; }
        public string Comment { get; set; }
        public bool IsBook { get; set; }=true;
        public int? PaymentMethodID { get; set; }
        public string Fawryrefnum { get; set; }
        public string FawrySign { get; set; }
        public int? Patient_InsuranceID { get; set; }
        public int? HealthEntity_OffersID { get; set; }

        public int? MedicalExaminationTypeID { get; set; }

    }
    public class CreatePatientAppointmentDto : PatientAppointmentDto
    {
        public bool IsBookingForAnotherPatient { get; set; } = false;
        public string AnotherPatientFullName { get; set; }
        public int? RelationshipTypeId { get; set; }
    }
    public class UpdatePatientAppointmentDto : PatientAppointmentDto
    {
        [Required]
        public int Id { get; set; }
    }



    public class PatientDetailsDto
    {
        public string Image { get; set; }
        public string PatientName { get; set; }
        public int PatientAge { get; set; }
        public DateTime PatientBirthDate { get; set; }
        public string PatientAddress { get; set; }
        public string PatientPhone { get; set; }
        public string PatientComplain { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public string BlockNo { get; set; }
        public string FloorNo { get; set; }
       
    }
    public class GetPatientDetails : PatientDetailsDto
    {
        public int AppointmentId { get; set; }
      public   GetPatientMedicalInfoDto getPatientMedicalInfoDto { get; set; }
    }

    public class PatientEmrDetailDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
    public class CreatePatientEmrDetailsDto: PatientEmrDetailDto
    {
        public int AppointmentId { get; set; }
    }

   
    public class patientEmrDocumentDto
    {
      //  public string DocumentUrl { get; set; }
    }
    public class CreatePatientEmrDocumentDto : patientEmrDocumentDto
    {
        public int AppointmentId { get; set; }
    }

    public class GetPatientEmrDetailDto : PatientEmrDetailDto
    {
        public int Id { get; set; }
    }
  
    public class GetPatientEmrDocumentDto 
    {
        public int Id { get; set; }
        public string DocumentUrl { get; set; }
        public IFormFile file { get; set; }
    }
    public class GetPatientEmrDto:CreatePatientEmr
    {
        public int Id { get; set; }
       
    }
    public class GetPatientEmrDetailsDto
    {
        public int AppointmentId { get; set; }
        public string Instructions { get; set; }
        public List<GetPatientEmrDetailDto> PatientEmrdetails { get; set; }
        public List<GetPatientEmrDocumentDto> PatientEmrdocuments { get; set; }
    }

    public class CreatePatientEmr
    {
        public string Instructions { get; set; }
        public int AppointmentId { get; set; }

    }
    public class PatientDocumentInputDto
    {
        [Required]
        public int DocumentId { get; set; }
    }
    public class PatientEmrDetailsInputDto
    {
        [Required]
        public int PatientEmrDetailsId { get; set; }
    }

    public class GetPatientEmrHistoryByDoctor
    {
       
        public string MedicalExaminationTypeName { get; set; }
        public string MedicalExaminationTypeImage { get; set; }
        public string ClinicImage { get; set; }
        public string ClinicName { get; set; }
        public int MedicalExaminationTypeId { get; set; }
        public DateTime AppountmentDate { get; set; }
        public int EmrId { get; set; }
        public int AppointmentId { get; set; } 

    }
    public class GetPatientEmrHistoryDetail: GetPatientEmrDetailsDto
    {
        public string MedicalExaminationTypeName { get; set; }
        public int MedicalExaminationTypeId { get; set; }
        public DateTime AppountmentDate { get; set; }
        public int EmrId { get; set; }
        public string ClinicName { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSpeciality { get; set; }
        public string PatientName { get; set; }
        public string PatientPhone { get; set; }
        public string ClinicAddress { get; set; }
        public List<string> ClinicPhone { get; set; }

    }

    public class GetPatientAppointmentDto
    {
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public string DoctorName { get; set; }
        public string DoctorImage { get; set; }
        public string SeniorityLevelName { get; set; }
        public string SpecialistName { get; set; }
        public List<string> SubSpecialistName { get; set; } = new List<string>();
        public int MedicalExaminationTypeId { get; set; }
        public string MedicalExaminationTypeName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal Fees { get; set; }
        public int ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string ClinicAddress { get; set; }
        public string AreaName { get; set; }
        public string ClinicLatitude { get; set; }
        public string ClinicLongitude { get; set; }
        public bool IsCancel { get; set; }
        public bool IsSeen { get; set; }
        public bool CanRate { get; set; }
        public bool IsCompleted { get; set; }
        public int DoctorWorkingDayTimeId { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public int? HealthEntity_OffersID { get; set; }
        public int? DiscountPerc { get; set; }

        public decimal? PriceBefore { get; set; }
        public decimal? PriceAfter { get; set; }
        public string ApartmentNo { get; set; }
        public string ClinicPhone { get; set; }
        public double AvgRate { get; set; }
        public int rateCount { get; set; }
        public bool IsBookingForAnotherPatient { get; set; } = false;
        public string AnotherPatientFullName { get; set; }
        public string AnotherPatientPhone { get; set; }
        //public int? BookedBy_UserID { get; set; }

    }
    //public class AgoraObject
    //{
    //    public int AppointmentId { get; set; }
    //    public string channelName { get; set; }
    //    public string appCertificate { get; set; }
    //    public string appID { get; set; }
    //    public string Token { get; set; }
    //    public string Token2 { get; set; }
    //    public string PatientName { get; set; }
    //    public string PatientImage { get; set; }
    //    public string ThreadID { get; set; }
    //}
    public class GetNewPatientAppointment
    { 
        [NotMapped]
        public int NewNotificationCount { get; set; }
    }


    public class PatientInputDto
    {
        [Required]
        public int PatientId { get; set; }
    }

    //public class CreatePatientEmrAllDTO
    //{
    //    public string Instructions { get; set; }
    //    public int AppointmentId { get; set; }
    //    public List<CreatePatientEmrDetailsAllDTO> emrDetailsAllDTOs { get; set; }
    //    public List<CreatePatientEmrDocumentsAllDTO> emrDocumentsAllDTOs { get; set; }
    //}
    public class CreatePatientEmrDocumentsAllDTO
    {
        public string FileName { get; set; }
        public string File64 { get; set; }

    }
    public class CreatePatientEmrDetailsAllDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
    public class CreatePatientEmrAllDTO
    {
        public string Instructions { get; set; }
        public int AppointmentId { get; set; }
        //public object files { get; set; }
        public List<string> MedicationTitle { get; set; }
        public List<string> MedicationDescription { get; set; }

    }
    public class CreatePatientAppointmentCSDto : PatientAppointmentDto
    {

        public int PatientID { get; set; }

    }
  
    public class GetPatientAppointmentCSDto : GetPatientAppointmentDto
    {
        public int? BookedBy_UserID { get; set; }
        public string BookedBy_UserName { get; set; }
        public int? CanceledBy_UserID { get; set; }
        public string CanceledBy_UserName { get; set; }
        public int? EditedBy_UserID { get; set; }
        public string EditedBy_UserName { get; set; }
    }


}
   


