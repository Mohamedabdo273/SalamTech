using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HospitalDepartment : EntityBase
    {
        public HospitalDepartment()
        {
            HealthEntityDoctors = new HashSet<HealthEntityDoctor>();
        }

        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int? SpecialistId { get; set; }
        public string NameAr { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public bool IsActive { get; set; } = true;
        public int? StatusId { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual Specialist Specialist { get; set; }
        public virtual Status Status { get; set; }
        public virtual ICollection<HealthEntityDoctor> HealthEntityDoctors { get; set; }
    }
}
