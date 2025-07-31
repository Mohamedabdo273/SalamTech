using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class SalamtakGate : EntityBase
    {

        public int id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string ImageURL { get; set; }

    }
}
