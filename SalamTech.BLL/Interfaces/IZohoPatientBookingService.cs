using System.Threading.Tasks;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoPatientBookingService
    {
        /// <summary>
        /// Pushes Upcoming appointments (AppointmentDate > now, IsCancel = false) for all patients
        /// to Zoho CustomModule12, setting Booking_Status = "Upcoming".
        /// </summary>
        Task<(int Synced, int Failed)> SyncUpcomingAppointmentsAsync(int skip, int take);

        /// <summary>
        /// Pushes Completed appointments (IsCompleted = true) to Zoho CustomModule12.
        /// </summary>
        Task<(int Synced, int Failed)> SyncCompletedAppointmentsAsync(int skip, int take);

        /// <summary>
        /// Pushes Cancelled appointments (IsCancel = true) to Zoho CustomModule12.
        /// </summary>
        Task<(int Synced, int Failed)> SyncCancelledAppointmentsAsync(int skip, int take);

        /// <summary>
        /// Pushes all three types (Upcoming + Complete + Cancel) in one call.
        /// </summary>
        Task<(int Synced, int Failed)> SyncAllAppointmentsAsync(int skip, int take);

        /// <summary>
        /// Pulls Patient Booking records from Zoho CustomModule12 and creates/updates
        /// PatientAppointment rows in the local DB.
        /// Match priority: Code → ZohoId.
        /// Resolves: Patient (Accounts ZohoId), Doctor (ZohoId), Clinic (ZohoRecordId), Schedule (ZohoScheduleId).
        /// Returns (Created, Updated, Failed).
        /// </summary>
        Task<(int Created, int Updated, int Failed)> ImportAppointmentsFromZohoAsync(int skip, int take);

        /// <summary>
        /// Fetch a single Patient Booking from Zoho CustomModule12 by Zoho record ID and
        /// upsert into the local DB. Match priority: Code → ZohoId.
        /// Returns ("CREATED"|"UPDATED"|"SKIPPED"|"FAILED").
        /// </summary>
        Task<string> UpsertAppointmentFromZohoByIdAsync(string zohoId);

        /// <summary>
        /// Push a single PatientAppointment (by local Id) to Zoho CustomModule12 immediately.
        /// Called automatically after a new appointment is created locally.
        /// Saves the returned ZohoId back to the local row.
        /// </summary>
        Task<bool> PushAppointmentByIdAsync(int appointmentId);

        /// <summary>
        /// Fetches a Patient Booking from Zoho by ZohoId, resolves all lookups
        /// (Patient, Clinic, Doctor, Schedule), parses AppointmentDate from Schedule date + Appointment_Slot1 time,
        /// and creates a new PatientAppointment in the local DB.
        /// Returns ("CREATED"|"ALREADY_EXISTS"|"FAILED"|"SKIPPED").
        /// </summary>
        Task<string> CreateAppointmentFromZohoAsync(string zohoId);
    }
}
