using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityOffer_Images : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntity_OffersId { get; set; }
        public string ImageURL { get; set; }

        public virtual HealthEntity_Offers HealthEntity_Offers { get; set; }
    }
}
