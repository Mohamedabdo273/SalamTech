using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ContractPackage : EntityBase
    {
        public ContractPackage()
        {
            Contracts = new HashSet<Contract>();
        }

        public int Id { get; set; }
        public int ContractServiceId { get; set; }
        public int ContractDurationId { get; set; }
        public decimal Fees { get; set; }
        public bool Inactive { get; set; }

        public virtual ContractDurationType ContractDuration { get; set; }
        public virtual ContractService ContractService { get; set; }
        public virtual ICollection<Contract> Contracts { get; set; }
    }
}
