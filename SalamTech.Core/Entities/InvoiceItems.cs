using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class InvoiceItems : EntityBase
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; } // Foreign key to Invoice
        public DateTime Date { get; set; }
        public string Service { get; set; }
        public decimal ServiceFee { get; set; }
        public decimal Paid { get; set; }

        public virtual Invoice Invoice { get; set; }


    }
}