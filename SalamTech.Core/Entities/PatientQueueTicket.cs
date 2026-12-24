using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientQueueTicket : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int? HospitalDepartmentId { get; set; }
        public int? HealthEntityDoctorId { get; set; }
        public int PatientId { get; set; }
        public int? PatientAppointmentId { get; set; }
        public DateTime QueueDate { get; set; }
        public DateTime SlotTime { get; set; }
        public decimal QueuePosition { get; set; }
        public int Status { get; set; }
        public bool IsWalkIn { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? ServiceStartTime { get; set; }
        public DateTime? ServiceEndTime { get; set; }
        public string CancelReason { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual HospitalDepartment HospitalDepartment { get; set; }
        public virtual HealthEntityDoctor HealthEntityDoctor { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual PatientAppointment PatientAppointment { get; set; }
    }
}
