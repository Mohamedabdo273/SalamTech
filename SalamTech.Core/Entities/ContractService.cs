using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ContractService : EntityBase
    {
        public ContractService()
        {
            ContractPackages = new HashSet<ContractPackage>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public decimal Fees { get; set; }
        public bool Inactive { get; set; }

        public virtual ICollection<ContractPackage> ContractPackages { get; set; }
    }
}
