using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.DoctorSearchOutput
{
    public class DoctorSearchOutputDto
    {
        public int DoctorId { get; set; }
        public int GenderID { get; set; }
        public string DoctorName { get; set; }
        public string NickName { get; set; }
        public int SpecialityId { get; set; }
        public string SpecialistName { get; set; }
      //  public int SubSpecID { get; set; }
        public string SeniortyLevelName { get; set; }
        public string ClinicName { get; set; }
        public int ClinicId { get; set; }
        public decimal FeesFrom { get; set; }
        public decimal FeesTo { get; set; }
        public decimal SumRate { get; set; }
        public int NumVisites { get; set; }
        public decimal Rate { get; set; }
        public int RateCount { get; set; }
        public string Image { get; set; }
        public int WaitingTime { get; set; }
        public string AvailableFrom { get; set; }
        public List<string> SubSpecialistName { get; set; }
        public List<Sub_SpecialistList> Sub_SpecialistList { get; set; }
        public List<MedicalExamationTypeDto> MedicalExamationTypes { get; set; }
        public List<GetDoctorClinicDto> HealthEntities { get; set; }
        public GetDoctorClinicDto clinicDto { get; set; }
        public    bool  IsFullyBooked { get; set; }  = false;   
        public    int RemainBooked { get; set; }
        //public    int AreaOrder { get; set; }    
     }
    public class DoctorSearchOutputDtoWithRelatedArea: DoctorSearchOutputDto
    {
        public int AreaOrder { get; set; }

    }
    public class DoctorDetailsDto
    {
        public string DoctorInfo { get; set; }
        public List<DoctorSchedualDto> DoctorScheduals { get; set; }
        public List<GetDoctorRateDto> DoctorRate { get; set; }

    }
    public class DoctorDetailInputDto
    {
        public int DoctorId { get; set; }
        public int MedicalExaminationTypeId { get; set; }
        public int?  ClinicId  { get; set; }
        public DateTime SchedualDate { get; set; }
    }
   
    public class DoctorSchedualDto
    {
        public int ScheduleId { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public decimal Fees { get; set; }
        public List<DoctorSchedualSlots> DoctorSchedualSlots { get; set; }
    }
    public class DoctorSchedualSlots
    {
        public int SlotId { get; set; }
        public string SlotTime { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
    public class DoctorSearchInputDto : PagedResultRequestDto
    {
        public string DoctorName { get; set; }
        public int? SpecialistId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int? SubAreaId { get; set; }
        public int? GenderId { get; set; }
        //public decimal? Fees { get; set; }
        public decimal? FeesFrom { get; set; }
        public decimal? FeesTo { get; set; }
        public int? SeniortyLevelId { get; set; }
        public List<int> SubSpecialistId { get; set; }
        public int? MedicalExaminationTypeId { get; set; } 
        public DateTime? AvalibleDate { get; set; }
        public string InsuranceID { get; set; }
      
    }
      public class DoctorSearchInputDtoPhase2 : PagedResultRequestDto
  {
      public string DoctorName { get; set; }
      public int? SpecialistId { get; set; }
      public int? CityId { get; set; }
      public int? AreaId { get; set; }
      public int? SubAreaId { get; set; }
      public int? GenderId { get; set; }
      //public decimal? Fees { get; set; }
      public decimal? FeesFrom { get; set; }
      public decimal? FeesTo { get; set; }
      public int? SeniortyLevelId { get; set; }
      public List<int> SubSpecialistId { get; set; }
      public DateTime? AvalibleDate { get; set; }
      public string InsuranceID { get; set; }

  }
    public class DoctorSearchInputDtoDocotorSpecialist : PagedResultRequestDto
    {
        public string DoctorName { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int? SubAreaId { get; set; }
        public int? GenderId { get; set; }
        //public decimal? Fees { get; set; }
        public decimal? FeesFrom { get; set; }
        public decimal? FeesTo { get; set; }
        public int? SeniortyLevelId { get; set; }
        public List<int> SubSpecialistId { get; set; }
        public int? MedicalExaminationTypeId { get; set; }
        public DateTime? AvalibleDate { get; set; }
        public string InsuranceID { get; set; }

    }
    public class GetFilteredFeesDto
    {
        public decimal MinimumFees { get; set; }
        public decimal MaximumFees { get; set; }

    }
    public class GetDoctorProfiole
    {
        public string DoctorName { get; set; }
        public string SpecialistName { get; set; }
        public string SeniorityLevelName { get; set; }
        public string DoctorInfo { get; set; }
        public List<string> SubSpecialistName { get; set; }
        public decimal? Fees { get; set; }
        public int WaitingTime { get; set; }
        public string Address { get; set; }
        public TimeSpan TimeFrom { get; set; }
        public TimeSpan TimeTo { get; set; }

    }
    public class MedicalExamationTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
    }
    public class Sub_SpecialistList
    {
        public int Id { set; get; } 
        public string Name { set; get; }
    }
    public class DoctorSearchInputDto3 : PagedResultRequestDto
    {

        public int? SpecialistId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }

        public int? MedicalExaminationTypeId { get; set; }

    }
}
