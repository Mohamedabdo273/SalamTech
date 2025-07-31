using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    
        public class FcmNotificationSetting
        {
            public string SenderId { get; set; }
            public string ServerKey { get; set; }
        }
    public class Fawry_SettingD
    {
        public string URL { get; set; }
        public string merchantCode { get; set; }
        public string merchantSecretCode { get; set; }
    }
    public class Fawry_SettingP
    {
        public string URL { get; set; }
        public string merchantCode { get; set; }
        public string merchantSecretCode { get; set; }
    }
    public class Agoura_Setting
    {
        public string RailWayURL { get; set; }
        public string AppID { get; set; }
    }
}
