using System.Threading.Tasks;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    /// <summary>
    /// Syncs Patient records between the local database and Zoho CRM Accounts module.
    /// CRM URL: https://crm.zoho.com/crm/org886526684/tab/Accounts/begin
    /// </summary>
    public interface IZohoPatientService
    {
        // ── Push: local DB → Zoho CRM ────────────────────────────────────────

        /// <summary>
        /// Bulk-push patients from the local database to Zoho CRM (Accounts module).
        /// Uses Phone_1 as the duplicate-check field so existing CRM records are updated.
        /// </summary>
        /// <param name="skip">Number of patients to skip (for pagination).</param>
        /// <param name="take">Number of patients to process in this batch.</param>
        /// <returns>True if all records succeeded, false if any failed.</returns>
        Task<bool> SyncPatientsToZohoAsync(int skip, int take);

        // ── Pull: Zoho CRM → local DB ────────────────────────────────────────

        /// <summary>
        /// Pull a patient from Zoho CRM by phone number and upsert into the local database.
        /// If no local User matches the phone: creates a new User + Patient + PatientMedicalInfo.
        /// If a local User already exists: updates the existing Patient + PatientMedicalInfo.
        /// Returns false if no CRM record is found for that phone.
        /// </summary>
        Task<bool> UpsertPatientFromZohoByPhoneAsync(string phone);

        // ── Read-only from Zoho (no local DB change) ─────────────────────────

        /// <summary>
        /// Read patient data from Zoho CRM by phone number. Does NOT modify the local DB.
        /// Returns null if no record is found.
        /// </summary>
        Task<ZohoPatientDto> PullPatientFromZohoByPhoneAsync(string phone);

        /// <summary>
        /// Read patient data from Zoho CRM by Zoho record ID. Does NOT modify the local DB.
        /// Returns null if not found.
        /// </summary>
        Task<ZohoPatientDto> PullPatientFromZohoByIdAsync(string zohoId);
    }
}
