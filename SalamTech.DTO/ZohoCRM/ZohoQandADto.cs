using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoQandAPushDto
    {
        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("QandA_ID")]
        public int QandAId { get; set; }

        [JsonPropertyName("Question")]
        public string Question { get; set; }

        [JsonPropertyName("Patient_Name")]
        public string PatientName { get; set; }

        [JsonPropertyName("Specialist_Name")]
        public string SpecialistName { get; set; }

        [JsonPropertyName("Prev_Surgery")]
        public string PrevSurgery { get; set; }

        [JsonPropertyName("Chronic_Disease")]
        public string ChronicDisease { get; set; }

        [JsonPropertyName("Is_For_Me")]
        public bool IsForMe { get; set; }

        [JsonPropertyName("Gender")]
        public string Gender { get; set; }

        [JsonPropertyName("Age")]
        public int Age { get; set; }

        [JsonPropertyName("Question_Date")]
        public string QuestionDate { get; set; }

        [JsonPropertyName("Has_Doctor_Response")]
        public bool HasDoctorResponse { get; set; }

        [JsonPropertyName("Doctor_Answer")]
        public string DoctorAnswer { get; set; }
    }

    public class ZohoQandAPushResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
