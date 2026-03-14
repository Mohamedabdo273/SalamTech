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

        [JsonPropertyName("Name")]
        public string Name { get; set; }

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

        [JsonPropertyName("Full_Name")]
        public string FullName { get; set; }

        [JsonPropertyName("Full_NameAr")]
        public string FullNameAr { get; set; }

        [JsonPropertyName("National_ID")]
        public string NationalId { get; set; }

        [JsonPropertyName("Mobile_1")]
        public string Mobile1 { get; set; }

        [JsonPropertyName("Mobile_2")]
        public string Mobile2 { get; set; }

        [JsonPropertyName("PolyEmail")]
        public string PolyEmail { get; set; }

        [JsonPropertyName("PolyPhone")]
        public string PolyPhone { get; set; }

        [JsonPropertyName("Tax_identification_number")]
        public string TaxIdentificationNumber { get; set; }

        [JsonPropertyName("UserEmail")]
        public string UserEmail { get; set; }

        [JsonPropertyName("UserPhone")]
        public string UserPhone { get; set; }

        [JsonPropertyName("Password")]
        public string Password { get; set; }

        [JsonPropertyName("Pick_List_1")]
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