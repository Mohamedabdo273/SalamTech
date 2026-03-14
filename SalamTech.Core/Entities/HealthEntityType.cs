using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityType : EntityBase
    {
        public HealthEntityType()
        {
            HealthEntities = new HashSet<HealthEntity>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public bool Inactive { get; set; }

        public virtual ICollection<HealthEntity> HealthEntities { get; set; }
    }
}
