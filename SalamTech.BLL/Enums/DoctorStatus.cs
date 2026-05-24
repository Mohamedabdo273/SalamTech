using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace SalamTech.BLL.Enums
{
    /// <summary>   Values that represent Status. </summary>
    public enum DoctorStatus
    {
    /// <summary>   An enum constant representing the Approved option. </summary>
    [Description("Approved/الموافقة")]
        Approve = 1,

    /// <summary>   An enum constant representing the Rejected option. </summary>
    [Description("Rejected/مرفوض")]
        Reject = 2,
        /// <summary>   An enum constant representing the In Active option. </summary>
        [Description("In Active/غير مفعل")]
        Inactive = 3,
        /// <summary>   An enum constant representing the In Review option. </summary>
        [Description("In Review/في المراجعة")]
        InReview = 4
    }
}
