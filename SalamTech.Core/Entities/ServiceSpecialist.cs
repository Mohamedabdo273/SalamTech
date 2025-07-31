using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ServiceSpecialist : EntityBase
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public int SpecialistId { get; set; }
      
        public virtual Service Service { get; set; }
        public virtual Specialist Specialist { get; set; }
    }
}
