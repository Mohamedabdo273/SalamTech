using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace SalamTech.Core.Entities
{
    [Table("LabBranches")]
    public partial class LabBranches : EntityBase
    {
        public int Id { get; set; }
        public int LabId { get; set; }
        public int CityId { get; set; }
        public int AreaId { get; set; }
        public string BranchAddress { get; set; }

        // Navigation properties
        public virtual Labs Lab { get; set; }
        public virtual Area? Area { get; set; }
        public virtual City? City { get; set; }
    }
}
