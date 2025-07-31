using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
   public partial class Ad_Images:EntityBase
    {
        public int Id { get; set; }
        public int AdsId { get; set; }
        public string ImageURL { get; set; }
        public int? ImageOrder { get; set; }
        public bool Deleted { get; set; }
        public virtual Ads Ads { get; set; }



    }
}
