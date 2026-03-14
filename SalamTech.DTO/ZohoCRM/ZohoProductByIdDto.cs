using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoProductByIdDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Address")]
        public string Address { get; set; }

        [JsonPropertyName("Another_Phone_Number")]
        public string AnotherPhoneNumber { get; set; }

        [JsonPropertyName("Another_Phone_Number2")]
        public string AnotherPhoneNumber2 { get; set; }

        [JsonPropertyName("ApartmentNo")]
        public string ApartmentNo { get; set; }

        [JsonPropertyName("Appartment_Number")]
        public string ApartmentNumberLegacy { get; set; }

        [JsonPropertyName("AreaName")]
        public string AreaName { get; set; }

        [JsonPropertyName("Area")]
        public string AreaLegacy { get; set; }

        [JsonPropertyName("Building_Number")]
        public string BuildingNumber { get; set; }

        [JsonPropertyName("City")]
        public string City { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("Owner")]
        public ZohoLookupDto Owner { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("E_mail")]
        public string EMail { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Email_Opt_Out")]
        public bool? EmailOptOut { get; set; }

        [JsonPropertyName("Feature")]
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> Feature { get; set; }

        [JsonPropertyName("FixedFee")]
        public string FixedFee { get; set; }

        [JsonPropertyName("Floor_Number")]
        public int? FloorNumber { get; set; }

        [JsonPropertyName("HealthEntity_Name_Arabic")]
        public string HealthEntityNameArabic { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Insurance_Companies")]
        public List<string> InsuranceCompanies { get; set; }

        [JsonPropertyName("Phone_Number")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("PolyClinic")]
        public ZohoLookupDto PolyClinic { get; set; }

        [JsonPropertyName("Service")]
        public List<string> Service { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public List<ZohoLookupDto> ConnectedTo { get; set; }

        [JsonPropertyName("Created_By")]
        public ZohoLookupDto CreatedBy { get; set; }

     public class ZohoLookupDto
        {
        [JsonPropertyName("id")]
        public string Id { get; set; }

          [JsonPropertyName("name")]
          public string Name { get; set; }

        [JsonPropertyName("Title_In_English")]
        public string Title_In_English { get; set; }

        [JsonPropertyName("Title_In_Arabic")]
        public string Title_In_Arabic { get; set; }

            [JsonPropertyName("Code")]
            public string Code { get; set; }
        }
    }
}
