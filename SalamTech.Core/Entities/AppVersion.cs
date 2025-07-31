using System;
using System.Collections.Generic;
using System.Text;


#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class AppVersion : EntityBase
    {
        public int ID { get; set; }
        public string AndroidVersion { get; set; }
        public string IOSVersion { get; set; }
        public bool IsMandatory { get; set; }
        
    }
}
