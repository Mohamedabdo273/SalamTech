using SalamTech.DTO.Appointment;
using SalamTech.DTO.Patient;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
    public class InfoDto
    {

        public int? ID { get; set; }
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

    }

    public class InfoIDDto
    {

        public int InfoID { get; set; }
        public int HospitalID { get; set; }

        public int ProfileStatus { get; set; }

    }




}
