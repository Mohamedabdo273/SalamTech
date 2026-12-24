using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class SupplierInvoice : EntityBase
    {
        public SupplierInvoice()
        {
            SupplierPayments = new HashSet<SupplierPayment>();
        }

        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int Status { get; set; }
        public DateTime CreatedDate { get; set; }
        /// <summary>The goods receipt (إذن استلام) the invoice was generated from.</summary>
        public int? GoodsReceiptId { get; set; }

        public virtual Supplier Supplier { get; set; }
        public virtual PurchaseOrder PurchaseOrder { get; set; }
        public virtual GoodsReceipt GoodsReceipt { get; set; }
        public virtual ICollection<SupplierPayment> SupplierPayments { get; set; }
    }
}
