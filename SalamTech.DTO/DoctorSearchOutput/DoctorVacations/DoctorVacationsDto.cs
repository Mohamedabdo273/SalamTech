using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.DoctorVacations
{
    public class GetDoctorVacationsDto
    {
        public int id { get; set; }
        public int DoctorID { get; set; }
        public int? ClinicID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string VacationName { get; set; }
        public string ClinicName { get; set; }
        public string AreaName { get; set; }
        public DateTime? CreateDate { get; set; }
    }
    public class CreateDoctorVacationsDto  
    {
      
        public int DoctorID { get; set; }
        public int? ClinicID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string VacationName { get; set; }
        public bool IsApproved { get; set; }
    }
    public class UpdateDoctorVacationsDtto 
    {
        public int id { get; set; }
        public int? ClinicID { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
    public class DoctorVacationInputDto
    {
        [Required]
        public int DoctorVacationId { get; set; }

    }
}
