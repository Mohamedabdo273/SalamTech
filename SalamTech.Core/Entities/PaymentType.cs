using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PaymentType : EntityBase
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public bool Inactive { get; set; }
    }
}
