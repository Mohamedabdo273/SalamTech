using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class City : EntityBase
    {
        public City()
        {
            Areas = new HashSet<Area>();
            HealthEntities = new HashSet<HealthEntity>();
            MobileClinicForms = new HashSet<MobileClinicForm>();
            Patients = new HashSet<Patient>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public int CountryId { get; set; }
        public bool Inactive { get; set; }

        public virtual Country Country { get; set; }
        public virtual ICollection<Area> Areas { get; set; }
        public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        public virtual ICollection<MobileClinicForm> MobileClinicForms { get; set; }
        public virtual ICollection<Patient> Patients { get; set; }
    }
}
