using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoOffersPushResultDto
    {
        public bool Success { get; set; }
        public int TotalServiceNames { get; set; }
        public int PushedCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> FailedServiceNames { get; set; } = new List<string>();
        public string ErrorMessage { get; set; }
    }
}
