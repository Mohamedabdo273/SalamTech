using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum StockAdjustmentReason
    {
        [Description("PeriodicCount")]
        PeriodicCount = 1,

        [Description("Damaged")]
        Damaged = 2,

        [Description("Expired")]
        Expired = 3,

        [Description("EntryCorrection")]
        EntryCorrection = 4
    }
}
