using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class LegalDocumentType : EntityBase
    {
        public LegalDocumentType()
        {
            DoctorDocuments = new HashSet<DoctorDocument>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Doc_Desc { get; set; }
        public string Doc_DescAr { get; set; }
        public bool Csdocumnet { get; set; }
        public bool Inactive { get; set; }
        public int? RequiredImages { get; set; }
        public int? ImageCount { get; set; }
        
        public virtual ICollection<DoctorDocument> DoctorDocuments { get; set; }
    }
}
