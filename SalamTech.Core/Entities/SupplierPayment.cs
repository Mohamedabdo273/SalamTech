using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class SupplierPayment : EntityBase
    {
        public int Id { get; set; }
        public int SupplierInvoiceId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        /// <summary>BankTransfer, Cash or Cheque.</summary>
        public string PaymentMethod { get; set; }
        /// <summary>Receipt or transfer reference.</summary>
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
        public int? CreatedByUserId { get; set; }

        public virtual SupplierInvoice SupplierInvoice { get; set; }
    }
}
