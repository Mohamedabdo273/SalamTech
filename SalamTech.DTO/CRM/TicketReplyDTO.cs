using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.CRM
{
  public  class GetTicketReplyDTO
    {
        public int Id { get; set; }
        
       
        public int AssignedToUserID { get; set; }
        public string AssignedToUserIDName { get; set; }
        public int FromUserID { get; set; }
        public string FromUserName { get; set; }
        public DateTime ActivityDate { get; set; }
        public int Priority { get; set; }

        public int Status { get; set; }
        public GetTicketsDTO ticketsDTO { get; set; }
        public GetTicketReplyDTO replyDTO { get; set; }

         
        public string Comment { get; set; }


    }

    //public class DayInputDto
    //{
    //    [Required]
    //    public int DayId { get; set; }
    //    public int? MedicalExaminationTypeID { get; set; }
    //}
}
