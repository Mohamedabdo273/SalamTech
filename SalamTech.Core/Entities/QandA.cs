using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class QandA : EntityBase
    {
        public int id { get; set; }
        public int SpecialistID { get; set; }
       
        public int PatientID { get; set; }
        public string Question { get; set; }
        public string PrevSurgery { get; set; }
        public string Chronic_disease { get; set; }
        
        public bool? IsForMe { get; set; }
        public int GenderID { get; set; }
        public int Age { get; set; }

        public DateTime? QDate { get; set; }

        public bool? IsActive { get; set; }
        public bool? IsNoShow { get; set; } = false;
        public virtual Patient Patient { get; set; }
        public virtual Specialist Specialist { get; set; }
    }
}
