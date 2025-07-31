using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientFoodAllergy : EntityBase
    {
        public int Id { get; set; }
        public int FoodAllergiesId { get; set; }
        public int Patient { get; set; }

        public virtual FoodAllergy FoodAllergies { get; set; }
        public virtual Patient PatientNavigation { get; set; }
    }
}
