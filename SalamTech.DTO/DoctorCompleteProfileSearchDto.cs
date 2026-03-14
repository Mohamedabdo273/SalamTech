using System;

namespace SalamTech.DTO
{
    public class DoctorCompleteProfileSearchDto
    {
        public string SearchText { get; set; }
        public int SkipCount { get; set; } = 0;
        public int MaxResultCount { get; set; } = 10;
    }
}
