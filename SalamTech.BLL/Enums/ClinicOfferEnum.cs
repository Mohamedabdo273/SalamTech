using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;


namespace SalamTech.BLL.Enums
{
    public enum ClinicOfferEnum
    {
        /// <summary>   An enum constant representing the Approve option. </summary>
        [Description("Approve")]
        Approve = 1,

        /// <summary>   An enum constant representing the Reject option. </summary>
        [Description("Comment")]
        Comment = 2,
        /// <summary>   An enum constant representing the In review option. </summary>
        [Description("In review")]
        InReview = 3
    }
}
 
