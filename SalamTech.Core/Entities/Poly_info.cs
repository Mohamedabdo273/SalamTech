using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Poly_info : EntityBase
    {
        public Poly_info()
        {

        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string CommercialRecNo { get; set; }
        public string TaxCertificateImage1 { get; set; }
        public string TaxCertificateImage2 { get; set; }
        public string TaxCertificateNo { get; set; }
        public string BioAr { get; set; }
        public string BioEn { get; set; }
        public Guid Code { get; set; }
        public string ZohoId { get; set; }

        public int OwnerID { get; set; }
        public int? Status { get; set; }

        

    }
}
