using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityService : EntityBase
    {
        public HealthEntityService()
        {
            HealthEntityServiceDays = new HashSet<HealthEntityServiceDay>();
        }

        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int ClinicServiceId { get; set; }
        public decimal? Fees { get; set; }

        public virtual Service ClinicService { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
        public virtual ICollection<HealthEntityServiceDay> HealthEntityServiceDays { get; set; }
    }
}
