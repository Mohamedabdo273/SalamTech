using System;
using System.Collections.Generic;
using System.Text.Json;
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
        
        // Alternative phone field as per Zoho API name
        [JsonPropertyName("Phone")]
        public string Phone { get; set; }
        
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
        
        // Alternate API names without underscore
        [JsonPropertyName("FullName")]
        public string FullNameAlt { get; set; }
        
        [JsonPropertyName("Full_Name_Ar")]
        public string FullNameAr { get; set; }
        
        [JsonPropertyName("FullNameAr")]
        public string FullNameArAlt { get; set; }
        
        [JsonPropertyName("Gender_Id")]
        public int GenderId { get; set; }
        
        [JsonPropertyName("Birthday")]
        public DateTime? Birthday { get; set; }
        
        [JsonPropertyName("BirthDay")]
        public DateTime? BirthDay { get; set; }
        
        [JsonPropertyName("Specialist_Id")]
        public int? SpecialistId { get; set; }
        
        [JsonPropertyName("Seniority_Level_Id")]
        public int? SeniorityLevelId { get; set; }
        
        [JsonPropertyName("Record_Image")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Image { get; set; }
        
        // Document images (File Upload fields in Zoho)
        // Medical License / Clinic License photos
        [JsonPropertyName("Medical_License_or_Clinic_License_Photo1")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string MedicalLicensePhoto1 { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo2")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string MedicalLicensePhoto2 { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo3")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string MedicalLicensePhoto3 { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo4")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string MedicalLicensePhoto4 { get; set; }

        // National ID photos
        [JsonPropertyName("National_Id_Photo1")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string NationalIdPhoto1 { get; set; }

        [JsonPropertyName("National_Id_Photo2")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string NationalIdPhoto2 { get; set; }

        // Syndicate ID photo
        [JsonPropertyName("Syndicate_Id_Photo")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string SyndicateIdPhoto { get; set; }

        // Form and Approvel fields (two independent Zoho fields)
        [JsonPropertyName("Form")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Form { get; set; }

        [JsonPropertyName("Approvel")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Approval { get; set; }
        
        [JsonPropertyName("Website")]
        public string Website { get; set; }
        
        [JsonPropertyName("Doctor_Info")]
        public string DoctorInfo { get; set; }
        
        [JsonPropertyName("Doctor_Info_Ar")]
        public string DoctorInfoAr { get; set; }
        
        [JsonPropertyName("Nationality_Id")]
        public int NationalityId { get; set; }
        
        [JsonPropertyName("National_Id")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string NationalId { get; set; }
        
        [JsonPropertyName("National_ID2")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string NationalId2 { get; set; }
        
        [JsonPropertyName("Syndicate_Id")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string SyndicateId { get; set; }
        
        // Alternate API name variant
        [JsonPropertyName("Syndicate_ID")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string SyndicateId2 { get; set; }
        
        [JsonPropertyName("License_Number")]
        [JsonConverter(typeof(FlexibleStringConverter))]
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
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string GenderName { get; set; }
        
        [JsonPropertyName("GenderName")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string GenderNameAlt { get; set; }
        
        [JsonPropertyName("Specialization")]
        public string SpecializationName { get; set; }
        
        [JsonPropertyName("SpecialityName")]
        public string SpecialityName { get; set; }
        
        
        
        [JsonPropertyName("Nationality")]
        public string NationalityName { get; set; }
        
        // User related fields
        [JsonPropertyName("User_Id")]
        public int UserId { get; set; }
        
        [JsonPropertyName("Email")]
        public string Email { get; set; }
        
        [JsonPropertyName("Phone_Number")]
        public string PhoneNumber { get; set; }
        
        // Password field (if present in Zoho Contacts as a custom field)
        [JsonPropertyName("Password")]
        public string Password { get; set; }
        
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

    // Converts numeric or string JSON values into string properties safely
    public class FlexibleStringConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();
                case JsonTokenType.Number:
                    if (reader.TryGetInt64(out long l))
                        return l.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    if (reader.TryGetDecimal(out decimal d))
                        return d.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    return reader.GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture);
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.True:
                case JsonTokenType.False:
                    return reader.GetBoolean().ToString();
                case JsonTokenType.StartArray:
                    using (var docArr = JsonDocument.ParseValue(ref reader))
                    {
                        var arr = docArr.RootElement;
                        if (arr.GetArrayLength() == 0) return null;
                        var first = arr[0];
                        if (first.ValueKind == JsonValueKind.String)
                            return first.GetString();
                        if (first.ValueKind == JsonValueKind.Number)
                            return first.ToString();
                        if (first.ValueKind == JsonValueKind.Object)
                        {
                            if (first.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String)
                                return nameProp.GetString();
                            return first.ToString();
                        }
                        return first.ToString();
                    }
                default:
                    using (var doc = JsonDocument.ParseValue(ref reader))
                    {
                        return doc.RootElement.ToString();
                    }
            }
        }

        public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(value);
            }
        }
    }
}
