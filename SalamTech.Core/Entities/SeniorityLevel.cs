using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class SeniorityLevel : EntityBase
    {
        public SeniorityLevel()
        {
            Doctors = new HashSet<Doctor>();
            MobileClinicForms = new HashSet<MobileClinicForm>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public bool Inactive { get; set; }
        public int? SeniorityOrder { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual ICollection<MobileClinicForm> MobileClinicForms { get; set; }
    }
}
