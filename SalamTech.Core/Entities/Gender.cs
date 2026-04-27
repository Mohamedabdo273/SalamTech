using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Gender : EntityBase
    {
        public Gender()
        {
            Doctors = new HashSet<Doctor>();
            MobileClinicForms = new HashSet<MobileClinicForm>();
            Patients = new HashSet<Patient>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual ICollection<MobileClinicForm> MobileClinicForms { get; set; }
        public virtual ICollection<Patient> Patients { get; set; }
    }
}
