using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    /// <summary>إذن استلام — goods received against a purchase order (full or partial); adds stock and generates the supplier invoice.</summary>
    public partial class GoodsReceipt : EntityBase
    {
        public GoodsReceipt()
        {
            GoodsReceiptItems = new HashSet<GoodsReceiptItem>();
        }

        public int Id { get; set; }
        public int PurchaseOrderId { get; set; }
        public int HealthEntityId { get; set; }
        public DateTime ReceiptDate { get; set; }
        /// <summary>رقم إذن التسليم / فاتورة المورد المرفقة بالبضاعة.</summary>
        public string SupplierDeliveryNumber { get; set; }
        public int? ReceivedByUserId { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
        public virtual User ReceivedByUser { get; set; }
        public virtual ICollection<GoodsReceiptItem> GoodsReceiptItems { get; set; }
    }
}
