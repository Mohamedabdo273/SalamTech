using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityGallery : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public string ImageUrl { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
    }
}
