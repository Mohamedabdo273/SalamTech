using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum PurchaseOrderStatus
    {
        [Description("Pending")]
        Pending = 1,

        [Description("Received")]
        Received = 2,

        [Description("Cancelled")]
        Cancelled = 3,

        /// <summary>Some lines were received on a goods receipt, the rest is still due.</summary>
        [Description("PartiallyReceived")]
        PartiallyReceived = 4
    }
}
