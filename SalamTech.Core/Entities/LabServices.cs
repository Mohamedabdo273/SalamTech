using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace SalamTech.Core.Entities
{
    [Table("LabServices")]
    public partial class LabServices : EntityBase
    {
        public int Id { get; set; }
        public int LabId { get; set; }
        public int ServiceId { get; set; }

         public virtual Labs Lab { get; set; }
        public virtual Services_Tests Service { get; set; }
    }
}
