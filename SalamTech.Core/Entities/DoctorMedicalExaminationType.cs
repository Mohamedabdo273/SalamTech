using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorMedicalExaminationType : EntityBase
    {
        public DoctorMedicalExaminationType()
        {
            DoctorWorkingDays = new HashSet<DoctorWorkingDay>();
        }

        public int Id { get; set; }
        public int DoctorId { get; set; }
        public int MedicalExaminationTypeId { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual MedicalExaminationType MedicalExaminationType { get; set; }
        public virtual ICollection<DoctorWorkingDay> DoctorWorkingDays { get; set; }
    }
}
