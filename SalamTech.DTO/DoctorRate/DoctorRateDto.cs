using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace SalamTech.DTO.DoctorRate
{
    public class DoctorRateDto
    {
        [Required]
        public int DoctorId { get; set; }
        //[Required]
        //public int PatientId { get; set; }
        [Required]
        [Range(1, 5)]
        public int Rate { get; set; }
        public string Comment { get; set; }
        public string Clinic_Comment { get; set; }

        //public int StatueId { get; set; }
    }
    public class CreateDoctorRateDto : DoctorRateDto
    {
    }
    public class GetDoctorRateDto
    {
        public int RateId { get; set; }
        public string DoctorName { get; set; }
        public string PatientName { get; set; }
        public string PatientImage { get; set; }
        public int Rate { get; set; }
        public string Comment { get; set; }
        public string Clinic_Comment { get; set; }

    }
    public class PopularDoctorsFilterDto
    {
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int? SpecialityId { get; set; }
    }

    public class GetDoctorPopularDto
    {
        public int DoctorId { get; set; }
        public int GenderID { get; set; }
        public string DoctorName { get; set; }
        public string NickName { get; set; }
        public int SpecialityId { get; set; }
        public string DoctorSpeciality { get; set; }
        public string SeniortyLevelName { get; set; }
        public string ClinicName { get; set; }
        public int ClinicId { get; set; }
        public decimal FeesFrom { get; set; }
        public decimal FeesTo { get; set; }
        public decimal SumRate { get; set; }
        public int NumVisites { get; set; }
        public decimal Rate { get; set; }
        public int RateCount { get; set; }
        public string DoctorImage { get; set; }
        public int WaitingTime { get; set; }
        public string AvailableFrom { get; set; }
        public List<string> SubSpecialistName { get; set; }
        public List<Sub_SpecialistList> Sub_SpecialistList { get; set; }
        public List<MedicalExamationTypeDto> MedicalExamationTypes { get; set; }
        public List<GetDoctorClinicDto> HealthEntities { get; set; }
        public GetDoctorClinicDto clinicDto { get; set; }
        public bool IsFullyBooked { get; set; } = false;
        public int RemainBooked { get; set; }

    }
    public class GetDoctorReviews
    {
        public string PatientName { get; set; }
        public string PatientImage { get; set; }

        public string Clinic_Comment { get; set; }

        public int Rate { get; set; }
        public string Comment { get; set; }
    }
    public class DoctorRatePagedList : PagedResultRequestDto
    {
        public int DoctorId { get; set; }

    }

}