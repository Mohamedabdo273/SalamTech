using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Specialist : EntityBase
    {
        public Specialist()
        {
            DoctorSubSpecialists = new HashSet<DoctorSubSpecialist>();
            Doctors = new HashSet<Doctor>();
            InverseParent = new HashSet<Specialist>();
            MobileClinicFormSpecialities = new HashSet<MobileClinicForm>();
            MobileClinicFormSubSpecialities = new HashSet<MobileClinicForm>();
            ServiceSpecialists = new HashSet<ServiceSpecialist>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public int? ParentId { get; set; }
        public string? Image { get; set; }
        public bool Inactive { get; set; }
        public bool? ShowToPatient { get; set; }
        public virtual Specialist Parent { get; set; }
        public virtual ICollection<DoctorSubSpecialist> DoctorSubSpecialists { get; set; }
        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual ICollection<Specialist> InverseParent { get; set; }
        public virtual ICollection<MobileClinicForm> MobileClinicFormSpecialities { get; set; }
        public virtual ICollection<MobileClinicForm> MobileClinicFormSubSpecialities { get; set; }
        public virtual ICollection<ServiceSpecialist> ServiceSpecialists { get; set; }
    }
}
