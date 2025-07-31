using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class PatientSymptoms : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public int AppointmentId { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }

        public virtual ICollection<PatientSymptomDetails> PatientSymptomDetails { get; set; }
    }
}
