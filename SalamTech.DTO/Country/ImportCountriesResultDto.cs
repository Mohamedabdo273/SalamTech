using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO
{
    public class ImportCountriesResultDto
    {
        public int SuccessCount { get; set; }
        public int DuplicateCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> DuplicateNames { get; set; } = new List<string>();
        public List<string> ErrorMessages { get; set; } = new List<string>();
        public List<DoctorNationalIdMatchDto> DoctorNationalIdMatches { get; set; } = new List<DoctorNationalIdMatchDto>();
    }

    public class DoctorNationalIdMatchDto
    {
        public int RowNumber { get; set; }
        public string NationalId { get; set; }
        public bool IsMatched { get; set; }
        public int? DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string DoctorNameAr { get; set; }
        public string Message { get; set; }
    }
}
