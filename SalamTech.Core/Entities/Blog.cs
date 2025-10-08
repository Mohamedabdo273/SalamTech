using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Blog : EntityBase
    {

      public int id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string image { get; set; }
        public bool inactive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool isVideo { get; set; }
        public bool NewBlog { get; set; } =false;
        public int TypeID { get; set; }
        public virtual ICollection<PostSection> PostSection { get; set; }


    }
}
