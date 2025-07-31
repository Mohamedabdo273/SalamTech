using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientWallet : EntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public decimal Balance { get; set; }
    }
}
