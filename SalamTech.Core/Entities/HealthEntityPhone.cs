using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityPhone : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public string? Phone { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
    }
}
