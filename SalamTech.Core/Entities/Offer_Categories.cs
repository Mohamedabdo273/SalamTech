using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class Offer_Categories : EntityBase
    {
        public Offer_Categories()
        {
            
            HealthEntityOffers = new HashSet<HealthEntity_Offers>();
        }
        public int id { get; set; }
         public int? SpecID { get; set; }
        public string NameEn { get; set; }
        public string DecriptionEn { get; set; }
        public string image { get; set; }       
        public int? ParentID { get; set; }
        public string NameAr { get; set; }
        public string DescriptionAr { get; set; }

        public virtual ICollection<HealthEntity_Offers> HealthEntityOffers { get; set; }

    }
}
