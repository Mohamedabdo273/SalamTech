using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Status : EntityBase
    {
        public Status()
        {
            
            Doctors = new HashSet<Doctor>();
            
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }

        
        public virtual ICollection<Doctor> Doctors { get; set; }
        //public virtual ICollection<PatientFavoirtDoctor> PatientFavoirtDoctors { get; set; }
    }
}
