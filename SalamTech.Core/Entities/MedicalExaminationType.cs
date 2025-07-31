using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class MedicalExaminationType : EntityBase
    {
        public MedicalExaminationType()
        {
            DoctorMedicalExaminationTypes = new HashSet<DoctorMedicalExaminationType>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Image { get; set; }
        public bool Inactive { get; set; }
        public string description { get; set; }
        public string descriptionAr { get; set; }


        public virtual ICollection<DoctorMedicalExaminationType> DoctorMedicalExaminationTypes { get; set; }
    }
}
