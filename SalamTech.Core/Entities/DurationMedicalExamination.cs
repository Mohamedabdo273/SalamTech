using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DurationMedicalExamination : EntityBase
    {
        public DurationMedicalExamination()
        {
            DoctorWorkingDayTimes = new HashSet<DoctorWorkingDayTime>();
        }

        public int Id { get; set; }
        public int Duration { get; set; }

        public virtual ICollection<DoctorWorkingDayTime> DoctorWorkingDayTimes { get; set; }
    }
}
