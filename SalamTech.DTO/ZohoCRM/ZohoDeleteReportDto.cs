using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoDeleteReportDto
    {
        public string Error { get; set; }
        public int TotalIds { get; set; }
        public int DeletedCountBestEffort { get; set; }
        public int TotalBatches { get; set; }
        public int FailedBatches { get; set; }
        public List<ZohoDeleteBatchFailureDto> Failures { get; set; } = new List<ZohoDeleteBatchFailureDto>();
    }

    public class ZohoDeleteBatchFailureDto
    {
        public int BatchNumber { get; set; }
        public int BatchSize { get; set; }
        public int? StatusCode { get; set; }
        public string BodySnippet { get; set; }
        public string Note { get; set; }
    }
}
