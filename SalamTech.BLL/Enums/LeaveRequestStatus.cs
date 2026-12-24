using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum LeaveRequestStatus
    {
        [Description("Pending")]
        Pending = 1,

        [Description("Approved")]
        Approved = 2,

        [Description("Rejected")]
        Rejected = 3
    }
}
