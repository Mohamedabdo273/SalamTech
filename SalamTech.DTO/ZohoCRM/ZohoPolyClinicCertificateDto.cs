using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for PolyClinic certificate data from Zoho CRM CustomModule9.
    /// </summary>
    public class ZohoPolyClinicCertificateDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string Code { get; set; }

        [JsonPropertyName("Name")]
        public string CertificateTitle { get; set; }

        [JsonPropertyName("Certificate_Description_Arabic")]
        public string CertificateDescriptionArabic { get; set; }

        [JsonPropertyName("Certificate_Photo")]
        public object CertificatePhoto { get; set; }

        [JsonPropertyName("Owner")]
        public object Owner { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public object ConnectedTo { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Poly_Doctor")]
        public object PolyDoctor { get; set; }

        [JsonPropertyName("PolyClinic_Name")]
        public object PolyClinicName { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("Year")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string Year { get; set; }

        [JsonPropertyName("field")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string YearArabic { get; set; }

        [JsonPropertyName("field1")]
        public string CertificateTitleArabic { get; set; }

        [JsonPropertyName("field2")]
        public string CertificateDescription { get; set; }
    }

    public class PolyClinicCertificateCreateResultDto
    {
        public int CertificateId { get; set; }
        public int DoctorId { get; set; }
        public int ClinicId { get; set; }
        public string ZohoId { get; set; }
        public bool IsNew { get; set; }
        public string SavedCertificateUrl { get; set; }
    }
}
