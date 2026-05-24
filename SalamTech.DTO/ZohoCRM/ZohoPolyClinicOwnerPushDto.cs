using System;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for pushing PolyClinic Owner data to Zoho CustomModule1.
    /// Maps from local Poly_owner + User to Zoho record.
    /// </summary>
    public class ZohoPolyClinicOwnerPushDto
    {
        /// <summary>
        /// Zoho record ID if updating existing record
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Full_NameAr")]
        public string FullNameAr { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Owner")]
        public object Owner { get; set; } // Lookup to User

        [JsonPropertyName("UserEmail")]
        public string UserEmail { get; set; }

        [JsonPropertyName("PolyPhone")]
        public string PolyPhone { get; set; }

        [JsonPropertyName("National_ID_Owner")]
        public string NationalIdOwner { get; set; }

        [JsonPropertyName("Mobile_2")]
        public string Mobile2 { get; set; }

        [JsonPropertyName("Password")]
        public string Password { get; set; }

        [JsonPropertyName("Front_National_ID_Owner")]
        public object FrontNationalIdOwner { get; set; } // File/Image

        [JsonPropertyName("National_ID_Owner1")]
        public object NationalIdOwner1 { get; set; } // File/Image

        [JsonPropertyName("Back_National_ID_Owner")]
        public object BackNationalIdOwner { get; set; } // File/Image

        [JsonPropertyName("Title_In_English")]
        public string TitleInEnglish { get; set; }

        [JsonPropertyName("Title_In_Arabic")]
        public string TitleInArabic { get; set; }

        [JsonPropertyName("Commercial_register_number")]
        public string CommercialRegisterNumber { get; set; }

        [JsonPropertyName("Tax_identification_number")]
        public string TaxIdentificationNumber { get; set; }

        [JsonPropertyName("Commercial_register_Photo")]
        public object CommercialRegisterPhoto { get; set; } // File/Image

        [JsonPropertyName("Tax_identification_Photo")]
        public object TaxIdentificationPhoto { get; set; } // File/Image

        [JsonPropertyName("StatusPoly")]
        public string StatusPoly { get; set; }
    }
}
