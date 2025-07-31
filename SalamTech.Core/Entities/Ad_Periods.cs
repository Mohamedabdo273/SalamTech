using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
   public partial class Ad_Periods:EntityBase
    {
        public int Id { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool? Deleted { get; set; }
        public int AdsId { get; set; }
        public virtual Ads Ads { get; set; }


    }
}
