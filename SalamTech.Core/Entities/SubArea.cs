using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
   public partial class  SubArea:EntityBase
    {

      
        public int Id { get; set; }
        public string? NameEn { get; set; }
        public string? NameAr { get; set; }
        public int AreaId { get; set; }
 
        public virtual Area Area { get; set; }
        public virtual ICollection<HealthEntity> HealthEntities { get; set; }
    }
}
