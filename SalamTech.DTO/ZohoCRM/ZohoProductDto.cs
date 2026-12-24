using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoProductDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Product_Name")]
        public string ProductName { get; set; }

        [JsonPropertyName("Code")]
        public string ProductCode { get; set; }

        [JsonPropertyName("Product_Category")]
        public string ProductCategory { get; set; }

        [JsonPropertyName("HealthEntity_Name_Arabic")]
        public string ProductNameArabic { get; set; }

        [JsonPropertyName("Description")]
        public string Description { get; set; }

        [JsonPropertyName("Product_Active")]
        public bool? IsActive { get; set; }

        [JsonPropertyName("Unit_Price")]
        public decimal? UnitPrice { get; set; }

        [JsonPropertyName("Qty_in_Stock")]
        public decimal? QuantityInStock { get; set; }

        [JsonPropertyName("Qty_in_Demand")]
        public decimal? QuantityInDemand { get; set; }

        [JsonPropertyName("Qty_Ordered")]
        public decimal? QuantityOrdered { get; set; }

        [JsonPropertyName("Reorder_Level")]
        public decimal? ReorderLevel { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        // Local path where the image is saved on server

        [JsonPropertyName("Doctor")]
        public ZohoLookupDto Doctor { get; set; }

        [JsonPropertyName("Doctor.National_ID2")]
        public string DoctorNationalId2 { get; set; }

        [JsonPropertyName("Service")]
        public List<string> Service { get; set; }

        [JsonPropertyName("Manufacturer")]
        public string Manufacturer { get; set; }

        [JsonPropertyName("Vendor_Name")]
        public ZohoLookupDto VendorName { get; set; }

        [JsonPropertyName("Handler")]
        public ZohoLookupDto Handler { get; set; }

        [JsonPropertyName("Insurance_Companies")]
        public List<string> InsuranceCompanies { get; set; }

        [JsonPropertyName("Feature")]
        public List<string> Features { get; set; }

        [JsonPropertyName("Tax")]
        public List<string> Tax { get; set; }

        [JsonPropertyName("Taxable")]
        public bool? IsTaxable { get; set; }

        [JsonPropertyName("Usage_Unit")]
        public string UsageUnit { get; set; }

        [JsonPropertyName("FixedFee")]
        public string FixedFee { get; set; }

        [JsonPropertyName("Commission_Rate")]
        public decimal? CommissionRate { get; set; }

        [JsonPropertyName("Sales_Start_Date")]
        public DateTime? SalesStartDate { get; set; }

        [JsonPropertyName("Sales_End_Date")]
        public DateTime? SalesEndDate { get; set; }

        [JsonPropertyName("Support_Start_Date")]
        public DateTime? SupportStartDate { get; set; }

        [JsonPropertyName("Support_Expiry_Date")]
        public DateTime? SupportExpiryDate { get; set; }

        [JsonPropertyName("Address")]
        public string Address { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("Building_Number")]
        public string BuildingNumber { get; set; }

        [JsonPropertyName("Floor_Number")]
        public int? FloorNumber { get; set; }

        [JsonPropertyName("Appartment_Number")]
        public string ApartmentNumber { get; set; }

        [JsonPropertyName("Area")]
        public string Area { get; set; }

        [JsonPropertyName("SubArea")]
        public string SubArea { get; set; }

        [JsonPropertyName("City")]
        public string City { get; set; }

        [JsonPropertyName("Phone_Number")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("Another_Phone_Number")]
        public string AnotherPhoneNumber { get; set; }

        [JsonPropertyName("Another_Phone_Number2")]
        public string AnotherPhoneNumber2 { get; set; }

        [JsonPropertyName("E_mail")]
        public string Email { get; set; }

        // Tag may be returned as string or array from Zoho, so use object to avoid deserialization errors
        [JsonPropertyName("Tag")]
        public object Tag { get; set; }

        [JsonPropertyName("Created_By")]
        public string CreatedBy { get; set; }

        [JsonPropertyName("Modified_By")]
        public string ModifiedBy { get; set; }

        public string ZohoRecordId { get; set; }

        [JsonPropertyName("Owner")]
        public ZohoLookupDto Owner { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public List<ZohoLookupDto> ConnectedTo { get; set; }

        [JsonPropertyName("Created_Time")]
        public DateTime? CreatedTime { get; set; }

        [JsonPropertyName("Modified_Time")]
        public DateTime? ModifiedTime { get; set; }

        // ── Real "Clinic Registration" (CustomModule6) fields not covered above ──
        // These are the module's actual field API names, per the schema shared for this module.

        /// <summary>"Doctor Nme" lookup — the real field name for the clinic's linked doctor (NOT "Doctor").</summary>
        [JsonPropertyName("Doctor_Nme")]
        public ZohoLookupDto DoctorName { get; set; }

        [JsonPropertyName("Email_Opt_Out")]
        public bool? EmailOptOut { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Land_Mark")]
        public string LandMark { get; set; }

        [JsonPropertyName("Land_Line")]
        public string LandLine { get; set; }

        [JsonPropertyName("Land_Line_2")]
        public string LandLine2 { get; set; }

        [JsonPropertyName("Phone_1")]
        public string Phone1 { get; set; }

        // ── Arabic-labeled duplicate fields (auto-generated api names in this module) ──
        // Best-guess mapping based on the Arabic label; verify against Zoho if the module's
        // "الدور/المدينة/المحافظة/سعر الكشف" semantics differ from what's assumed here.

        /// <summary>اسم العيادة (Clinic Name, Arabic).</summary>
        [JsonPropertyName("field6")]
        public string ClinicNameArabic { get; set; }

        /// <summary>الخدمات (Services, Arabic).</summary>
        [JsonPropertyName("field5")]
        public List<string> ServicesArabic { get; set; }

        /// <summary>الدور (Floor, Arabic pick list).</summary>
        [JsonPropertyName("field9")]
        public string FloorArabic { get; set; }

        /// <summary>الشركات التأمينية (Insurance Companies, Arabic).</summary>
        [JsonPropertyName("field")]
        public List<string> InsuranceCompaniesArabic { get; set; }

        /// <summary>المحافظة (Governorate/City, Arabic).</summary>
        [JsonPropertyName("field11")]
        public string GovernorateArabic { get; set; }

        /// <summary>المدينة (City/Area, Arabic).</summary>
        [JsonPropertyName("field10")]
        public string CityArabic { get; set; }

        /// <summary>المميزات (Features, Arabic).</summary>
        [JsonPropertyName("field3")]
        public List<string> FeaturesArabic { get; set; }

        /// <summary>سعر الكشف (Consultation fee, Arabic label). Best-guess: mapped from FixedFee — verify.</summary>
        [JsonPropertyName("field2")]
        public string ConsultationFeeArabic { get; set; }

        /// <summary>شارع (Street, Arabic).</summary>
        [JsonPropertyName("field8")]
        public string StreetArabic { get; set; }

        /// <summary>شقة رقم (Apartment number, Arabic label).</summary>
        [JsonPropertyName("field4")]
        public int? ApartmentNumberArabic { get; set; }
    }

    public class ZohoLookupDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("National_ID2")]
        public string National_ID2 { get; set; }
    }
}
