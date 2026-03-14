using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoDoctorDto
    {
        private string _phoneNumber;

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
        
        [JsonPropertyName("Middel_Name")]
        public string MiddleName { get; set; }
        
        [JsonPropertyName("Last_Name")]
        public string LastName { get; set; }
        
        [JsonPropertyName("First_Name_Arabic")]
        public string FirstNameArabic { get; set; }
        
        [JsonPropertyName("Middel_Name_Arabic")]
        public string MiddleNameArabic { get; set; }
        
        [JsonPropertyName("Last_Name_Arabic")]
        public string LastNameArabic { get; set; }
        
        [JsonPropertyName("NickName_English")]
        public string NickNameEnglish { get; set; }
        
        [JsonPropertyName("NickName_Arabic")]
        public string NickNameArabic { get; set; }
        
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
        public object Image { get; set; }
        
        // Document images (Image Upload fields in Zoho)
        // Image Upload fields return Array of objects, not File Upload format
        // Medical License / Clinic License photos
        [JsonPropertyName("Medical_License_or_Clinic_License_Photo1")]
        public List<ZohoImageUploadDto> MedicalLicensePhoto1 { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo2")]
        public List<ZohoImageUploadDto> MedicalLicensePhoto2 { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo3")]
        public List<ZohoImageUploadDto> MedicalLicensePhoto3 { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo4")]
        public List<ZohoImageUploadDto> MedicalLicensePhoto4 { get; set; }

        // National ID photos
        [JsonPropertyName("National_Id_Photo1")]
        public object NationalIdPhoto1 { get; set; }

        [JsonPropertyName("National_Id_Photo2")]
        public object NationalIdPhoto2 { get; set; }

        // Syndicate ID photo
        [JsonPropertyName("Syndicate_Id_Photo")]
        public object SyndicateIdPhoto { get; set; }

        // Form and Approvel fields (two independent Zoho fields)
        [JsonPropertyName("Form")]
        public object Form { get; set; }

        [JsonPropertyName("Approvel")]
        public object Approval { get; set; }

        // Lists for multiple documents of same type (not sent to Zoho, used internally for uploads)
        [JsonIgnore]
        public List<string> NationalIdPhotoUrls { get; set; }
        
        [JsonIgnore]
        public List<string> FormUrls { get; set; }
        
        [JsonIgnore]
        public List<string> ApprovalUrls { get; set; }
        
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
        public object GenderName { get; set; }
        
        // Multiselect field in Zoho
        [JsonPropertyName("GenderName")]
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> GenderNameAlt { get; set; }
        
        [JsonPropertyName("Specialization")]
        public string SpecializationName { get; set; }
        
        [JsonPropertyName("SpecialityName")]
        public string SpecialityName { get; set; }
        
        // Multi-selection field for subspecialties
        [JsonPropertyName("Subspecialties")]
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> Subspecialties { get; set; }
        
        [JsonPropertyName("Nationality")]
        public string NationalityName { get; set; }
        
        // User related fields
        [JsonPropertyName("User_Id")]
        public int UserId { get; set; }
        
        [JsonPropertyName("Email_1")]
        public string Email { get; set; }
        
        [JsonPropertyName("PhoneNumber")]
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }

        // Backward compatibility if Zoho still returns the old field name
        [JsonPropertyName("Phone_Number")]
        public string PhoneNumberLegacy
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }
        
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

    /// <summary>
    /// Represents a single item in Zoho Image Upload field (array response).
    /// Image Upload fields return Array of objects with id, file_name, download_url
    /// </summary>
    public class ZohoImageUploadDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("file_name")]
        public string FileName { get; set; }

        [JsonPropertyName("download_url")]
        public string DownloadUrl { get; set; }

        public override string ToString()
        {
            return $"ZohoImageUploadDto(Id={Id ?? "null"}, FileName={FileName ?? "null"}, DownloadUrl={DownloadUrl ?? "null"})";
        }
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

    // Converts arrays or delimited strings into a List<string> of names/values
    public class FlexibleStringListConverter : JsonConverter<List<string>>
    {
        public override List<string> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var result = new List<string>();
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.String:
                    var s = reader.GetString();
                    if (!string.IsNullOrWhiteSpace(s))
                    {
                        result = s.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                  .Select(x => x.Trim())
                                  .Where(x => !string.IsNullOrWhiteSpace(x))
                                  .ToList();
                    }
                    return result;
                case JsonTokenType.StartArray:
                    using (var docArr = JsonDocument.ParseValue(ref reader))
                    {
                        foreach (var el in docArr.RootElement.EnumerateArray())
                        {
                            if (el.ValueKind == JsonValueKind.String)
                            {
                                var v = el.GetString();
                                if (!string.IsNullOrWhiteSpace(v)) result.Add(v.Trim());
                            }
                            else if (el.ValueKind == JsonValueKind.Number)
                            {
                                result.Add(el.ToString());
                            }
                            else if (el.ValueKind == JsonValueKind.Object)
                            {
                                if (el.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String)
                                {
                                    var v = nameProp.GetString();
                                    if (!string.IsNullOrWhiteSpace(v)) result.Add(v.Trim());
                                }
                                else
                                {
                                    result.Add(el.ToString());
                                }
                            }
                            else
                            {
                                result.Add(el.ToString());
                            }
                        }
                    }
                    return result;
                default:
                    using (var doc = JsonDocument.ParseValue(ref reader))
                    {
                        var raw = doc.RootElement.ToString();
                        if (!string.IsNullOrWhiteSpace(raw))
                        {
                            result = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                                        .Select(x => x.Trim())
                                        .Where(x => !string.IsNullOrWhiteSpace(x))
                                        .ToList();
                        }
                        return result;
                    }
            }
        }

        public override void Write(Utf8JsonWriter writer, List<string> value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStartArray();
                foreach (var v in value)
                {
                    writer.WriteStringValue(v);
                }
                writer.WriteEndArray();
            }
        }
    }
}
