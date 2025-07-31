using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.CRM
{
  public  class GetActivitiesDTO: PagedResultRequestDto
    {
        public int Id { get; set; }
        public int CreatedByUserID { get; set; }
        public string CreatedByUserName { get; set; }
        public int UserID { get; set; }
        public string UserName { get; set; }
        public string UserPhone { get; set; }
        public DateTime ActivityDate { get; set; }
        public int CallType { get; set; }

        public int Inquiries { get; set; }
        public string  InquiriesMainName { get; set; }
        public string  InquiriesSubName { get; set; }

        public int CallStatus { get; set; }
        public string Comment { get; set; }


    }
    public class CreateActivitiesDTO
    {
        
       
        public int UserID { get; set; }
        
       
        public int CallType { get; set; }

        public int Inquiries { get; set; }

        public int CallStatus { get; set; }
        public string Comment { get; set; }


    }
    //public class DayInputDto
    //{
    //    [Required]
    //    public int DayId { get; set; }
    //    public int? MedicalExaminationTypeID { get; set; }
    //}
}
