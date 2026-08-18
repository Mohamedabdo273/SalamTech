using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityDoctor : EntityBase
    {
        public HealthEntityDoctor()
        {
            DoctorWorkingDays = new HashSet<DoctorWorkingDay>();
        }

        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int DoctorId { get; set; }
        public bool Inactive { get; set; }
        public int? DepartmentId { get; set; }
        public int? StatusId { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual Status Status { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
        public virtual HospitalDepartment Department { get; set; }
        public virtual ICollection<DoctorWorkingDay> DoctorWorkingDays { get; set; }
    }
}
