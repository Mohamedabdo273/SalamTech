using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for pushing PolyClinic HealthEntity data to Zoho CustomModule3.
    /// Maps from local HealthEntity + HealthEntity related entities to Zoho record.
    /// </summary>
    public class ZohoPolyClinicHealthEntityPushDto
    {
        /// <summary>
        /// Zoho record ID if updating existing record
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("HealthEntity_Name_Arabic")]
        public string HealthEntityNameArabic { get; set; }

        [JsonPropertyName("Address")]
        public string Address { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("Building_Number")]
        public string BuildingNumber { get; set; }

        [JsonPropertyName("Building_Number1")]
        public string BuildingNumber1 { get; set; }

        [JsonPropertyName("Floor_Number")]
        public string FloorNumber { get; set; }

        [JsonPropertyName("Apartment_Number")]
        public string ApartmentNumber { get; set; }

        [JsonPropertyName("ApartmentNo")]
        public string ApartmentNo { get; set; }

        [JsonPropertyName("City")]
        public string City { get; set; }

        [JsonPropertyName("AreaName")]
        public string AreaName { get; set; }

        [JsonPropertyName("Phone_Number1")]
        public string PhoneNumber1 { get; set; }

        [JsonPropertyName("Phone_Number_2")]
        public string PhoneNumber2 { get; set; }

        [JsonPropertyName("Phone_Number_3")]
        public string PhoneNumber3 { get; set; }

        [JsonPropertyName("Another_Phone_Number")]
        public string AnotherPhoneNumber { get; set; }

        [JsonPropertyName("Another_Phone_Number2")]
        public string AnotherPhoneNumber2 { get; set; }

        [JsonPropertyName("E_mail")]
        public string Email { get; set; }

        [JsonPropertyName("Email")]
        public string EmailAlt { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; } // File/Image

        [JsonPropertyName("Owner")]
        public object Owner { get; set; } // Lookup to Poly_owner

        [JsonPropertyName("PolyClinic")]
        public object PolyClinic { get; set; } // Lookup

        [JsonPropertyName("Feature")]
        public List<object> Features { get; set; } // Multi-select lookup

        [JsonPropertyName("Service")]
        public List<object> Services { get; set; } // Multi-select lookup

        [JsonPropertyName("Insurance_Companies")]
        public List<object> InsuranceCompanies { get; set; } // Multi-select lookup

        [JsonPropertyName("Insurance_Companies1")]
        public List<object> InsuranceCompanies1 { get; set; } // Multi-select lookup

        [JsonPropertyName("Connected_To__s")]
        public List<object> ConnectedTo { get; set; } // Multi-select lookup
    }
}
