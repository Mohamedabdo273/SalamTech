using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class StockBalance : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int InventoryItemId { get; set; }
        public decimal Quantity { get; set; }
        public DateTime LastUpdated { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
    }
}
