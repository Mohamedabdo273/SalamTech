using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.Day
{
  public  class GetDaysDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
       
    }

    public class DayInputDto
    {
        [Required]
        public int DayId { get; set; }
        public int? MedicalExaminationTypeID { get; set; }
    }
}
