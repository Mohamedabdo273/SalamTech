using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class HomeService :EntityBase
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public bool Inactive { get; set; }
        public int? SpecialityId { get; set; }

    }
}
