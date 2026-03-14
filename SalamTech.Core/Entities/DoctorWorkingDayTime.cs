using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorWorkingDayTime : EntityBase
    {
        public DoctorWorkingDayTime()
        {
            PatientAppointments = new HashSet<PatientAppointment>();
        }

        public int Id { get; set; }
        public int DoctorWorkingDayId { get; set; }
        public TimeSpan TimeFrom { get; set; }
        public TimeSpan TimeTo { get; set; }
        public decimal Fees { get; set; }
        public decimal? FollowUp_Fees { get; set; }
        public int? DurationMedicalExaminationId { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public bool Inactive { get; set; }
        public string ZohoScheduleId { get; set; }
        public string Code { get; set; }

        public virtual DoctorWorkingDay DoctorWorkingDay { get; set; }
        public virtual DurationMedicalExamination DurationMedicalExamination { get; set; }
        public virtual ICollection<PatientAppointment> PatientAppointments { get; set; }
    }
}
