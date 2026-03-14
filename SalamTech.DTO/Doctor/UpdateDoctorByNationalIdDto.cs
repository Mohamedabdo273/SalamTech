using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO
{
    public class UpdateDoctorByNationalIdDto
    {
        [Required]
        public string NationalId { get; set; }

        public string FullNameAr { get; set; }
        public string NickNameAr { get; set; }
        public string Email { get; set; }
        public string Website { get; set; }
        public string FacebookAccount { get; set; }
        public DateTime? Birthday { get; set; }
        public string BirthdayStr { get; set; }
        public string Specialist { get; set; }
        public string SeniorityLevel { get; set; }
        public string DoctorInfoAr { get; set; }
        public List<string> SubSpecialists { get; set; }
    }
}
