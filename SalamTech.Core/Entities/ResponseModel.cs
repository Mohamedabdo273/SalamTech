using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class ResponseModel : EntityBase
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("pushDate")]
        public string PushDate { get; set; }
        [JsonProperty("userID")]
        public string userID { get; set; }
    }
}
