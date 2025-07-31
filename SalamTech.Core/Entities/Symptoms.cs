using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Symptoms : EntityBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public int SpecialityId { get; set; }

        public virtual ICollection<PatientSymptomDetails> PatientSymptomDetails { get; set; }
    }
}

