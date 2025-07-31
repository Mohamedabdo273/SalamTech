using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Highlights : EntityBase
    {

        public int id { get; set; }
        public string Title { get; set; }
        public string Details { get; set; }
        public string ImageURL { get; set; }
        public bool inactive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool IsHighlight { get; set; }
      



    }
}
