using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.Core.Entities
{
    public partial class HealthEntityFeatures :EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityID { get; set; }
        
        public int featureID { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
        public virtual features Feature { get; set; }
     }
}
