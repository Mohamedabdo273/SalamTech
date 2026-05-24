using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for PolyClinic doctor data from Zoho CRM CustomModule4.
    /// </summary>
    public class ZohoPolyClinicDoctorDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string Code { get; set; }

        [JsonPropertyName("PolyClinic")]
        public object PolyClinic { get; set; }

        [JsonPropertyName("Name")]
        public string FirstName { get; set; }

        [JsonPropertyName("First_Name_Arabic")]
        public string FirstNameArabic { get; set; }

        [JsonPropertyName("Middel_Name")]
        public string MiddelName { get; set; }

        [JsonPropertyName("Middel_Name_Arabic")]
        public string MiddelNameArabic { get; set; }

        [JsonPropertyName("Last_Name1")]
        public string LastName { get; set; }

        [JsonPropertyName("Last_Name")]
        public string LastNameAlt { get; set; }

        [JsonPropertyName("Last_Name_Arabic")]
        public string LastNameArabic { get; set; }

        [JsonPropertyName("NickName_English")]
        public string NickNameEnglish { get; set; }

        [JsonPropertyName("NickName_Arabic")]
        public string NickNameArabic { get; set; }

        [JsonPropertyName("National_ID2")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string NationalId { get; set; }

        [JsonPropertyName("Phone")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string Phone { get; set; }

        [JsonPropertyName("PhoneNumber")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("Email")]
        public string Email { get; set; }

        [JsonPropertyName("Email_1")]
        public string SecondaryEmail { get; set; }

        [JsonPropertyName("GenderName")]
        public string GenderName { get; set; }

        [JsonPropertyName("SpecialityName")]
        public string SpecialityName { get; set; }

        [JsonPropertyName("Seniority_Level")]
        public string SeniorityLevel { get; set; }

        [JsonPropertyName("Doctor_Stage")]
        public string DoctorStage { get; set; }

        [JsonPropertyName("Doctor_Info")]
        public string DoctorInfo { get; set; }

        [JsonPropertyName("Doctor_Info_Arabic")]
        public string DoctorInfoArabic { get; set; }

        [JsonPropertyName("Syndicate_ID1")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string SyndicateId { get; set; }

        [JsonPropertyName("License_Number1")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string LicenseNumber { get; set; }

        [JsonPropertyName("BirthDay1")]
        public DateTime? BirthDayDate { get; set; }

        [JsonPropertyName("BirthDay")]
        public DateTime? BirthDayDateTime { get; set; }

        [JsonPropertyName("BirthDay65")]
        public DateTime? BirthDayAlt { get; set; }

        [JsonPropertyName("Subspecialties1")]
        public List<string> SubspecialtiesMulti { get; set; }

        [JsonPropertyName("Subspecialties")]
        public string SubspecialtiesSingle { get; set; }

        [JsonPropertyName("Password")]
        public string Password { get; set; }

        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        [JsonPropertyName("National_ID_Front")]
        public object NationalIdFront { get; set; }

        [JsonPropertyName("National_ID_Back")]
        public object NationalIdBack { get; set; }

        [JsonPropertyName("Syndicate")]
        public object SyndicatePhoto { get; set; }

        [JsonPropertyName("Medical_License_or_Clinic_License_Photo1")]
        public object MedicalLicensePhoto { get; set; }

        [JsonPropertyName("Clinic_License_Photo")]
        public object ClinicLicensePhoto { get; set; }

        [JsonPropertyName("Approvel")]
        public object Approval { get; set; }

        [JsonPropertyName("Certificate_Photo")]
        public object CertificatePhoto { get; set; }

        [JsonPropertyName("CertificateTitle")]
        public string CertificateTitle { get; set; }

        [JsonPropertyName("CertificateTitle_Arabic")]
        public string CertificateTitleArabic { get; set; }

        [JsonPropertyName("CertificateDescription")]
        public string CertificateDescription { get; set; }

        [JsonPropertyName("CertificateDescription_Arabic")]
        public string CertificateDescriptionArabic { get; set; }

        [JsonPropertyName("CertificateYear")]
        [JsonConverter(typeof(JsonStringOrNumberConverter))]
        public string CertificateYear { get; set; }
    }

    public sealed class JsonStringOrNumberConverter : JsonConverter<string>
    {
        public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();

                case JsonTokenType.Number:
                    if (reader.TryGetInt64(out var longValue))
                        return longValue.ToString(CultureInfo.InvariantCulture);

                    if (reader.TryGetDecimal(out var decimalValue))
                        return decimalValue.ToString(CultureInfo.InvariantCulture);

                    return reader.GetDouble().ToString(CultureInfo.InvariantCulture);

                case JsonTokenType.True:
                    return bool.TrueString;

                case JsonTokenType.False:
                    return bool.FalseString;

                case JsonTokenType.Null:
                    return null;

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
                return;
            }

            writer.WriteStringValue(value);
        }
    }

    public class PolyClinicDoctorCreateResultDto
    {
        public int UserId { get; set; }
        public int DoctorId { get; set; }
        public int ClinicId { get; set; }
        public string ZohoId { get; set; }
        public bool IsNew { get; set; }
        public Dictionary<string, string> SavedImages { get; set; }
    }
}
