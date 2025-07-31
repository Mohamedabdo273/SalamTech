using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientMedicalInfo : EntityBase
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int? Height { get; set; }
        public int? Weight { get; set; }
        public string Pressure { get; set; }
        public string SugarLevel { get; set; }
        public int? BloodTypeId { get; set; }
        public string OtherAllergies { get; set; }
        public string Prescriptions { get; set; }
        public string CurrentMedication { get; set; }
        public string PastMedication { get; set; }
        public string ChronicDiseases { get; set; }
        public string Iinjuries { get; set; }
        public string Surgeries { get; set; }

        public virtual BloodType BloodType { get; set; }
        public virtual Patient Patient { get; set; }
    }
}
