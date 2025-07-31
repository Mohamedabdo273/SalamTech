using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Patient_Insurance : EntityBase
    {
        public int Id { get; set; }
        public int PatientID { get; set; }
        public string Insurance_CompanyID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ImageURL { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual Insurance_Companies Insurance_Company { get; set; }
    }
}
