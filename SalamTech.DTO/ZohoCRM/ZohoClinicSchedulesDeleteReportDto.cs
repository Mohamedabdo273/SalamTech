using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>Result of deleting all schedules (CustomModule7) of one clinic from Zoho.</summary>
    public class ZohoClinicSchedulesDeleteReportDto
    {
        /// <summary>True = nothing was changed, this is only what would happen.</summary>
        public bool DryRun { get; set; }
        public string ClinicZohoId { get; set; }
        /// <summary>Local HealthEntity id with this ZohoRecordId (null when not found locally).</summary>
        public int? LocalClinicId { get; set; }
        /// <summary>Schedules found in Zoho for this clinic.</summary>
        public int Found { get; set; }
        public int Deleted { get; set; }
        public int Failed { get; set; }
        public List<string> DeletedIds { get; set; } = new();
        public List<string> FailedIds { get; set; } = new();
        /// <summary>Bookings (CustomModule12) of this clinic that point to one of these schedules.</summary>
        public int BookingsLinked { get; set; }
        /// <summary>True when the clinic's schedules were pushed again from the local DB after the delete.</summary>
        public bool Repushed { get; set; }
        /// <summary>Bookings moved to the re-pushed schedule with the same Code.</summary>
        public int BookingsRepointed { get; set; }
        /// <summary>Bookings left pointing to a deleted schedule (no re-pushed schedule with the same Code).</summary>
        public int BookingsNotRepointed { get; set; }
        public string ErrorMessage { get; set; }
    }
}
