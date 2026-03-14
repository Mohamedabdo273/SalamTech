using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Country : EntityBase
    {
        public Country()
        {
            Cities = new HashSet<City>();
            Doctors = new HashSet<Doctor>();
            HealthEntities = new HashSet<HealthEntity>();
            PatientCountries = new HashSet<Patient>();
            PatientNationalities = new HashSet<Patient>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public bool Inactive { get; set; }
        public bool Isdefault { get; set; }


        public virtual ICollection<City> Cities { get; set; }
        public virtual ICollection<Doctor> Doctors { get; set; }
        public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        public virtual ICollection<Patient> PatientCountries { get; set; }
        public virtual ICollection<Patient> PatientNationalities { get; set; }
    }
}
