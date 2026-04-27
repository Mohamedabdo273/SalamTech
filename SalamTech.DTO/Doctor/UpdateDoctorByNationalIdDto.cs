using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace SalamTech.DTO
{
    public class UpdateDoctorByNationalIdDto
    {
        [Required]
        public string NationalId { get; set; }

        public string SyndicateId { get; set; }

        public string Title { get; set; }
        public string Disc { get; set; }
        // Backward-compatible alias used by existing controller imports.
        public string DoctorInfoAr
        {
            get => Disc;
            set => Disc = value;
        }

        public string Specialist { get; set; }
        public List<string> SubSpecialists { get; set; }
        public int Year { get; set; }
       
    }
}
