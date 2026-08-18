using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Hospital_Info : EntityBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string CommercialRecNo { get; set; }
        public string TaxCertificateNo { get; set; }
        public string TaxCertificateImage1 { get; set; }
        public string TaxCertificateImage2 { get; set; }
        public string BioAr { get; set; }
        public string BioEn { get; set; }
        public Guid Code { get; set; }
        public string ZohoId { get; set; }
        public int OwnerID { get; set; }
        public int? UserID { get; set; }
        public int? Status { get; set; }
        public int? HealthEntityId { get; set; }

        public virtual Hospital_Owner Owner { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
    }
}
