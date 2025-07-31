using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Highlights_Reference : EntityBase
    {

        public int id { get; set; }
        public int Highlight_ID { get; set; }
        
        public string referenceLink { get; set; }



    }
}
