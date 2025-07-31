using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
   public class SpecialistDto
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string NameAr { get; set; }
        public int? ParentId { get; set; }
        public bool Inactive { get; set; }
    }
    public class CreateSpecialistDto : SpecialistDto
    {
  
    }
    public class GetSpecialist : SpecialistDto
    {
        public int Id { get; set; }
        public string ParentName { get; set; }
        public string ParentNameAr { get; set; }


    }
    public class GetSpecialistDto 
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public bool inactive { get; set; }
        
       
    }
    public class GetListOfSpecialistDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public bool inactive { get; set; }


    }
    public class GetSubSpecialistDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MainSpeciality { get; set; }
        public string Image { get; set; }
        public bool inactive { get; set; }


    }
    public class GetListOfSubSpecialistDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string MainSpeciality { get; set; }
        public string MainSpecialityAr { get; set; }
 
    }
    public class UpdateSpecialistDto : SpecialistDto
    {
        [Required]
        public int Id { get; set; }


    }
    public class GetAllSpecialistsDto : SpecialistDto
    {
        public int Id { get; set; }
    }

}
