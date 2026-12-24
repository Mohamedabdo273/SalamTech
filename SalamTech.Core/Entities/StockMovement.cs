using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class StockMovement : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int InventoryItemId { get; set; }
        public int MovementType { get; set; }
        public decimal Quantity { get; set; }
        public string ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public DateTime MovementDate { get; set; }
        public string Notes { get; set; }
        public int? PatientId { get; set; }
        /// <summary>Free-text name for walk-in patients without an account.</summary>
        public string PatientName { get; set; }
        public string PrescriptionNumber { get; set; }
        /// <summary>For manual adjustments: 1 periodic count, 2 damaged, 3 expired, 4 entry correction.</summary>
        public int? AdjustmentReason { get; set; }
        public int? CreatedByUserId { get; set; }
        /// <summary>Set for stock received on a goods receipt (إذن استلام).</summary>
        public int? GoodsReceiptId { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual GoodsReceipt GoodsReceipt { get; set; }
    }
}
