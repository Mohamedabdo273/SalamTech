using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.CRM
{
  public  class GetTicketsDTO
    {
        public int Id { get; set; }
       
        public int AssignedToUserID { get; set; }
        public string AssignedToUserIDName { get; set; }
        public DateTime CreateDate { get; set; }
        public int Priority { get; set; }

        public int Status { get; set; }
        public GetActivitiesDTO activitiesDTO { get; set; }
        //   public GetTicketsDTO? ParentTicket { get; set; }
        public int ActivityID { get; set; }

        public string Comment { get; set; }
        public List<GetTicketsDTO> replyDTOs { get; set; }
        public int CreatedByUserID { get; set; }
        public string CreatedByUserName { get; set; }

    }
    public class CreateTicketsDTO
    {
        

        public int AssignedToUserID { get; set; }
        
        public int Priority { get; set; }

        public int Status { get; set; }
        public int? ActivityID { get; set; }
        public int? ParentID { get; set; }


        public string Comment { get; set; }


    }
    public class UpdateTicketsDTO
    {


       
        public int ID { get; set; }

        public int Priority { get; set; }

        public int Status { get; set; }
      

        public string Comment { get; set; }


    }
    //public class DayInputDto
    //{
    //    [Required]
    //    public int DayId { get; set; }
    //    public int? MedicalExaminationTypeID { get; set; }
    //}
}
