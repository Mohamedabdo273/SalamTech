using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for pushing PolyClinic Doctor data to Zoho CustomModule4.
    /// Maps from local Doctor entity linked to PolyClinic to Zoho record.
    /// </summary>
    public class ZohoPolyClinicDoctorPushDto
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

        [JsonPropertyName("First_Name_Arabic")]
        public string FirstNameArabic { get; set; }

        [JsonPropertyName("Middel_Name")]
        public string MiddleName { get; set; }

        [JsonPropertyName("Middel_Name_Arabic")]
        public string MiddleNameArabic { get; set; }

        [JsonPropertyName("Last_Name")]
        public string LastName { get; set; }

        [JsonPropertyName("Last_Name_Arabic")]
        public string LastNameArabic { get; set; }

        [JsonPropertyName("Last_Name1")]
        public string LastName1 { get; set; }

        [JsonPropertyName("NickName_English")]
        public string NickNameEnglish { get; set; }

        [JsonPropertyName("NickName_Arabic")]
        public string NickNameArabic { get; set; }

        [JsonPropertyName("National_ID2")]
        public string NationalId { get; set; }

        [JsonPropertyName("Phone")]
        public string Phone { get; set; }

        [JsonPropertyName("PhoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Email_1")]
        public string Email1 { get; set; }

        [JsonPropertyName("Password")]
        public string Password { get; set; }

        [JsonPropertyName("GenderName")]
        public string Gender { get; set; }

        [JsonPropertyName("SpecialityName")]
        public string Speciality { get; set; }

        [JsonPropertyName("Seniority_Level")]
        public string SeniorityLevel { get; set; }

        [JsonPropertyName("Doctor_Stage")]
        public string DoctorStage { get; set; }

        [JsonPropertyName("Doctor_Info")]
        public string DoctorInfo { get; set; }

        [JsonPropertyName("Doctor_Info_Arabic")]
        public string DoctorInfoArabic { get; set; }

        [JsonPropertyName("Syndicate_ID1")]
        public object SyndicateId { get; set; }

        [JsonPropertyName("License_Number1")]
        public object LicenseNumber { get; set; }

        [JsonPropertyName("BirthDay")]
        public string BirthDate { get; set; }

        [JsonPropertyName("BirthDay1")]
        public string BirthDate1 { get; set; }

        [JsonIgnore]
        public string BirthDateAlt { get; set; }

        [JsonPropertyName("Subspecialties")]
        public string Subspecialties { get; set; }

        [JsonPropertyName("Subspecialties1")]
        public List<string> SubspecialtiesMulti { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; } // File/Image

        [JsonPropertyName("National_ID_Front")]
        public object NationalIdFront { get; set; } // File/Image

        [JsonPropertyName("National_ID_Back")]
        public object NationalIdBack { get; set; } // File/Image

        [JsonPropertyName("Syndicate")]
        public object SyndicatePhoto { get; set; } // File/Image

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo1")]
        public object MedicalLicensePhoto { get; set; } // File/Image

        [JsonPropertyName("Clinic_License_Photo")]
        public object ClinicLicensePhoto { get; set; } // File/Image

        [JsonPropertyName("Approvel")]
        public object ApprovalPhoto { get; set; } // File/Image

        [JsonPropertyName("Certificate_Photo")]
        public object CertificatePhoto { get; set; } // File/Image

        [JsonPropertyName("CertificateTitle")]
        public string CertificateTitle { get; set; }

        [JsonPropertyName("CertificateTitle_Arabic")]
        public string CertificateTitleArabic { get; set; }

        [JsonPropertyName("CertificateDescription")]
        public string CertificateDescription { get; set; }

        [JsonPropertyName("CertificateDescription_Arabic")]
        public string CertificateDescriptionArabic { get; set; }

        [JsonPropertyName("CertificateYear")]
        public string CertificateYear { get; set; }

        [JsonPropertyName("PolyClinic")]
        public object PolyClinic { get; set; } // Lookup to HealthEntity
    }
}
