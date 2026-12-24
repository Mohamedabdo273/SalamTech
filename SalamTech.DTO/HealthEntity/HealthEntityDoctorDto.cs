using SalamTech.DTO.DoctorSearchOutput;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SalamTech.DTO.HealthEntityDto
{
    public class HealthEntityDto
    {

        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public string? Email { get; set; }
        public int? CountryId { get; set; } = 1;
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string? Address { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string? ApartmentNo { get; set; }
        public decimal? FixedFee { get; set; }
        public bool Inactive { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public int? Area_PackageID { get; set; }
        public string? Street { get; set; }
        public int? SubAreaID { get; set; }
        public int? Poly_infoID { get; set; }
        public int? Hospital_InfoID { get; set; }
        public int? FollowUp_Period { get; set; }
        /// <summary>Optional — the server generates it on create. Nullable so an empty form value ('') binds instead of failing with 400.</summary>
        public Guid? Code { get; set; }
        public string? ZohoRecordId { get; set; }

    }
    public class CreateExtraInfoInHealthEntityDto
    {
        [Required]
        public int ClinicId { get; set; }

        [Required]
        public int CountryId { get; set; } = 1;
        [Required]
        public int CityId { get; set; }
        [Required]
        public int AreaId { get; set; }
        public int? SubAreaID { get; set; }

        [Required]
        public string Address { get; set; }

        public string Latitude { get; set; }
        public string Longitude { get; set; }
        [Required]
        public string BlockNo { get; set; }
        [Required]
        public int? FloorNo { get; set; }
        [Required]
        public string ApartmentNo { get; set; }
        public string Street { get; set; }
       

    }

    public class CreateHealthEntityDto : HealthEntityDto
    {
    


    }
    public class HealthEntitySearchDto 
    {

        public int? CityId { get; set; }

        public int? AreaId { get; set; }
        [Required]
        public int MedicalExaminationTypeId { get; set; }

    }
     public class CreateHealthEntityDoctorDto : HealthEntityDto
    {
        //[Required]
        //public int DoctorId { get; set; }
        public List<string> HealthEntityPhoneDtos { get; set; }
        public List<int> HealthEntityServiceDtos { get; set; }
        public List<int> HealthEntityFeaturesDtos { get; set; }
        public List<string> insurance_CompaniesID { get; set; }    
       public List<string> insurance_CompaniesNames { get; set; }    

    }

    public class UpdateHealthEntityDoctorDto : HealthEntityDto
    {
        [Required]
        public int ClinicId { get; set; }
        public List<string> HealthEntityPhoneDtos { get; set; }
        public List<int> HealthEntityServiceDtos { get; set; }
        public List<string> insurance_CompaniesIDDtos { get; set; }
        public List<string> insurance_CompaniesNameDtos { get; set; }
        public List<int> HealthEntityFeaturesDtos { get; set; }
    }
    public class UpdateDoctorClinicDto 
    {
        [Required]
        public int ClinicId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string NameAr { get; set; }
        public string Email { get; set; }
        public decimal? FixedFee { get; set; }
        public bool Inactive { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public List<string> HealthEntityPhoneDtos { get; set; }
        public List<int> HealthEntityServiceDtos { get; set; }
        public List<string> insurance_CompaniesDtos { get; set; }
        public List<int> HealthEntityFeaturesDtos { get; set; }
        public int? FollowUp_Period { get; set; }


    }
    public class HealthEntityPhoneDto
    {
        public string Phone { get; set; }
    }
    public class GetHealthEntityPhoneDto : HealthEntityPhoneDto
    {
        public int Id { get; set; }
    }
    public class HealthEntityGalleryDto
    {
        public int ClinicId { get; set; }

    }
    public class HealthEntityVideoDto
    {
        public int ClinicId { get; set; }
        public string VideoURL { get; set; }
    }
    public class DoctorVideoDto
    {
        public int DoctorID { get; set; }
        public string VideoURL { get; set; }
    }
    public class GetDoctorVideoDto
    {
        public int Id { get; set; }
        public string VideoURL { get; set; }
    }
    public class GetHealthEntityVideoDto
    {
        public int Id { get; set; }
        public string VideoURL { get; set; }
    }
    public class CreateHealthEntityGalleryDto : HealthEntityGalleryDto
    { }
    public class GetHealthEntityGalleryDto
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; }
    }
    public class PolyClinicResponse
    {
        public string Message { get; set; }
        public int MessageCode { get; set; }
        public List<GetDoctorClinicDto> Data { get; set; }
        public int PolyClinicsCount { get; set; }  
        public bool Success { get; set; }
    }
    public class GetDoctorClinicDto
    {
        public int ClinicId { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string AreaName { get; set; }
        public string CityName { get; set; }
        public decimal? FixedFee { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public string Email { get; set; }
        public string ClinicLatitude { get; set; }
        public string ClinicLongitude { get; set; }
        public int? Area_PackageID { get; set; }
        public string SubAreaName { get; set; }
        public string ClinicBio { get; set; }

        public int? FollowUp_Period { get; set; }
        public decimal? FeesFrom { get; set; }
        public decimal? FeesTo { get; set; }
        public List<string> Services { get; set; }
        public List<string> Gallary { get; set; }
        public List<string> Videos { get; set; }
        public List<string> Features { get; set; }
        public List<string> Insurance { get; set; }


        //public List<GetDoctorServiceWorkingSchedualDto> Schedule { get; set; } 


    }
    public class GetDoctorClinicDtoWithDetails
    {
        public int ClinicId { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Address { get; set; }
        public string AreaName { get; set; }
        public string SubAreaName { get; set; }
        public string CityName { get; set; }
        public decimal? FixedFee { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public string Email { get; set; }
        public List<string> HealthEntityPhoneDtos { get; set; }

        public int? FollowUp_Period { get; set; }
        public List<GetDoctorServiceWorkingSchedualDto> Schedule { get; set; } = new List<GetDoctorServiceWorkingSchedualDto>();
    }
    public class HealthEntityDoctorWorkingSchedualDto
    {

        public int? DayId { get; set; }
        [Required]
        public string TimeFrom { get; set; }
        [Required]
        public string TimeTo { get; set; }
        [Required]
        public decimal Fees { get; set; }
        public decimal? FollowUp_Fees { get; set; }

        public int? DurationMedicalExaminationId { get; set; }
        public int? TimeInterval { get; set; }
        public bool Inactive { get; set; } = false;
        public bool? OverlapApproved { get; set; } = false;
        
        public int? MaxNoOfPatients { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public DateTime? WorkingDate { get; set; }
         
    }
    public class CreateHealthEntityDoctorWorkingSchedualDto : HealthEntityDoctorWorkingSchedualDto
    {
    
    }
    public class CreateDoctorClinicWorkingSchedualDto : HealthEntityDoctorWorkingSchedualDto
    {
        [Required]
        public int ClinicId { get; set; }
       
    }
    public class CreateDoctorClinicWorkingSchedualPolyClinicDto : HealthEntityDoctorWorkingSchedualDto
    {
        [Required]
        public int ClinicId { get; set; }
        [Required]
        public int DoctorId { get; set; }

    }
    public class GetHealthEntityDoctorWorkingSchedualDto : HealthEntityDoctorWorkingSchedualDto
    {
        public int ClinicId { get; set; }
        public string DayName { get; set; }
        public int SchedualId { get; set; }
    }
    public class UpdateDoctorClinicWorkingSchedualDto : HealthEntityDoctorWorkingSchedualDto
    {

        [Required]
        public int SchedualId { get; set; }
        public int? ClinicId { get; set; }
        public bool IsApproved { get; set; }
    }
    public class GetDoctorServiceWorkingSchedualDto : HealthEntityDoctorWorkingSchedualDto
    {
        public string DayName { get; set; }
        public int SchedualId { get; set; }
        public string MedicalExaminationTypeName { get; set; }
        public string MedicalExaminationTypeImage { get; set; }
        public List<string > BookedAppointments { get; set; }
        public List<MedicalExamationTypeDto> MedicalExamationTypeDto { get; set; }
        /// <summary>The doctor this schedule belongs to — a clinic can have several doctors (polyclinic / hospital clinic).</summary>
        public int? DoctorId { get; set; }
    }
    public class GetDoctorWorkingSchedualDto 
    {
        public int DayId { get; set; }
        public string DayName { get; set; }
        public int DayPeriodCount { get; set; }
        public decimal FixedFee { get; set; }
        public bool Active { get; set; }
        public DateTime? WorkingDate { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        
       public List <GetDoctorServiceWorkingSchedualDto> ScheduleDetails { get; set; }
    }
    public class GetHealthEntityDoctorDto : HealthEntityDto
    {
        public int? ClinicId { get; set; }

        public string? Logo { get; set; }
        public List<string> HealthEntityPhoneDtos { get; set; }
        public List<int> HealthEntityFeaturesDtos { get; set; }
        public List<string> HealthEntityFeaturesNamesDtos { get; set; }
        //public List<string> HealthEntityFeaturesNameDtos { get; set; }
        public string? CityName { get; set; }
        public string? AreaName { get; set; }
        public string? SubAreaName { get; set; }
        public List<int> HealthEntityServices { get; set; }
       public List<string> HealthEntityServiceName { get; set; }
       public List<string> HealthEntityInsID { get; set; }
        public List<string> HealthEntityInsName { get; set; }
        public int? userID { get; set; }

    }
    public class HealthEntityRatePagedList : PagedResultRequestDto
    {
        public int HealthEntityTypeId { get; set; }
        public int? CityId { get; set; }

        public int? AreaId { get; set; }

    }
    public class HealthEntitySearchedResult: PagedResultRequestDto
    {
        public int HealthEntityTypeId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string searchByName { get; set; } 
        public string searchedByAddress { get; set; }  
    }
    public class PolyClinicSearchDTO : PagedResultRequestDto 
    {
        public int? SpecID { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string searchByName { get; set; }
        public string InsuranceID { get; set; }
        public string searchedByAddress { get; set; }
        public string searchByDoctor { get; set; }
    }
    public class GetDoctorClinicIdDto
    {
        public int ClinicId { get; set; }

        /// <summary>True when this request repeated one already handled (double tap): the existing clinic is returned and nothing new is created or sent to Zoho. Not serialized.</summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public bool AlreadyCreated { get; set; }
    }
    public class SchedualOvelLapDto
    {
        public int DoctorId { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public int DayId { get; set; }
        public int? SchedualId { get; set; }
        public int ClinicId { get; set; }
        public bool Inactive { get; set; } = false;
        public DateTime? WorkingDate { get; set; }
    }

    public class SchedualCheckInputDto
    {
        public int? ClinicId { get; set; }
        public int? DayId { get; set; }
        public int? SchedualId { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public int? DoctorId { get; set; }

    }


    public class HealthEntityDoctorWorkingSchedualByCSDto
    {
        [Required]
        public int DoctorId { get; set; }
         
        public int DayId { get; set; }
        [Required]
        public string TimeFrom { get; set; }
        [Required]
        public string TimeTo { get; set; }
        [Required]
        public decimal Fees { get; set; }

        public int? DurationMedicalExaminationId { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public bool Inactive { get; set; } = false;
        [Required]
        public int MedicalExaminationTypeId { get; set; }
    }
    public class CreateHealthEntityDoctorWorkingSchedualDtoByCS : HealthEntityDoctorWorkingSchedualByCSDto
    {
       
    }


    public class GetScheduale
    {

        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public decimal Fees { get; set; }
        public int? DurationMedicalExaminationId { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public bool Inactive { get; set; } = false;
        public int MedicalExaminationTypeId { get; set; }
        public decimal? FollowUp_Fees { get; set; }
    }
    public class DeleteHealthEntityDoctorWorkingSchedualDto
    {

        public int SchedualId { get; set; }
        public bool? IsApproved { get; set; } = false;

    }

    public class GetServiceTestsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal ServicePrice { get; set; }
        public int Type { get; set; }
    }
    public class LabServiceInputDto
    {
        public List<int> ServiceIds { get; set; }
        public int TypeId { get; set; }
        public int? CityId { get; set; }  
        public int? AreaId { get; set; }  
    }
    public class GetLabDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string image { get; set; }
        public List<GetLabBranchDto> Branches { get; set; }
        public List<ServiceAvailabilityDto> AvailableServices { get; set; }  
        public string ServiceAvailabilityMessage { get; set; }  
    }
    public class ServiceAvailabilityDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal ServicePrice { get; set; }  
    }
    public class LabsRequestDto
    {
        public string LabName { get; set; }
        public List<int> ServiceIds { get; set; }
        public int TypeId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
    }
    public class LabBranchesRequestDto
    {
        public int LabId { get; set; }
        public List<int> ServiceIds { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int TypeId { get; set; }
    }


    public class GetLabBranchDto
    {
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string CityName { get; set; }   
        public string AreaName { get; set; }  
    }

    public class LabBranchDto
    {
        public int BranchId { get; set; }
        public string BranchAddress { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public int LabId { get; set; }
        public string LabName { get; set; }
        public string LabImage { get; set; }
        public List<ServiceAvailabilityDto> AvailableServices { get; set; }
        public string ServiceAvailabilityMessage { get; set; }
    }
    public class LabDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
    }

    public class LabAvailabilityDto
    {
        public int Id { get; set; }
        public int DayId { get;set; }
        public string DayName { get; set; }
        public string StartTime { get; set; }  
        public string EndTime { get; set; }     
    }


    public class AppointmentDto
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int BranchId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string LabName { get; set; } // اسم المعمل
        public string BranchAddress { get; set; } // عنوان الفرع
        public string BranchImageUrl { get; set; } // صورة الفرع
        public int Status { get; set; }
        public List<LabServiceDto> Services { get; set; } = new List<LabServiceDto>();
    }


    public class LabServiceDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public decimal ServiceCost { get; set; }
    }
    public class CreateAppointmentRequest
    {
        public int LabAvailabilityId { get; set; }
        public int BranchId { get; set; }
        public List<int> ServiceIds { get; set; }
        public DateTime AppointmentDate { get; set; }
    }

    public class LabAppointmentDto
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int BranchId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int Status { get; set; }
        public string LabName { get; set; } 
        public string BranchAddress { get; set; }  
        public List<LabServiceDto> Services { get; set; }  
        public decimal TotalCost { get; set; }  
    }


    //public class GetLabDashboardDto
    //{
    //    public int TotalAppointmentCount { get; set; }
    //    public int UpComingAppointmentCount { get; set; }
    //    public decimal TodayAppointmentCount { get; set; }
    //    public string BranchName { get; set; }       
    //    public string BranchAddress { get; set; }    
    //}
    public class BranchStatsDto
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
        public int TotalAppointments { get; set; }
        public int TodayAppointments { get; set; }
        public int UpcomingAppointments { get; set; }
    }

    public class GetLabDashboardDto
    {
        public int TotalAppointmentCount { get; set; }
        public int UpComingAppointmentCount { get; set; }
        public int TodayAppointmentCount { get; set; }
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string BranchAddress { get; set; }
    }


    public class BranchAppointmentsDto
    {
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string LabName { get; set; }
        public string BranchAddress { get; set; }
        public int Status { get; set; }
        public bool IsCancel { get; set; }
        public bool IsComplete { get; set; }
        public bool IsNoshow { get; set; }

    }

    public class StatusDto
    {
        public int AppointmentId { get; set; }
        public int StatusID { get; set; }
    }

    public class CancelAppointment
    {
        public int AppointmentId { get; set; }
 
    }

    public class PatientAppointmentsDto
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string LabName { get; set; }
        public string LabAddress { get; set; }
        public string LabImage { get; set; }
        public List<AnalysisDto> AnalysisList { get; set; }
    }

    public class AnalysisDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    public class BranchDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Address { get; set; }
    }

    public class LabTestDto
    {
        public int TestId { get; set; }  
        public string TestName { get; set; }  
        public decimal TestPrice { get; set; }  
    }
    public class BranchAvailabilityDto
    {
        public string Day { get; set; }  
        public string OpenTime { get; set; }  
        public string CloseTime { get; set; }  
    }
    public class BranchDetailsDto
    {
        public List<LabTestDto> LabTests { get; set; }  
        public List<BranchAvailabilityDto> Availability { get; set; } 
    }
    public class AddLabServiceDto
    {
        public int LabId { get; set; }
        public string ServiceName { get; set; }  
        public string ServiceNameAr { get; set; }  
        public decimal ServicePrice { get; set; }  
    }

    public class UpdateLabServiceDto
    {
        public int LabId { get; set; }
        public int ServiceId { get; set; }  
        public string ServiceName { get; set; } 
        public string ServiceNameAr { get; set; }  
        public decimal ServicePrice { get; set; } 
    }

    public class CreateLabAvailabilityDto
    {
        public int LabId { get; set; }  
        public int DayId { get; set; }  
        public string StartTime { get; set; }  
        public string EndTime { get; set; }   
    }
    public class EditLabAvailabilityDto
    {
        public int Id { get; set; }
        public int LabId { get; set; }
        public int DayId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }

    // ── Lab Registration DTOs ─────────────────────────────────────

    public class CreateLabOwnerDto
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string IdNumber { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile1 { get; set; }
        public string Mobile2 { get; set; }
    }

    public class LabOwnerIdDto
    {
        public int LabOwnerId { get; set; }
        public int UserId { get; set; }
        public int ProfileStatus { get; set; }
    }

    public class CreateLabInfoDto
    {
        public string Name { get; set; }
        public string NameAr { get; set; }
        public int Type { get; set; } = 1; // 1=Lab, 2=Radiology
        public int OwnerId { get; set; }
        public int CityId { get; set; }
        public int AreaId { get; set; }
        public string BranchAddress { get; set; }
    }


    public class LabInfoIdDto
    {
        public int LabId { get; set; }
        public int BranchId { get; set; }
        public int ProfileStatus { get; set; }
    }

    public class GetLabInfoDto
    {
        public int LabId { get; set; }
        public int BranchId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public int Type { get; set; }
        public string BranchAddress { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
    }






}
