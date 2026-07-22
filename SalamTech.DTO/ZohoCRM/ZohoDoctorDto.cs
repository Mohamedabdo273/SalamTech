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
        private string _fullName;
        private string _fullNameAr;
        private string _doctorInfoArabic;
        private string _nationalId;
        private string _syndicateId;
        private object _profileImage;

        // Basic Information
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonIgnore]
        public string DoctorCode
        {
            get => !string.IsNullOrWhiteSpace(Code) ? Code : Id;
            set
            {
                Code = value;
                if (string.IsNullOrWhiteSpace(Id))
                    Id = value;
            }
        }

        [JsonIgnore]
        public string DoctorName
        {
            get => FullName;
            set => FullName = value;
        }
        
        [JsonPropertyName("Owner")]
        public Owner Owner { get; set; }

        [JsonPropertyName("Assistant")]
        public string Assistant { get; set; }

        [JsonPropertyName("Asst_Phone")]
        public string AssistantPhone { get; set; }


        // Country API name is "Pick_List_1" in this custom module
        [JsonPropertyName("Pick_List_1")]
        public string Country { get; set; }

        [JsonPropertyName("Description")]
        public string Description { get; set; }
        
        [JsonPropertyName("Mobile")]
        public string Mobile
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }
        
        [JsonPropertyName("Phone")]
        public string Phone
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }
        
        [JsonPropertyName("Last_Activity_Time")]
        public DateTime? LastActivityTime { get; set; }
        
        [JsonPropertyName("Seniority_Level")]
        public string SeniorityLevel { get; set; }
        
        [JsonPropertyName("Doctor_Stage")]
        public string DoctorStage { get; set; }

        [JsonPropertyName("Doctor_Stage1")]
        public string DoctorStage1 { get; set; }
        
        [JsonPropertyName("First_Name")]
        public string FirstName { get; set; }

        [JsonPropertyName("Middel_Name")]
        public string MiddleName { get; set; }

        [JsonIgnore]
        public string Middel_Name
        {
            get => MiddleName;
            set => MiddleName = value;
        }

        [JsonPropertyName("LastName")]
        public string LastName { get; set; }

        // Arabic name fields - actual Zoho API names are field3, field4, field
        [JsonPropertyName("field3")]
        public string FirstNameArabic { get; set; }

        [JsonPropertyName("field4")]
        public string MiddleNameArabic { get; set; }

        [JsonPropertyName("field")]
        public string LastNameArabic { get; set; }

        // اسم الشهرة (NickName Arabic)
        [JsonPropertyName("field1")]
        public string NickNameArabic { get; set; }

        // Full Name Arabic formula
        [JsonPropertyName("field2")]
        public string FullNameArFormula { get; set; }
        
        [JsonPropertyName("Salutation")]
        public string Salutation { get; set; }
        
        // "Name" API field = "FirstName" display label in Zoho (module's primary Name field)
        [JsonPropertyName("Name")]
        public string FullName
        {
            get => _fullName;
            set => _fullName = value;
        }

        // Full_Name = Zoho formula field (computed full name)
        [JsonPropertyName("Full_Name")]
        public string FullNameFormula { get; set; }

        [JsonIgnore]
        public string FullNameAlt
        {
            get => FullName;
            set => FullName = value;
        }

        [JsonPropertyName("FullNameAr")]
        public string FullNameAr
        {
            get => _fullNameAr;
            set => _fullNameAr = value;
        }

        [JsonIgnore]
        public string FullNameArAlt
        {
            get => FullNameAr ?? FullNameArFormula;
            set => _fullNameAr = value;
        }
        
        [JsonIgnore]
        [JsonPropertyName("Gender_Id")]
        public int? GenderId { get; set; }
        
        [JsonPropertyName("BirthDay")]
        public DateTime? BirthDay { get; set; }

        [JsonPropertyName("Date_of_Birth")]
        public DateTime? DateOfBirth
        {
            get => BirthDay;
            set => BirthDay = value;
        }

        [JsonIgnore]
        public DateTime? Birthday
        {
            get => BirthDay;
            set => BirthDay = value;
        }
        
        [JsonIgnore]
        [JsonPropertyName("Specialist_Id")]
        public int? SpecialistId { get; set; }
        
        [JsonIgnore]
        [JsonPropertyName("Seniority_Level_Id")]
        public int? SeniorityLevelId { get; set; }
        
        [JsonPropertyName("Record_Image")]
        public object ProfileImage
        {
            get => _profileImage;
            set => _profileImage = value;
        }

        [JsonIgnore]
        public object Image
        {
            get => ProfileImage;
            set => ProfileImage = value;
        }

        [JsonPropertyName("Certificate_Description")]
        public string CertificateDescription { get; set; }

        [JsonPropertyName("Certificate_Description_Arabic")]
        public string CertificateDescriptionArabic { get; set; }

        [JsonPropertyName("Certificate_Photo")]
        public object CertificatePhoto { get; set; }

        [JsonPropertyName("Certificate_Photo2")]
        public object CertificatePhoto2 { get; set; }

        [JsonPropertyName("Certificate_Photo3")]
        public object CertificatePhoto3 { get; set; }

        [JsonPropertyName("Certificate_Title")]
        public string CertificateTitle { get; set; }

        [JsonPropertyName("Single_Line_23")]
        public string CertificateTitleArabic { get; set; }

        [JsonPropertyName("Clinic_License_Photo")]
        public List<ZohoImageUploadDto> ClinicLicensePhoto { get; set; }

        [JsonPropertyName("Connected_To__s")]
        public object ConnectedTo { get; set; }

       

        [JsonPropertyName("Department")]
        public string Department { get; set; }

        [JsonPropertyName("Doctor_Info")]
        public string DoctorInfo { get; set; }

        [JsonPropertyName("Doctor_Info_Arabic")]
        public string DoctorInfoArabic
        {
            get => _doctorInfoArabic;
            set => _doctorInfoArabic = value;
        }

        [JsonIgnore]
        public string DoctorInfoAr
        {
            get => DoctorInfoArabic;
            set => DoctorInfoArabic = value;
        }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonIgnore]
        public string PrimaryEmail
        {
            get => Email;
            set => Email = value;
        }

        [JsonPropertyName("Email_1")]
        public string Email1 { get; set; }

        [JsonPropertyName("Email_Opt_Out")]
        public bool? EmailOptOut { get; set; }

        [JsonPropertyName("Fax")]
        public string Fax { get; set; }

        [JsonPropertyName("Facebook_Account")]
        public string FacebookAccount { get; set; }

        [JsonPropertyName("FirstName")]
        public string FirstNameValue { get; set; }

        [JsonPropertyName("Formula_1")]
        public string Formula1 { get; set; }

        [JsonPropertyName("Gender_Name")]
        public string GenderName { get; set; }

        [JsonIgnore]
        public List<string> GenderNameAlt { get; set; }

        [JsonPropertyName("Home_Phone")]
        public string HomePhone { get; set; }

        [JsonPropertyName("Lead_Source")]
        public string LeadSource { get; set; }

        [JsonPropertyName("National_Id_Photo1")]
        public object NationalIdPhoto1 { get; set; }

        [JsonPropertyName("National_Id_Photo2")]
        public object NationalIdPhoto2 { get; set; }

        [JsonPropertyName("Syndicate_Id_Photo")]
        public object SyndicateIdPhoto { get; set; }

        [JsonPropertyName("Form")]
        public object Form { get; set; }

        [JsonPropertyName("Approvel")]
        public object Approval { get; set; }

        [JsonIgnore]
        public List<string> NationalIdPhotoUrls { get; set; }
        
        [JsonIgnore]
        public List<string> FormUrls { get; set; }
        
        [JsonIgnore]
        public List<string> ApprovalUrls { get; set; }

        [JsonPropertyName("Mailing_City")]
        public string MailingCity { get; set; }

        [JsonPropertyName("Mailing_Country")]
        public string MailingCountry { get; set; }

        [JsonPropertyName("Mailing_State")]
        public string MailingState { get; set; }

        [JsonPropertyName("Mailing_Street")]
        public string MailingStreet { get; set; }

        [JsonPropertyName("Mailing_Zip")]
        public string MailingZip { get; set; }

        [JsonPropertyName("Medical_License_Photo")]
        public List<ZohoImageUploadDto> MedicalLicensePhoto { get; set; }

        [JsonIgnore]
        public List<ZohoImageUploadDto> MedicalLicensePhoto1
        {
            get => MedicalLicensePhoto;
            set => MedicalLicensePhoto = value;
        }

        [JsonIgnore]
        public List<ZohoImageUploadDto> MedicalLicensePhoto2 { get; set; }

        [JsonIgnore]
        public List<ZohoImageUploadDto> MedicalLicensePhoto3 { get; set; }

        [JsonIgnore]
        public List<ZohoImageUploadDto> MedicalLicensePhoto4 { get; set; }
        
        [JsonPropertyName("Website")]
        public string Website { get; set; }

        [JsonPropertyName("Modified_By")]
        public User ModifiedBy { get; set; }

        // Zoho API name is "National_ID" (not National_ID1)
        [JsonPropertyName("National_ID")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string NationalId
        {
            get => _nationalId;
            set => _nationalId = value;
        }

        [JsonIgnore]
        public string NationalId2
        {
            get => NationalId;
            set => NationalId = value;
        }

        // NickName API name is "NickName" (English nickname)
        [JsonPropertyName("NickName")]
        public string NickNameEnglish { get; set; }

        [JsonIgnore]
        public string NickName
        {
            get => NickNameEnglish;
            set => NickNameEnglish = value;
        }

        [JsonIgnore]
        public string NickNameAr
        {
            get => NickNameArabic;
            set => NickNameArabic = value;
        }

        [JsonPropertyName("Other_City")]
        public string OtherCity { get; set; }

        [JsonPropertyName("Other_Country")]
        public string OtherCountry { get; set; }

        [JsonPropertyName("Other_Phone")]
        public string OtherPhone { get; set; }

        [JsonPropertyName("Other_State")]
        public string OtherState { get; set; }

        [JsonPropertyName("Other_Street")]
        public string OtherStreet { get; set; }

        [JsonPropertyName("Other_Zip")]
        public string OtherZip { get; set; }

        [JsonPropertyName("Account_Name")]
        public object AccountName { get; set; }

        [JsonPropertyName("Reporting_To")]
        public object ReportingTo { get; set; }

        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("Skype_ID")]
        public string SkypeId { get; set; }

        // Zoho API name is "Specialty_Name" (not Speciality_Name)
        [JsonPropertyName("Specialty_Name")]
        public string SpecialityName { get; set; }

        [JsonIgnore]
        public string SpecializationName
        {
            get => SpecialityName;
            set => SpecialityName = value;
        }

        [JsonPropertyName("Syndicate_ID")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string SyndicateId
        {
            get => _syndicateId;
            set => _syndicateId = value;
        }

        [JsonIgnore]
        public string SyndicateId2
        {
            get => SyndicateId;
            set => SyndicateId = value;
        }

        [JsonPropertyName("Tag")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Tag { get; set; }

        [JsonPropertyName("Title")]
        public string Title { get; set; }

        [JsonPropertyName("Twitter")]
        public string Twitter { get; set; }

        [JsonPropertyName("Year")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string Year { get; set; }

        [JsonIgnore]
        public int? CertificateYear
        {
            get
            {
                if (int.TryParse(Year, out var year))
                    return year;

                return null;
            }
            set => Year = value?.ToString();
        }

        [JsonIgnore]
        [JsonPropertyName("Nationality_Id")]
        public int NationalityId { get; set; }
        
        [JsonPropertyName("License_Number")]
        [JsonConverter(typeof(FlexibleStringConverter))]
        public string LicenseNumber { get; set; }

        [JsonIgnore]
        [JsonPropertyName("Status_Id")]
        public int StatusId { get; set; }

        [JsonIgnore]
        [JsonPropertyName("Profile_Status")]
        public int ProfileStatus { get; set; }

        [JsonIgnore]
        [JsonPropertyName("Created_Date")]
        public DateTime? CreatedDate { get; set; }

        [JsonIgnore]
        [JsonPropertyName("Updated_Date")]
        public DateTime? UpdatedDate { get; set; }
        
        [JsonPropertyName("Subspecialties")]
        [JsonConverter(typeof(FlexibleStringListConverter))]
        public List<string> Subspecialties { get; set; }

        [JsonIgnore]
        [JsonPropertyName("Nationality")]
        public string NationalityName { get; set; }

        [JsonIgnore]
        [JsonPropertyName("User_Id")]
        public int? UserId { get; set; }
        
        [JsonPropertyName("PhoneNumber")]
        public string PhoneNumber
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }

        [JsonPropertyName("Phone_Number")]
        public string PhoneNumberLegacy
        {
            get => _phoneNumber;
            set => _phoneNumber = value;
        }
        
        [JsonPropertyName("Password")]
        public string Password { get; set; }
        
        [JsonIgnore]
        public string SubSpecialists { get; set; }
        
        [JsonIgnore]
        [JsonPropertyName("Certificates")]
        public string Certificates { get; set; }
        
        [JsonIgnore]
        [JsonPropertyName("Medical_Examination_Types")]
        public string MedicalExaminationTypes { get; set; }
        
        [JsonPropertyName("Created_By")]
        public User CreatedBy { get; set; }

        [JsonIgnore]
        [JsonPropertyName("Created_Time")]
        public DateTime? CreatedTime { get; set; }

        [JsonIgnore]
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

        [JsonPropertyName("attachment_Id")]
        public string AttachmentId { get; set; }

        [JsonPropertyName("fields_attachment_id")]
        public string FieldsAttachmentId { get; set; }

        [JsonPropertyName("file_name")]
        public string FileName { get; set; }

        [JsonPropertyName("file_Name")]
        public string FileNameAlt { get; set; }

        [JsonPropertyName("download_url")]
        public string DownloadUrl { get; set; }

        [JsonPropertyName("download_Url")]
        public string DownloadUrlAlt { get; set; }

        [JsonIgnore]
        public string ResolvedDownloadUrl
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(DownloadUrl)) return DownloadUrl;
                if (!string.IsNullOrWhiteSpace(DownloadUrlAlt)) return DownloadUrlAlt;
                return null;
            }
        }

        [JsonIgnore]
        public string ResolvedAttachmentId
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(FieldsAttachmentId)) return FieldsAttachmentId;
                if (!string.IsNullOrWhiteSpace(AttachmentId)) return AttachmentId;
                if (!string.IsNullOrWhiteSpace(Id)) return Id;
                return null;
            }
        }

        [JsonIgnore]
        public string ResolvedFileName =>
            !string.IsNullOrWhiteSpace(FileName) ? FileName : FileNameAlt;

        public override string ToString()
        {
            return $"ZohoImageUploadDto(AttachmentId={ResolvedAttachmentId ?? "null"}, FileName={ResolvedFileName ?? "null"}, DownloadUrl={ResolvedDownloadUrl ?? "null"})";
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