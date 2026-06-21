using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoChangeLogPushDto
    {
        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Doctor")]
        public object Doctor { get; set; }

        [JsonPropertyName("Change_Date")]
        public string ChangeDate { get; set; }

        [JsonPropertyName("Change_Type")]
        public string ChangeType { get; set; }

        [JsonPropertyName("Entity_Type")]
        public string EntityType { get; set; }

        [JsonPropertyName("Change_Status")]
        public string ChangeStatus { get; set; }

        [JsonPropertyName("Is_Critical")]
        public bool IsCritical { get; set; }

        [JsonPropertyName("Is_Seen")]
        public bool IsSeen { get; set; }

        [JsonPropertyName("Change_Log_ID")]
        public int ChangeLogId { get; set; }

        [JsonPropertyName("Changes_Summary")]
        public string ChangesSummary { get; set; }

        [JsonPropertyName("Change_Details")]
        public List<ZohoChangeDetailRowDto> ChangeDetails { get; set; }
    }

    public class ZohoChangeDetailRowDto
    {
        [JsonPropertyName("Field_Name")]
        public string FieldName { get; set; }

        [JsonPropertyName("Old_Value")]
        public string OldValue { get; set; }

        [JsonPropertyName("New_Value")]
        public string NewValue { get; set; }

        [JsonPropertyName("Action")]
        public string Action { get; set; }
    }

    public class UpdateChangeLogActionsDto
    {
        [JsonPropertyName("Change_Log_ID")]
        public int ChangeLogId { get; set; }

        [JsonPropertyName("Change_Details")]
        public List<UpdateChangeDetailActionDto> ChangeDetails { get; set; } = new List<UpdateChangeDetailActionDto>();
    }

    public class UpdateChangeDetailActionDto
    {
        [JsonPropertyName("Field_Name")]
        public string FieldName { get; set; }

        [JsonPropertyName("Action")]
        public string Action { get; set; }
    }

    public class UpdateChangeLogActionsResultDto
    {
        public int Updated { get; set; }
        public int NotFound { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class ZohoChangeLogPushResultDto
    {
        public int Total { get; set; }
        public int Pushed { get; set; }
        public int Skipped { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
