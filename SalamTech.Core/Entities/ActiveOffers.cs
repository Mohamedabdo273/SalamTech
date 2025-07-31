using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ActiveOffers : EntityBase
    {
       

        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int Offer_Categoriesid { get; set; }
        public decimal PriceBefore { get; set; }
        public int DiscountPerc { get; set; }
        public decimal PriceAfter { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceDescEn { get; set; }
        public string DeviceNameEn { get; set; }
        public string DeviceNameAr { get; set; }
        public string DescAr { get; set; }
        public string DescEn { get; set; }
        public string ServiceNameAr { get; set; }
        public string ServiceDescAr { get; set; }
        public int OfferSubCategoryID { get; set; }
        public int SessionCount { get; set; }
        public int OfferStatus { get; set; }
        public string CS_Comment { get; set; }
        public string Doctor_Comment { get; set; }
        public string L3nameEn { get; set; }
        public string L3NameAr { get; set; }
        public string L2NameAr { get; set; }
        public string L2nameEn { get; set; }
        public string L1NameAr { get; set; }
        public string L1nameEn { get; set; }
        public int SpecID { get; set; }
        public string L1image { get; set; }

        public int L3ID { get; set; }
        public int L2ID { get; set; }
        public int L1ID { get; set; }
        public int bookings { get; set; }



        

    }
}
