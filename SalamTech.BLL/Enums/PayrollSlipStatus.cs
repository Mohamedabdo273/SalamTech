using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum PayrollSlipStatus
    {
        [Description("Draft")]
        Draft = 1,

        [Description("Paid")]
        Paid = 2
    }
}
