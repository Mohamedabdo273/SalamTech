using System.Collections.Generic;

namespace SalamTech.DTO.ImportHealthEntity
{
    public class UpdateHealthEntityNamesFromExcelResultDto
    {
        public int TotalRows { get; set; }
        public int UpdatedCount { get; set; }
        public List<string> SkippedPhones { get; set; } = new List<string>();
        public List<string> ErrorMessages { get; set; } = new List<string>();
    }

    public class UpdateSpecialistNamesFromExcelResultDto
    {
        public int TotalRows { get; set; }
        public int Updated { get; set; }
        public int NotFound { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class ImportAreasFromExcelResultDto
    {
        public int TotalRows { get; set; }
        public int Created { get; set; }
        public int Skipped { get; set; }
        public int CityNotFound { get; set; }
        public int CitiesCreated { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
