using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class Insurance_CompaniesDto
    {

        public string ID { get; set; }
        [Required]
        public string Name { get; set; }


    }
    public class FeaturesDto
    {

        public int ID { get; set; }
        
        public string Name { get; set; }
        public string NameAr { get; set; }


    }
    public class CreateInsurance_CompaniesDto
    {


        [Required]
        public string Name { get; set; }


    }
    public class getInsurance_CompaniesDto
    {


        [Required]
        public string ID { get; set; }


    }

}