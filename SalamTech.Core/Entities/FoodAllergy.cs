using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class FoodAllergy : EntityBase
    {
        public FoodAllergy()
        {
            PatientFoodAllergies = new HashSet<PatientFoodAllergy>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }

        public virtual ICollection<PatientFoodAllergy> PatientFoodAllergies { get; set; }
    }
}
