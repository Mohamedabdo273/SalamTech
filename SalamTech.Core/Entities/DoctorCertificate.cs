using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorCertificate : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string Title { get; set; }
        public string TitleAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public string CertificateUrl { get; set; }
        public string Code { get; set; }
        public string ZohoCertificateId { get; set; }
        public int? Year { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual Doctor Doctor { get; set; }
    }
}
