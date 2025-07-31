using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityServiceDayTime : EntityBase
    {
        public HealthEntityServiceDayTime()
        {
            PatientAppointments = new HashSet<PatientAppointment>();
        }

        public int Id { get; set; }
        public int HealthEntityServiceDayId { get; set; }
        public TimeSpan TimeFrom { get; set; }
        public TimeSpan TimeTo { get; set; }
        public decimal Fees { get; set; }
        public decimal DurationMedicalExamination { get; set; }
        public bool Inactive { get; set; }

        public virtual HealthEntityServiceDay HealthEntityServiceDay { get; set; }
        public virtual ICollection<PatientAppointment> PatientAppointments { get; set; }
    }
}
