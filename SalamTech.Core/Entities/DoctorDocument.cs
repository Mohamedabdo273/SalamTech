using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorDocument : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int LegalDocumentTypeId { get; set; }
        public int? DocumentOrder { get; set; }
        public string DocumentUrl { get; set; }
        public DateTime? CrreatedDate { get; set; }

        public virtual Doctor Doctor { get; set; }  
        public virtual LegalDocumentType LegalDocumentType { get; set; }
    }
}
