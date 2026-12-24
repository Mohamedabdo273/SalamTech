using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum StockMovementType
    {
        [Description("In")]
        In = 1,

        [Description("Out")]
        Out = 2,

        [Description("Adjustment")]
        Adjustment = 3
    }
}
