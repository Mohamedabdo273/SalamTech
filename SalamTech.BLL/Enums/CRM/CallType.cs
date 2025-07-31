using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SalamTech.BLL.Enums
{
    public enum CallType
    {
        [Description("In Bound")]
        InBound = 1,

        [Description("Out Bound")]
        OutBound = 2,
    }
}
