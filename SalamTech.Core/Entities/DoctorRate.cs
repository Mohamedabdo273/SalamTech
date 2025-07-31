using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorRate : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public int Rate { get; set; }
        public string Comment { get; set; }
       
        public DateTime? CreatedDate { get; set; }

        public string Clinic_Comment { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
       
    }
}
