using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ExpenseTransaction : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
        /// <summary>رقم الإيصال / إذن صرف النقدية.</summary>
        public string ReceiptNumber { get; set; }
        /// <summary>SupplierPaymentMethod name: BankTransfer, Cash, Cheque.</summary>
        public string PaymentMethod { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual User CreatedByUser { get; set; }
    }
}
