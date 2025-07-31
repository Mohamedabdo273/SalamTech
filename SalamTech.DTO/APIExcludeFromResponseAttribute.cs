using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{

    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
    public class APIExcludeFromResponseAttribute : Attribute
    {
    }
}
