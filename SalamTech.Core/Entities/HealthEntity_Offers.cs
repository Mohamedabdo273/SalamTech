using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntity_Offers : EntityBase
    {
        public HealthEntity_Offers()
        {
           
            HealthEntityOffer_Images = new HashSet<HealthEntityOffer_Images>();
           
        }
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int Offer_Categoriesid { get; set; }
        public decimal PriceBefore { get; set; }
        public int DiscountPerc { get; set; }
        public decimal PriceAfter { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string  ServiceNameEn { get; set; }
        public string ServiceDescEn { get; set; }
        public string DeviceNameEn { get; set; }
        public string DeviceNameAr { get; set; }
        public int? SessionCount { get; set; }
        public string DescAr { get; set; }
        public string DescEn { get; set; }
        public int OfferSubCategoryID { get; set; }

        public string Doctor_Comment { get; set; }
        public string CS_Comment { get; set; }
        public int OfferStatus { get; set; }
        public string ServiceNameAr { get; set; }
        public string ServiceDescAr { get; set; }

        public virtual ICollection<HealthEntityOffer_Images> HealthEntityOffer_Images { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual Offer_Categories Offer_Categories { get; set; }
    }
}
