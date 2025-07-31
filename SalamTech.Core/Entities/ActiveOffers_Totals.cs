using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ActiveOffers_Totals : EntityBase
    {
       

        public int Id { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public int SpecID { get; set; }
        public int OfferCount { get; set; }

        
    }
}
