using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class SupplierQuotationItem : EntityBase
    {
        public int Id { get; set; }
        public int SupplierQuotationId { get; set; }
        public int InventoryItemId { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public virtual SupplierQuotation SupplierQuotation { get; set; }
        public virtual InventoryItem InventoryItem { get; set; }
    }
}
