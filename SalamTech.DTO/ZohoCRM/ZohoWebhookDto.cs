using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{

   public class ZohoWebhookDto
    {
  
        [JsonPropertyName("mobile")]
        public string Mobile { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }

        [JsonPropertyName("email")]
        public string Email { get; set; }
        
        [JsonPropertyName("module")]
        public string Module { get; set; }
        
        [JsonPropertyName("action")]
        public string Action { get; set; }
        
        [JsonPropertyName("event_type")]
        public string EventType { get; set; }

        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("zoho_id")]
        public string ZohoId { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }
    }
}
