using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoDoctorDto
    {
        // Basic Information
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("Doctor_Code")]
        public string DoctorCode { get; set; }
        
        [JsonPropertyName("Doctor_Name")]
        public string DoctorName { get; set; }
        
        [JsonPropertyName("Owner")]
        public Owner Owner { get; set; }
        
        [JsonPropertyName("Description")]
        public string Description { get; set; }
        
        [JsonPropertyName("Mobile")]
        public string Mobile { get; set; }
        
        [JsonPropertyName("Last_Activity_Time")]
        public DateTime? LastActivityTime { get; set; }
        
        [JsonPropertyName("Seniority_Level")]
        public string SeniorityLevel { get; set; }
        
        [JsonPropertyName("Doctor_Stage")]
        public string DoctorStage { get; set; }
        
        [JsonPropertyName("First_Name")]
        public string FirstName { get; set; }
        
        [JsonPropertyName("Last_Name")]
        public string LastName { get; set; }
        
        [JsonPropertyName("Salutation")]
        public string Salutation { get; set; }
        
        // Existing fields
        [JsonPropertyName("Full_Name")]
        public string FullName { get; set; }
        
        [JsonPropertyName("Full_Name_Ar")]
        public string FullNameAr { get; set; }
        
        [JsonPropertyName("Gender_Id")]
        public int GenderId { get; set; }
        
        [JsonPropertyName("Birthday")]
        public DateTime? Birthday { get; set; }
        
        [JsonPropertyName("Specialist_Id")]
        public int? SpecialistId { get; set; }
        
        [JsonPropertyName("Seniority_Level_Id")]
        public int? SeniorityLevelId { get; set; }
        
        [JsonPropertyName("Image")]
        public string Image { get; set; }
        
        [JsonPropertyName("Website")]
        public string Website { get; set; }
        
        [JsonPropertyName("Doctor_Info")]
        public string DoctorInfo { get; set; }
        
        [JsonPropertyName("Doctor_Info_Ar")]
        public string DoctorInfoAr { get; set; }
        
        [JsonPropertyName("Nationality_Id")]
        public int NationalityId { get; set; }
        
        [JsonPropertyName("National_Id")]
        public string NationalId { get; set; }
        
        [JsonPropertyName("Syndicate_Id")]
        public string SyndicateId { get; set; }
        
        [JsonPropertyName("License_Number")]
        public string LicenseNumber { get; set; }
        
        [JsonPropertyName("Facebook_Account")]
        public string FacebookAccount { get; set; }
        
        [JsonPropertyName("Status_Id")]
        public int StatusId { get; set; }
        
        [JsonPropertyName("Profile_Status")]
        public int ProfileStatus { get; set; }
        
        [JsonPropertyName("Created_Date")]
        public DateTime? CreatedDate { get; set; }
        
        [JsonPropertyName("Updated_Date")]
        public DateTime? UpdatedDate { get; set; }
        
        [JsonPropertyName("Nick_Name")]
        public string NickName { get; set; }
        
        [JsonPropertyName("Nick_Name_Ar")]
        public string NickNameAr { get; set; }
        
        // Navigation properties as strings for Zoho
        [JsonPropertyName("Gender")]
        public string GenderName { get; set; }
        
        [JsonPropertyName("Specialization")]
        public string SpecializationName { get; set; }
        
        [JsonPropertyName("Seniority_Level")]
        public string SeniorityLevelName { get; set; }
        
        [JsonPropertyName("Nationality")]
        public string NationalityName { get; set; }
        
        // User related fields
        [JsonPropertyName("User_Id")]
        public int UserId { get; set; }
        
        [JsonPropertyName("Email")]
        public string Email { get; set; }
        
        [JsonPropertyName("Phone_Number")]
        public string PhoneNumber { get; set; }
        
        // Collections as comma-separated strings for Zoho
        [JsonPropertyName("Sub_Specialists")]
        public string SubSpecialists { get; set; }
        
        [JsonPropertyName("Certificates")]
        public string Certificates { get; set; }
        
        [JsonPropertyName("Medical_Examination_Types")]
        public string MedicalExaminationTypes { get; set; }
        
        // Zoho CRM specific fields
        [JsonPropertyName("Created_By")]
        public User CreatedBy { get; set; }
        
        [JsonPropertyName("Modified_By")]
        public User ModifiedBy { get; set; }
        
        [JsonPropertyName("Created_Time")]
        public DateTime? CreatedTime { get; set; }
        
        [JsonPropertyName("Modified_Time")]
        public DateTime? ModifiedTime { get; set; }
    }

    public class Owner
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("email")]
        public string Email { get; set; }
    }
    
    public class User
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("email")]
        public string Email { get; set; }
    }
}
