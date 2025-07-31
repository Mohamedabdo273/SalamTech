using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class AppointmentDetails : EntityBase
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int ServiceId { get; set; }
        public decimal ServiceCost { get; set; }

        // Navigation properties
        public virtual Appointments Appointment { get; set; }
        public virtual Services_Tests Service { get; set; }
    }
}
