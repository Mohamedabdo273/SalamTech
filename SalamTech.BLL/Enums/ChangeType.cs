using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
namespace SalamTech.BLL.Enums
{
    public enum ChangeType
    {

        [Description("Insert")]
        Insert = 1,

        [Description("Update")]
        Update = 2,

        [Description("Delete")]
        Delete = 3,

    }
}
