using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Blog_Links : EntityBase
    {
       
        public int id { get; set; }
        public int BlogID { get; set; }
        
        public string refLink { get; set; }



    }
}
