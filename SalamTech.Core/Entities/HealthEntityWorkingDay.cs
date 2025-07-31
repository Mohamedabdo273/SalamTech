using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityWorkingDay : EntityBase
    {
        public HealthEntityWorkingDay()
        {
            HealthEntityWorkingDayTimes = new HashSet<HealthEntityWorkingDayTime>();
        }

        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int DayId { get; set; }
        public bool Inactive { get; set; }

        public virtual Day Day { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
        public virtual ICollection<HealthEntityWorkingDayTime> HealthEntityWorkingDayTimes { get; set; }
    }
}
