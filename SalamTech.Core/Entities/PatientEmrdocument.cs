using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientEmrdocument : EntityBase
    {
        public int Id { get; set; }
        public int PatientEmrid { get; set; }
        public string DocumentUrl { get; set; }

        public virtual PatientEmr PatientEmr { get; set; }
    }
}
