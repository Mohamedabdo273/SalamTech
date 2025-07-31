using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientEmrdetail : EntityBase
    {
        public int Id { get; set; }
        public int PatientEmrid { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public virtual PatientEmr PatientEmr { get; set; }
    }
}
