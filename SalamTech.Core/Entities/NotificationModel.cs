using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    
        public class NotificationModel
        {
            [JsonProperty("deviceId")]
            public string DeviceId { get; set; }
          
            [JsonProperty("title")]
            public string Title { get; set; }
            [JsonProperty("body")]
            public string Body { get; set; }
        [JsonProperty("agouratoken")]
        public string agouratoken { get; set; }
        [JsonProperty("channelName")]
        public string channelName { get; set; }
        [JsonProperty("ServiceType")]
        public string ServiceType { get; set; }
        [JsonProperty("DoctorName")]
        public string DoctorName { get; set; }
        [JsonProperty("DoctorImage")]
        public string DoctorImage { get; set; }
        [JsonProperty("PatientID")]
        public string PatientID { get; set; }
        [JsonProperty("ThreadID")]
        public string ThreadID { get; set; }
        public int UserID { get; set; }


    }

    public class GoogleNotification
        {
            public class DataPayload
            {
                [JsonProperty("title")]
                public string Title { get; set; }
                [JsonProperty("body")]
                public string Body { get; set; }
            }
            [JsonProperty("priority")]
            public string Priority { get; set; } = "high";
            [JsonProperty("data")]
            public DataPayload Data { get; set; }
            [JsonProperty("notification")]
            public DataPayload Notification { get; set; }
        }
    
}
