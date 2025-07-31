using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityWorkingDayTime : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityWorkingDayId { get; set; }
        public TimeSpan TimeFrom { get; set; }
        public TimeSpan TimeTo { get; set; }
        public bool Inactive { get; set; }

        public virtual HealthEntityWorkingDay HealthEntityWorkingDay { get; set; }
    }
}
