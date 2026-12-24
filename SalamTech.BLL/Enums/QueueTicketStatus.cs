using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum QueueTicketStatus
    {
        [Description("Waiting")]
        Waiting = 1,

        [Description("Completed")]
        Completed = 2,

        [Description("Cancelled")]
        Cancelled = 3
    }
}
