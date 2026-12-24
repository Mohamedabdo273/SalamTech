using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum SupplierInvoiceStatus
    {
        [Description("Unpaid")]
        Unpaid = 1,

        [Description("PartiallyPaid")]
        PartiallyPaid = 2,

        [Description("Paid")]
        Paid = 3
    }
}
