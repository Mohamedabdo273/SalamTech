using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PurchaseOrder : EntityBase
    {
        public PurchaseOrder()
        {
            PurchaseOrderItems = new HashSet<PurchaseOrderItem>();
        }

        public int Id { get; set; }
        public int SupplierId { get; set; }
        public int HealthEntityId { get; set; }
        public DateTime OrderDate { get; set; }
        public int Status { get; set; }
        public int? CreatedByUserId { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        /// <summary>The purchase request (طلب الشراء) this order fulfils, when created from one.</summary>
        public int? PurchaseRequestId { get; set; }
        /// <summary>The accepted supplier quotation (عرض السعر) the order was created from.</summary>
        public int? SupplierQuotationId { get; set; }

        public virtual Supplier Supplier { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; }
    }
}
