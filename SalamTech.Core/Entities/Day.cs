using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Day : EntityBase
    {
        public Day()
        {
            DoctorWorkingDays = new HashSet<DoctorWorkingDay>();
            HealthEntityServiceDays = new HashSet<HealthEntityServiceDay>();
            HealthEntityWorkingDays = new HashSet<HealthEntityWorkingDay>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }

        public virtual ICollection<DoctorWorkingDay> DoctorWorkingDays { get; set; }
        public virtual ICollection<HealthEntityServiceDay> HealthEntityServiceDays { get; set; }
        public virtual ICollection<HealthEntityWorkingDay> HealthEntityWorkingDays { get; set; }
    }
}
