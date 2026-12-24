using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    /// <summary>طلب شراء — a clinic asks for items; once approved it is sent to suppliers as an RFQ.</summary>
    public partial class PurchaseRequest : EntityBase
    {
        public PurchaseRequest()
        {
            PurchaseRequestItems = new HashSet<PurchaseRequestItem>();
            SupplierQuotations = new HashSet<SupplierQuotation>();
        }

        public int Id { get; set; }
        /// <summary>The requesting clinic (العيادة الطالبة).</summary>
        public int HealthEntityId { get; set; }
        public DateTime RequestDate { get; set; }
        /// <summary>When the clinic needs the items.</summary>
        public DateTime? RequiredDate { get; set; }
        public int Status { get; set; }
        public int? RequestedByUserId { get; set; }
        public int? ReviewedByUserId { get; set; }
        public DateTime? ReviewedDate { get; set; }
        public string ReviewNote { get; set; }
        /// <summary>Last date suppliers can send a quotation for the RFQ.</summary>
        public DateTime? QuotationDueDate { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual User RequestedByUser { get; set; }
        public virtual User ReviewedByUser { get; set; }
        public virtual ICollection<PurchaseRequestItem> PurchaseRequestItems { get; set; }
        public virtual ICollection<SupplierQuotation> SupplierQuotations { get; set; }
    }
}
