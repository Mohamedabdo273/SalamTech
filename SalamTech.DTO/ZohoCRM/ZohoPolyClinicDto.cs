using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoPolyClinicDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Title_In_Arabic")]
        public string TitleInArabic { get; set; }

        [JsonPropertyName("Title_In_English")]
        public string TitleInEnglish { get; set; }

        [JsonPropertyName("Commercial_register_number")]
        public string CommercialRegisterNumber { get; set; }

        [JsonPropertyName("FrontPhoto")]
        public object FrontPhoto { get; set; }

        [JsonPropertyName("BackPhoto")]
        public object BackPhoto { get; set; }

        [JsonPropertyName("FrontNationalIdImage")]
        public object FrontNationalIdImage { get; set; }

        [JsonPropertyName("BackNationalIdImage")]
        public object BackNationalIdImage { get; set; }

        /// <summary>Full Name Owner — API: Name</summary>
        [JsonPropertyName("Name")]
        public string FullName { get; set; }

        /// <summary>اسم المسئول بالكامل — API: Full_NameAr</summary>
        [JsonPropertyName("Full_NameAr")]
        public string FullNameAr { get; set; }

        /// <summary>National ID9 (Single Line) — API: National_ID</summary>
        [JsonPropertyName("National_ID")]
        public string NationalId { get; set; }

        /// <summary>National ID Admin (Single Line) — API: National_ID_Owner</summary>
        [JsonPropertyName("National_ID_Owner")]
        public string NationalIdAdmin { get; set; }

        /// <summary>National ID Owner (File Upload) — API: National_ID_Owner1</summary>
        [JsonPropertyName("National_ID_Owner1")]
        public object NationalIdOwnerFile { get; set; }

        /// <summary>Phone Poly Owner — API: Mobile_2</summary>
        [JsonPropertyName("Mobile_2")]
        public string Mobile2 { get; set; }

        /// <summary>Admin Phone — API: PolyPhone</summary>
        [JsonPropertyName("PolyPhone")]
        public string PolyPhone { get; set; }

        /// <summary>Poly Clinic Email — API: UserEmail</summary>
        [JsonPropertyName("UserEmail")]
        public string UserEmail { get; set; }

        /// <summary>PolyEmail Owner0 — API: PolyEmail</summary>
        [JsonPropertyName("PolyEmail")]
        public string PolyEmail { get; set; }

        /// <summary>UserPhone — API: UserPhone</summary>
        [JsonPropertyName("UserPhone")]
        public string UserPhone { get; set; }

        /// <summary>Password — API: Password</summary>
        [JsonPropertyName("Password")]
        public string Password { get; set; }

        /// <summary>Tax identification number — API: Tax_identification_number</summary>
        [JsonPropertyName("Tax_identification_number")]
        public string TaxIdentificationNumber { get; set; }

        /// <summary>Tax identification Photo (Image Upload) — API: Tax_identification_Photo</summary>
        [JsonPropertyName("Tax_identification_Photo")]
        public object TaxIdentificationPhoto { get; set; }

        /// <summary>Commercial register Photo (Image Upload) — API: Commercial_register_Photo</summary>
        [JsonPropertyName("Commercial_register_Photo")]
        public object CommercialRegisterPhoto { get; set; }

        /// <summary>Front National ID Admin (Image Upload) — API: Front_National_ID_Owner</summary>
        [JsonPropertyName("Front_National_ID_Owner")]
        public object FrontNationalIdAdmin { get; set; }

        /// <summary>Back National ID Admin (Image Upload) — API: Back_National_ID_Owner</summary>
        [JsonPropertyName("Back_National_ID_Owner")]
        public object BackNationalIdAdmin { get; set; }

        /// <summary>PolyClinic Admin Image — API: Record_Image</summary>
        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        /// <summary>StatusPoly Pick List — API: StatusPoly</summary>
        [JsonPropertyName("StatusPoly")]
        public string PickList1 { get; set; }
    }

    public class ZohoFileUploadRefDto
    {
        public string FieldApiName { get; set; }
        public string FieldsAttachmentId { get; set; }
        public string FileId { get; set; }
        public string DownloadUrl { get; set; }
    }

    public class PolyClinicCreateResultDto
    {
        public int UserId { get; set; }
        public int OwnerId { get; set; }
        public int InfoId { get; set; }
        public string ZohoId { get; set; }
        public string StatusText { get; set; }
        public int? StatusId { get; set; }
        public Dictionary<string, string> SavedImages { get; set; }
    }
}