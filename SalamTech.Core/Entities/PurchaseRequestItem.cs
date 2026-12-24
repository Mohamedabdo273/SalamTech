using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PurchaseRequestItem : EntityBase
    {
        public int Id { get; set; }
        public int PurchaseRequestId { get; set; }
        public int InventoryItemId { get; set; }
        public decimal Quantity { get; set; }
        public string Notes { get; set; }

        public virtual PurchaseRequest PurchaseRequest { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
    }
}
