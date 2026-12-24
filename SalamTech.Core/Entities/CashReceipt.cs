using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    /// <summary>إذن استلام نقدية (سند قبض) — money received by the clinic outside appointment fees.</summary>
    public partial class CashReceipt : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        /// <summary>Manual voucher number; when empty the API shows the generated "CR-yyyy-0001".</summary>
        public string ReceiptNumber { get; set; }
        public DateTime ReceiptDate { get; set; }
        /// <summary>البند.</summary>
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public string ReceivedFrom { get; set; }
        /// <summary>SupplierPaymentMethod name: BankTransfer, Cash, Cheque.</summary>
        public string PaymentMethod { get; set; }
        public string Description { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual User CreatedByUser { get; set; }
    }
}
