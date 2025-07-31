using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO.Services
{
   
        public class ServicesDto
        {

          
            [Required]
            public string Name { get; set; }
            [Required]
            public string NameAr { get; set; }
            public string SpecialityName{ get; set; }
            public string SpecialityNameAr { get; set; }
            public int? ParentId { get; set; }
            public int? SpecialityID { get; set; }
            public bool Inactive { get; set; }
 
        }



        public class GetServices:ServicesDto
        {
             public int Id { get; set; }
        }


        public class GetServicesDto 
        {
            public int Id { get; set; }
            public string Name{ get; set; }


    }

    public class CreateServicesDto : ServicesDto
        {

        }

        public class ServicesSpecialistDto
        {

        [Required]
        public int specialistId { get; set; }
        [Required]
        public List<int> servicesID { get; set; }

        }

       
        public class CreateServicesSpecialistDto : ServicesSpecialistDto
        {

        }

     
        public class UpdateServicesDto : ServicesDto
        {
            [Required]
            public int id { get; set; }
        }
        public class GetAllServicesDto : ServicesDto
        {
            public int Id { get; set; }
        }

    public class ServiceInputDto
    {
        [Required]
        public int serviceId { get; set; }
    }





}

