using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientFavoirtDoctor : EntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
       
        public bool IsFavoirt { get; set; }
        

        public virtual Doctor Doctor { get; set; }
        public virtual Patient Patient { get; set; }
        
    }
}
