using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class BloodType : EntityBase
    {
        public BloodType()
        {
            PatientMedicalInfos = new HashSet<PatientMedicalInfo>();
        }

        public int Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<PatientMedicalInfo> PatientMedicalInfos { get; set; }
    }
}
