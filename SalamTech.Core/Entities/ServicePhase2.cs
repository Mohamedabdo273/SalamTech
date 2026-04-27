using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class ServicePhase2 : EntityBase
    {
        public ServicePhase2()
        {
            NursingServices = new HashSet<NursingService>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }

        public virtual ICollection<NursingService> NursingServices { get; set; }
    }
}
