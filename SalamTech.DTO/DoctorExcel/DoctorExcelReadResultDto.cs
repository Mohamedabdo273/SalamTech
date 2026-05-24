using System.Collections.Generic;
using SalamTech.DTO;

namespace SalamTech.DTO.DoctorExcel
{
    public class DoctorExcelReadResultDto
    {
        public int TotalRows { get; set; }
        public int ReadRows { get; set; }
        public List<string> ExpectedHeaders { get; set; } = new List<string>();
        public List<string> FoundHeaders { get; set; } = new List<string>();
        public List<DoctorExcelRowDto> Rows { get; set; } = new List<DoctorExcelRowDto>();
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class DoctorExcelRowDto
    {
        public int RowNumber { get; set; }
        public Dictionary<string, string> Columns { get; set; } = new Dictionary<string, string>();
        public bool IsDoctorMatched { get; set; }
        public DoctorShortDTO MatchedDoctor { get; set; }
        public string MatchMessage { get; set; }
    }

    public class DoctorCertificateExcelRowUpdateDto
    {
        public int RowNumber { get; set; }
        public string Phone { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string SyndicateId { get; set; }
        public string Url { get; set; }
    }

    public class DoctorCertificateExcelUpdateResultDto
    {
        public int TotalRows { get; set; }
        public int ProcessedRows { get; set; }
        public int UpdatedRows { get; set; }
        public int FailedRows { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
