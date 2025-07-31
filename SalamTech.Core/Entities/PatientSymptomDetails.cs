using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class PatientSymptomDetails : EntityBase
    {
        public int Id { get; set; }
        public int PatientSymptomsId { get; set; }
        public int SymptomId { get; set; }

        public virtual PatientSymptoms PatientSymptoms { get; set; }
        public virtual Symptoms Symptoms { get; set; }
    }
}
