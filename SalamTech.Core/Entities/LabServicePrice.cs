using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class LabServicePrice : EntityBase
    {
        public int Id { get; set; }
        public int LabId { get; set; }
        public int ServiceId { get; set; }
        public decimal ServicePrice { get; set; }

        // علاقات
        public virtual Labs Lab { get; set; }
         public virtual Services_Tests Service { get; set; }
    }
}
