using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Insurance_Companies : EntityBase
    {
        public Insurance_Companies()
        {
            Patient_Insurance = new HashSet<Patient_Insurance>();
        }

        public string ID { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }

        public virtual ICollection<Patient_Insurance> Patient_Insurance { get; set; }

    }
}
