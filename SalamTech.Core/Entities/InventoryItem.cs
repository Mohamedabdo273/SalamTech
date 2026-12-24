using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class InventoryItem : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Sku { get; set; }
        /// <summary>1 Medicines, 2 Medical supplies, 3 Devices & equipment, 4 Lab & tests.</summary>
        public int Category { get; set; }
        public string Unit { get; set; }
        public string UnitAr { get; set; }
        public int? MinimumThreshold { get; set; }
        public decimal? PurchasePrice { get; set; }
        /// <summary>حد الشراء — reorder point; at or below it the item should be re-ordered (above the critical MinimumThreshold).</summary>
        public int? ReorderLevel { get; set; }
        /// <summary>Suggested quantity for a purchase request when the item reaches the reorder level.</summary>
        public decimal? ReorderQuantity { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }

        public virtual Doctor Doctor { get; set; }
    }
}
