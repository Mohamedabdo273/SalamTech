using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class features :EntityBase
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }

    }
}
