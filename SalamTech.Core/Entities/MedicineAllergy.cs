using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class MedicineAllergy : EntityBase
    {
        public MedicineAllergy()
        {
            PatientMedicineAllergies = new HashSet<PatientMedicineAllergy>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }

        public virtual ICollection<PatientMedicineAllergy> PatientMedicineAllergies { get; set; }
    }
}
