using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SalamTech.BLL.Enums
{
    /// <summary>   Values that represent Status. </summary>
    public enum DoctorStatus
{
    /// <summary>   An enum constant representing the Approve option. </summary>
    [Description("Approve")]
        Approve = 1,

    /// <summary>   An enum constant representing the Reject option. </summary>
    [Description("Reject")]
        Reject = 2,
        /// <summary>   An enum constant representing the Inactive option. </summary>
        [Description("Inactive")]
        Inactive = 3,
        /// <summary>   An enum constant representing the In review option. </summary>
        [Description("In review")]
        InReview = 4
    }
}
