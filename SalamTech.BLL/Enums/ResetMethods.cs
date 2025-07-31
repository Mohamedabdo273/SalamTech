using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SalamTech.BLL.Enums
{
    /// <summary>   Values that represent Status. </summary>
    public enum ResetMethods
    {
    /// <summary>   An enum constant representing the Approve option. </summary>
    [Description("EMail")]
        EMail = 1,

    /// <summary>   An enum constant representing the Reject option. </summary>
    [Description("Phone")]
        Phone = 2,
        /// <summary>   An enum constant representing the Inactive option. </summary>
      
    }
}
