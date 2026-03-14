using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalamTech.Core.Entities
{
    public class PatientRelationshipType : EntityBase
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string NameAr { get; set; }
        
        public virtual ICollection<PatientAppointment> PatientAppointments { get; set; }

        public string GetName(string language = "en")
        {
            return string.Equals(language, "en", StringComparison.OrdinalIgnoreCase) 
                ? Name 
                : NameAr;
        }
    }
}
