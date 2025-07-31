using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class HealthEntity_InsuranceCompaniesDTO
    {

        public int Id { get; set; }
        [Required]
        public int HealthEntityID { get; set; }
        [Required]
        public string InsCompanyID { get; set; }

        public string InsuranceCompanyName { get; set; }
        public string HealthEntityName { get; set; }


    }
    public class InsertHealthEntity_InsuranceCompaniesDTO
    {

        public int Id { get; set; }
        [Required]
        public int HealthEntityID { get; set; }
        [Required]
        public string InsCompanyID { get; set; }

        public string InsuranceCompanyName { get; set; }


    }
    public class InsuranceCompaniesListForInsert
    {
      public  List<InsertHealthEntity_InsuranceCompaniesDTO> InsuranceCompaniesList { get; set; }
    }
}