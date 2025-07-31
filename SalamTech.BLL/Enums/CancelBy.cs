using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace SalamTech.BLL.Enums
{
    public enum CancelBy
    {

        [Description("Doctor")]
        Doctor = 2,

        [Description("Patient")]
        Patient = 3,

        [Description("CS")]
        CS = 4,


    }
}