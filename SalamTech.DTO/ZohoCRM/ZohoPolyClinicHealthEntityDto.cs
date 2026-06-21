using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoPolyClinicHealthEntityDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Address")]
        public string Address { get; set; }

        [JsonPropertyName("Another_Phone_Number")]
        public string AnotherPhoneNumber { get; set; }

        [JsonPropertyName("Another_Phone_Number2")]
        public string AnotherPhoneNumber2 { get; set; }

        [JsonPropertyName("Apartment_Number")]
        public object ApartmentNumber { get; set; }

        [JsonPropertyName("ApartmentNo")]
        public string ApartmentNo { get; set; }

        [JsonPropertyName("AreaName")]
        public object AreaName { get; set; }

        [JsonPropertyName("AreaName1")]
        public object AreaName1 { get; set; }

        [JsonPropertyName("Building_Number1")]
        public object BuildingNumber1 { get; set; }

        [JsonPropertyName("Building_Number")]
        public string BuildingNumber { get; set; }

        [JsonPropertyName("City")]
        public object City { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("Owner")]
        public object Owner { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public object ConnectedTo { get; set; }

        [JsonPropertyName("E_mail")]
        public string EMail { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Feature")]
        public object Feature { get; set; }

        [JsonPropertyName("Floor_Number")]
        public object FloorNumber { get; set; }

        [JsonPropertyName("Insurance_Companies")]
        public string InsuranceCompaniesText { get; set; }

        [JsonPropertyName("Insurance_Companies1")]
        public object InsuranceCompanies { get; set; }

        [JsonPropertyName("Phone_Number1")]
        public string PhoneNumber1 { get; set; }

        [JsonPropertyName("Phone_Number_2")]
        public string PhoneNumber2 { get; set; }

        [JsonPropertyName("Phone_Number_3")]
        public string PhoneNumber3 { get; set; }

        [JsonPropertyName("PolyClinic")]
        public object PolyClinic { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Service")]
        public object Service { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("HealthEntity_Name_Arabic")]
        public string HealthEntityNameArabic { get; set; }
    }

    /// <summary>Result returned after creating a HealthEntity from Zoho CustomModule3.</summary>
    public class PolyClinicHealthEntityCreateResultDto
    {
        public int HealthEntityId { get; set; }
        public int HealthEntityTypeId { get; set; }
        /// <summary>True if a new HealthEntity was created; false if an existing record was found (duplicate).</summary>
        public bool IsNew { get; set; }
        /// <summary>URL or path of the downloaded Clinic Image (Record_Image / Logo).</summary>
        public string Logo { get; set; }
    }
}
