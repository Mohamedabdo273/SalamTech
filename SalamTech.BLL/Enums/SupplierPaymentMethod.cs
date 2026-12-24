using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum SupplierPaymentMethod
    {
        [Description("BankTransfer")]
        BankTransfer = 1,

        [Description("Cash")]
        Cash = 2,

        [Description("Cheque")]
        Cheque = 3
    }
}
