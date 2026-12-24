using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    /// <summary>عرض سعر — a supplier's prices for a purchase request (RFQ). Accepting one creates the purchase order.</summary>
    public partial class SupplierQuotation : EntityBase
    {
        public SupplierQuotation()
        {
            SupplierQuotationItems = new HashSet<SupplierQuotationItem>();
        }

        public int Id { get; set; }
        public int PurchaseRequestId { get; set; }
        public int SupplierId { get; set; }
        public DateTime QuotationDate { get; set; }
        public DateTime? ValidUntil { get; set; }
        /// <summary>The supplier's own quotation number.</summary>
        public string SupplierReference { get; set; }
        public int? DeliveryDays { get; set; }
        public int Status { get; set; }
        public string Notes { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual PurchaseRequest PurchaseRequest { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual ICollection<SupplierQuotationItem> SupplierQuotationItems { get; set; }
    }
}
