using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SalamTech.BLL.Enums
{
    public enum CallStatus
    {
        [Description("Call Reached")]
        Call_Reached = 1,

        [Description("Call Dropped")]
        Call_Dropped = 2,

        [Description("No Answer")]
        No_Answer = 3,

        [Description("Busy")]
        Busy = 4,

        [Description("Swiched Off")]
        Swiched_Off = 5,

        [Description("Wrong Number")]
        Wrong_Number = 6,

        [Description("Follow Up")]
        Follow_Up = 7,
    }
}
