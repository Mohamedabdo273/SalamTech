using System.Threading.Tasks;
using SalamTech.Core.Entities;

namespace SalamTech.BLL.Interfaces
{
    /// <summary>
    /// Webhook service for Doctor events - triggers Zoho sync on create/update
    /// </summary>
    public interface IDoctorWebhookService
    {
        /// <summary>
        /// Triggers when a new doctor is created
        /// Uploads doctor to Zoho Contacts if StatusId = 1 and has NationalId
        /// </summary>
        Task<bool> OnDoctorCreatedAsync(int Id);

        /// <summary>
        /// Triggers when a doctor is edited/updated
        /// Updates existing doctor data in Zoho (searches by NationalId first)
        /// </summary>
        Task<bool> OnDoctorEditAsync(int Id);

        /// <summary>
        /// Runs after a doctor's profile is updated. A doctor with no ZohoId (not in the CRM yet)
        /// is pushed the same way as a new doctor (OnDoctorCreatedAsync); one with a ZohoId is
        /// updated (OnDoctorEditAsync). Runs in its own DI scope so callers can fire it without
        /// awaiting. Never throws: failures are logged and reported as false.
        /// </summary>
        Task<bool> OnDoctorProfileUpdatedAsync(int Id);

        /// <summary>
        /// Triggers when a new health entity (clinic/hospital) is created
        /// Uploads health entity to Zoho Products module
        /// </summary>
        Task<bool> OnHealthEntityCreatedAsync(int healthEntityId);

        /// <summary>
        /// Triggers when a health entity is edited/updated
        /// Updates existing health entity in Zoho Products OR creates new if not found (true Upsert)
        /// </summary>
        Task<bool> OnHealthEntityEditAsync(int healthEntityId);

        /// <summary>
        /// Triggers when a doctor is updated
        /// Syncs updated data to Zoho
        /// </summary>
        Task OnDoctorUpdatedAsync(Doctor doctor);

        /// <summary>
        /// Triggers when a doctor document is deleted
        /// Removes attachment from doctor's Zoho record
        /// </summary>
        Task OnDoctorDocumentDeletedAsync(string doctorZohoId, string documentUrl);

    /// <summary>
    /// Uploads National ID photo 1 for a doctor to Zoho
    /// </summary>
    Task OnDoctorNationalIdPhoto1CreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads National ID photo 2 for a doctor to Zoho
    /// </summary>
    Task OnDoctorNationalIdPhoto2CreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Syndicate ID photo for a doctor to Zoho
    /// </summary>
    Task OnDoctorSyndicateIdPhotoCreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Medical License photo 1 for a doctor to Zoho
    /// </summary>
    Task OnDoctorMedicalLicensePhoto1CreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Medical License photo 2 for a doctor to Zoho
    /// </summary>
    Task OnDoctorMedicalLicensePhoto2CreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Medical License photo 3 for a doctor to Zoho
    /// </summary>
    Task OnDoctorMedicalLicensePhoto3CreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Medical License photo 4 for a doctor to Zoho
    /// </summary>
    Task OnDoctorMedicalLicensePhoto4CreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Form document for a doctor to Zoho
    /// </summary>
    Task OnDoctorFormCreatedAsync(DoctorDocument document);

    /// <summary>
    /// Uploads Approval document for a doctor to Zoho
    /// </summary>
    Task OnDoctorApprovalCreatedAsync(DoctorDocument document);
    }
}