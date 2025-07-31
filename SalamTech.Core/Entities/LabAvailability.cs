using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class LabAvailability : EntityBase
    {
        public int Id { get; set; }
        public int LabId { get; set; }
        public int DayId { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public virtual Labs Lab { get; set; }
        public virtual Day Day { get; set; }
    }
}
