using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityServiceDay : EntityBase
    {
        public HealthEntityServiceDay()
        {
            HealthEntityServiceDayTimes = new HashSet<HealthEntityServiceDayTime>();
        }

        public int Id { get; set; }
        public int HealthEntityServiceId { get; set; }
        public int DayId { get; set; }
        public bool Inactive { get; set; }

        public virtual Day Day { get; set; }
        public virtual HealthEntityService HealthEntityService { get; set; }
        public virtual ICollection<HealthEntityServiceDayTime> HealthEntityServiceDayTimes { get; set; }
    }
}
