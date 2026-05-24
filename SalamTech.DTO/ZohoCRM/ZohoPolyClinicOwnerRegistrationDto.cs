using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for PolyClinic Owner Registration data from Zoho CRM CustomModule1.
    /// </summary>
    public class ZohoPolyClinicOwnerRegistrationDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>اسم المسئول بالكامل - Full Name Arabic</summary>
        [JsonPropertyName("Full_NameAr")]
        public string FullNameAr { get; set; }

        /// <summary>Full Name Owner</summary>
        [JsonPropertyName("Name")]
        public string Name { get; set; }

        /// <summary>PolyClinic Admin Owner (Lookup)</summary>
        [JsonPropertyName("Owner")]
        public object Owner { get; set; }

        /// <summary>Poly Clinic Email</summary>
        [JsonPropertyName("UserEmail")]
        public string UserEmail { get; set; }

        /// <summary>Admin Phone</summary>
        [JsonPropertyName("PolyPhone")]
        public string PolyPhone { get; set; }

        /// <summary>National ID Admin</summary>
        [JsonPropertyName("National_ID_Owner")]
        public string NationalIdOwner { get; set; }

        /// <summary>Phone Poly Owner</summary>
        [JsonPropertyName("Mobile_2")]
        public string Mobile2 { get; set; }

        /// <summary>Password</summary>
        [JsonPropertyName("Password")]
        public string Password { get; set; }

        /// <summary>Front National ID Admin (Image Upload)</summary>
        [JsonPropertyName("Front_National_ID_Owner")]
        public object FrontNationalIdOwner { get; set; }

        /// <summary>National ID Owner (File Upload)</summary>
        [JsonPropertyName("National_ID_Owner1")]
        public object NationalIdOwner1 { get; set; }

        /// <summary>Back National ID Admin (Image Upload)</summary>
        [JsonPropertyName("Back_National_ID_Owner")]
        public object BackNationalIdOwner { get; set; }

        /// <summary>Poly Clinic Name</summary>
        [JsonPropertyName("Title_In_English")]
        public string TitleInEnglish { get; set; }

        /// <summary>اسم المركز الطبي - PolyClinic Name Arabic</summary>
        [JsonPropertyName("Title_In_Arabic")]
        public string TitleInArabic { get; set; }

        /// <summary>Commercial register number</summary>
        [JsonPropertyName("Commercial_register_number")]
        public string CommercialRegisterNumber { get; set; }

        /// <summary>Tax identification number</summary>
        [JsonPropertyName("Tax_identification_number")]
        public string TaxIdentificationNumber { get; set; }

        /// <summary>Commercial register Photo (Image Upload)</summary>
        [JsonPropertyName("Commercial_register_Photo")]
        public object CommercialRegisterPhoto { get; set; }

        /// <summary>Tax identification Photo (Image Upload)</summary>
        [JsonPropertyName("Tax_identification_Photo")]
        public object TaxIdentificationPhoto { get; set; }

        /// <summary>PolyClinic Status Pick List (Approved/Rejected/In Active/In Review)</summary>
        [JsonPropertyName("StatusPoly")]
        public string StatusPoly { get; set; }
    }

    /// <summary>Result returned after creating/updating a PolyClinic owner registration from Zoho.</summary>
    public class PolyClinicOwnerRegistrationResultDto
    {
        public int UserId { get; set; }
        public int OwnerId { get; set; }
        public int InfoId { get; set; }
        public string ZohoId { get; set; }
        public System.Collections.Generic.Dictionary<string, string> SavedImages { get; set; }
        /// <summary>True if a new Poly_info was created; false if an existing record was found (duplicate).</summary>
        public bool IsNew { get; set; }
    }
}
