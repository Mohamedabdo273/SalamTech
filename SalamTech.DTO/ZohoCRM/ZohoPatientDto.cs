using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for the Patients module in Zoho CRM — maps to the Accounts module (API name: Accounts).
    /// </summary>
    public class ZohoPatientDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        // ─── Name fields (English) ───────────────────────────────────────────
        /// <summary>API: Account_Name — First Name</summary>
        [JsonPropertyName("Account_Name")]
        public string FirstName { get; set; }

        [JsonPropertyName("Last_Name")]
        public string LastName { get; set; }

        [JsonPropertyName("Middel_Name")]
        public string MiddleName { get; set; }

        // ─── Name fields (Arabic) ────────────────────────────────────────────
        /// <summary>API: field — الاسم الأول</summary>
        [JsonPropertyName("field")]
        public string FirstNameAr { get; set; }

        /// <summary>API: field1 — الاسم الثاني</summary>
        [JsonPropertyName("field1")]
        public string MiddleNameAr { get; set; }

        /// <summary>API: field2 — الاسم الاخير</summary>
        [JsonPropertyName("field2")]
        public string LastNameAr { get; set; }

        // ─── Contact ─────────────────────────────────────────────────────────
        [JsonPropertyName("Phone_1")]
        public string Phone { get; set; }

        [JsonPropertyName("Phone")]
        public string Phone2 { get; set; }

        // ─── Personal info ───────────────────────────────────────────────────
        /// <summary>Format: yyyy-MM-dd</summary>
        [JsonPropertyName("Birthday")]
        public string Birthday { get; set; }

        /// <summary>Pick list: Male / Female</summary>
        [JsonPropertyName("Gender1")]
        public string Gender { get; set; }

        /// <summary>Pick list: A+ / A- / B+ / B- / AB+ / AB- / O+ / O-</summary>
        [JsonPropertyName("BloodType")]
        public string BloodType { get; set; }

        [JsonPropertyName("National_Id")]
        public string NationalId { get; set; }

        /// <summary>Maps to Patient.Id in local DB</summary>
        [JsonPropertyName("Account_Number")]
        public long? PatientNumber { get; set; }

        /// <summary>Local unique code — PAT-XXXXXXXXXXXX. Used as upsert duplicate-check key.</summary>
        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Occupation")]
        public string Occupation { get; set; }

        [JsonPropertyName("Account_Type")]
        public string PatientType { get; set; }

        [JsonPropertyName("SpecialityName")]
        public string Speciality { get; set; }

        // ─── Medical info ────────────────────────────────────────────────────
        [JsonPropertyName("Chronic_Diseases")]
        public string ChronicDiseases { get; set; }

        [JsonPropertyName("Current_Medication")]
        public string CurrentMedication { get; set; }

        [JsonPropertyName("Past_Medication")]
        public string PastMedication { get; set; }

        [JsonPropertyName("Prescriptions")]
        public string Prescriptions { get; set; }

        [JsonPropertyName("Injuries")]
        public string Injuries { get; set; }

        [JsonPropertyName("Surgeries")]
        public string Surgeries { get; set; }

        [JsonPropertyName("Height")]
        public double? Height { get; set; }

        [JsonPropertyName("Weight")]
        public double? Weight { get; set; }

        [JsonPropertyName("SugarLevel")]
        public string SugarLevel { get; set; }

        [JsonPropertyName("Pressure")]
        public string Pressure { get; set; }

        // ─── Allergies ───────────────────────────────────────────────────────
        /// <summary>Multiselect — each value in format "Buckwheat/الحنطة السوداء"</summary>
        [JsonPropertyName("Food_Allergies")]
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> FoodAllergies { get; set; }

        /// <summary>Multiselect — each value in format "Tetracycline/تتراسيكلين"</summary>
        [JsonPropertyName("Medical_Allergies")]
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> MedicalAllergies { get; set; }

        [JsonPropertyName("Other_Allergies")]
        public string OtherAllergies { get; set; }

        // ─── Address ─────────────────────────────────────────────────────────
        /// <summary>Pick list — format: "Egypt/مصر"</summary>
        [JsonPropertyName("Choose_Country")]
        public string Country { get; set; }

        /// <summary>Pick list — format: "Matrouh/مطروح"</summary>
        [JsonPropertyName("City")]
        public string City { get; set; }

        /// <summary>Pick list — format: "Marsa Matrouh/مرسى مطروح"</summary>
        [JsonPropertyName("Area")]
        public string Area { get; set; }

        [JsonPropertyName("Street")]
        public string Street { get; set; }

        [JsonPropertyName("Building_Number")]
        public long? BuildingNumber { get; set; }

        [JsonPropertyName("Floor")]
        public string Floor { get; set; }

        [JsonPropertyName("Appartment_Number")]
        public long? ApartmentNumber { get; set; }

        // ─── Other ───────────────────────────────────────────────────────────
        [JsonPropertyName("Description")]
        public string Description { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("Owner")]
        public Owner Owner { get; set; }
    }
}
