using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PurchaseOrderItem : EntityBase
    {
        public int Id { get; set; }
        public int PurchaseOrderId { get; set; }
        public int InventoryItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        /// <summary>Sum of the quantities received on goods receipts (إذن استلام) so far.</summary>
        public decimal ReceivedQuantity { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
    }
}
