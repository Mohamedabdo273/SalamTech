using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Appointments : EntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int LabAvailabilityId { get; set; }
        public int BranchId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int Status { get; set; }
        public bool IsCancel { get; set; }
        public bool IsComplete { get; set; }
        public bool IsNoshow { get; set; }
        public DateTime? ChangeStatusDate { get; set; }
        // Navigation properties
        public virtual LabAvailability LabAvailability { get; set; }
        public virtual LabBranches Branch { get; set; }
        public virtual ICollection<AppointmentDetails> AppointmentDetails { get; set; }
    }
}
