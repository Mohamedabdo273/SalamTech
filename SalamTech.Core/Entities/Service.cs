using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Service : EntityBase
    {
        public Service()
        {
            HealthEntityServices = new HashSet<HealthEntityService>();
            InverseParent = new HashSet<Service>();
            ServiceSpecialists = new HashSet<ServiceSpecialist>();
        }

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public int? ParentId { get; set; }

        public virtual Service Parent { get; set; }
        public virtual ICollection<HealthEntityService> HealthEntityServices { get; set; }
        public virtual ICollection<Service> InverseParent { get; set; }
        public virtual ICollection<ServiceSpecialist> ServiceSpecialists { get; set; }
    }
}
