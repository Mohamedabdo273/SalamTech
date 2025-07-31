using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Ads:EntityBase
    {
        public Ads()
        {
            Ad_Images = new HashSet<Ad_Images>();
            Ad_Periods = new HashSet<Ad_Periods>();
             
        }
        public int Id { get; set; }
        public string CompName { get; set; }
        public string VideoLink { get; set; }
        public bool IsVideo { get; set; }
        public bool Deleted { get; set; }
        public bool IsDoctor { get; set; }
        public int PageID { get; set; }
        public int? CategoryID { get; set; }
        public bool? IsDefault { get; set; }
        public int? AdOrder { get; set; }
        public string Discription { get; set; }
        public string URL { get; set; }
        public int? TypeID { get; set; }

        public virtual ICollection<Ad_Images> Ad_Images { get; set; }
        public virtual ICollection<Ad_Periods> Ad_Periods { get; set; }
          

    }
}
