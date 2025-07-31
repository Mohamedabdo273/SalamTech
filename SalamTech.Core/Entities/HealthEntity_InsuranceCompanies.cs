using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntity_InsuranceCompanies : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityID { get; set; }
        public string InsCompanyID { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
       // public virtual Insurance_Companies Insurance_Company { get; set; }
    }
}
