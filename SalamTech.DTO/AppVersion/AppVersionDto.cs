using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.AppVersion
{
    public class GetAppVersion
    {
        public int ID { get; set; }
        public string AndroidVersion { get; set; }
        public string IOSVersion { get; set; }
        public bool IsMandatory { get; set; }
    }
}
