using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class DoctorResponses : EntityBase
    {
        public int Id { get; set; }
        public int PatientSymptomId { get; set; }
        public int DoctorId { get; set; }
        public string ResponseText { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsNotified { get; set; }
        //public virtual PatientSymptoms PatientSymptoms { get; set; }

    }
}
