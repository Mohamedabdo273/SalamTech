using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.SeniorityLevel
{
   

    public class SeniorityLevelDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string NameAr { get; set; }
        public bool Inactive { get; set; }
    }
    public class CreateSeniorityLevelDto : SeniorityLevelDto
    {

    }
    public class UpdateSeniorityLevelDto : SeniorityLevelDto
    {
        [Required]
        public int Id { get; set; }

    }
    public class GetSeniorityLevel: SeniorityLevelDto
    {
        public int Id { get; set; }

    }

    public class GetSeniorityLevelDto 
    {
        public int Id { get; set; }
        public string Name { get; set; }

    }
    public class GetAllseniorityLevel:SeniorityLevelDto
    {
        public int Id { get; set; }
    }
}
