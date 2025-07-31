using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorSubSpecialist : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int SubSpecialistId { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Specialist SubSpecialist { get; set; }
    }
}
