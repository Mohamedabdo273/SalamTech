using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.CRM
{
  public  class GetInquryDTO
    {
        public int Id { get; set; }
        public int? Parent_InquryId { get; set; }
       
        
        public GetInquryDTO? ParentInqury { get; set; }

         
        public string Name { get; set; }
        public string NameAr { get; set; }


    }

    public class InqueryInput
    {
        [Required]
        public int Parent_InquryId { get; set; }
        
    }
}
