using System;
using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoTruncateReportDto
    {
        public string Error { get; set; }
        public int TotalLocalZohoIds { get; set; }
        public int DeletedCountBestEffort { get; set; }
        public int TotalBatches { get; set; }
        public int FailedBatches { get; set; }
        public List<ZohoTruncateBatchFailureDto> Failures { get; set; } = new List<ZohoTruncateBatchFailureDto>();
    }

    public class ZohoTruncateBatchFailureDto
    {
        public int BatchNumber { get; set; }
        public int BatchSize { get; set; }
        public int? StatusCode { get; set; }
        public string BodySnippet { get; set; }
        public string Note { get; set; }
    }
}
