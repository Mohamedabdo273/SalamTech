using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace SalamTech.BLL.Enums
{
    public enum PaymentMethod
    {

        [Description("Cash")]
        Cash = 1,

        [Description("Wallet")]
        Wallet = 2,

        [Description("Fawry")]
        Fawry = 3,

    }
}
