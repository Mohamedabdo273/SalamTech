using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientMedicineAllergy : EntityBase
    {
        public int Id { get; set; }
        public int MedicineAllergiesId { get; set; }
        public int PatientId { get; set; }

        public virtual MedicineAllergy MedicineAllergies { get; set; }
        public virtual Patient Patient { get; set; }
    }
}
