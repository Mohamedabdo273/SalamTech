using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class GoodsReceiptItem : EntityBase
    {
        public int Id { get; set; }
        public int GoodsReceiptId { get; set; }
        public int PurchaseOrderItemId { get; set; }
        public int InventoryItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public virtual GoodsReceipt GoodsReceipt { get; set; }
        public virtual PurchaseOrderItem PurchaseOrderItem { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
    }
}
