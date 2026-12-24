using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>Result of cleaning duplicate schedules (same Code) in Zoho CustomModule7.</summary>
    public class ZohoScheduleDuplicatesReportDto
    {
        /// <summary>True = nothing was changed in Zoho or the DB, this is only what would happen.</summary>
        public bool DryRun { get; set; }
        public int TotalSchedules { get; set; }
        public int DuplicateGroups { get; set; }
        /// <summary>Duplicate records (all copies except the kept one).</summary>
        public int DuplicateRecords { get; set; }
        public int BookingsRepointed { get; set; }
        public int Deleted { get; set; }
        public int Failed { get; set; }
        public string ErrorMessage { get; set; }
        public List<ZohoScheduleDuplicateGroupDto> Groups { get; set; } = new();
    }

    public class ZohoScheduleDuplicateGroupDto
    {
        public string Code { get; set; }
        public string KeptId { get; set; }
        /// <summary>Why this copy was kept: "LinkedInDB", "MostBookings" or "Oldest".</summary>
        public string KeptReason { get; set; }
        public List<string> DuplicateIds { get; set; } = new();
        /// <summary>Bookings (CustomModule12) moved from the duplicates to the kept schedule.</summary>
        public int BookingsToRepoint { get; set; }
        public List<string> DeletedIds { get; set; } = new();
        public List<string> FailedIds { get; set; } = new();
    }
}
