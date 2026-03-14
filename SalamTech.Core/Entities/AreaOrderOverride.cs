using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class AreaOrderOverride
    {
        public int RequestAreaId { get; set; }
        public int AreaId { get; set; }
        public int Rank { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
