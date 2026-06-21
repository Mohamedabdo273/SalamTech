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
        Task<bool> SyncPatientsToZohoAsync(int skip, int take);

        /// <summary>
        /// Push a single patient (by local Patient.Id) to Zoho CRM immediately.
        /// Called automatically after a new patient is created locally.
        /// Saves the returned ZohoId back to the local Patient row.
        /// </summary>
        Task<bool> PushPatientByIdAsync(int patientId);

        /// <summary>
        /// Bulk-pull patients from Zoho Accounts and create/update them in the local DB.
        /// Match priority: Code → Phone_1. skip/take control how many Zoho records to process.
        /// Returns (Created, Updated, Failed).
        /// </summary>
        Task<(int Created, int Updated, int Failed)> ImportPatientsFromZohoAsync(int skip, int take);

        // ── Pull: Zoho CRM → local DB ────────────────────────────────────────

        /// <summary>
        /// Pull a patient from Zoho CRM by phone number and upsert into the local database.
        /// If no local User matches the phone: creates a new User + Patient + PatientMedicalInfo.
        /// If a local User already exists: updates the existing Patient + PatientMedicalInfo.
        /// Returns false if no CRM record is found for that phone.
        /// </summary>
        Task<bool> UpsertPatientFromZohoByPhoneAsync(string phone);

        /// <summary>
        /// Fetch a patient from Zoho CRM by Zoho record ID and upsert into the local database.
        /// Match priority: Code → ZohoId → Phone. Creates if not found, updates if found.
        /// Returns ("CREATED"|"UPDATED"|"SKIPPED", patientId) tuple.
        /// </summary>
        Task<(string Action, int? PatientId)> UpsertPatientFromZohoByIdAsync(string zohoId);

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
