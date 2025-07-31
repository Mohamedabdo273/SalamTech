using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.Service
{
    public class ServiceDto 
    {
        [Required]
        public string Name { get; set; }
        [Required]
        public string NameAr { get; set; }
        public int? ParentId { get; set; }
        public bool Inactive { get; set; }
    }

    public class GetServiceDto : ServiceDto
    {
        public int Id { get; set; }
        public string ServiceParentName { get; set; }
    }


    public class CreateServiceDto : ServiceDto
    {
    }
    public class UpdateServiceDto : ServiceDto
    {
        [Required]
        public int Id { get; set; }
    }



}
