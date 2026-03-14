using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Services_Tests : EntityBase
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public decimal ServicePrice { get; set; }
        public int Type { get; set; }



        public virtual ICollection<LabServices> LabServices { get; set; }
        public virtual ICollection<AppointmentDetails> AppointmentDetails { get; set; }
        public virtual ICollection<LabServicePrice> LabServicePrices { get; set; }

    }
}
