using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Contract : EntityBase
    {
        public int Id { get; set; }
        public int ContractPackageId { get; set; }
        public int DoctorId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool Inactive { get; set; }
        public int CreatedBy { get; set; }

        public virtual ContractPackage ContractPackage { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
