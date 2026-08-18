using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace SalamTech.Core.Entities
{
    [Table("Labs")]
    public partial class Labs : EntityBase
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public string? Image { get; set; }
        public int Type { get; set; }

        // Navigation property
        public virtual ICollection<LabBranches> LabBranches { get; set; }
        public virtual ICollection<LabServices> LabServices { get; set; }
        public virtual ICollection<LabAvailability> LabAvailabilities { get; set; }
        public virtual ICollection<LabServicePrice> LabServicePrices { get; set; }

    }
}
