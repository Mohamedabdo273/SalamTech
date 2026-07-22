using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    /// <summary>
    /// Service for syncing/managing records in the Zoho CRM CustomModule22 (Registration) module.
    /// URL: https://crm.zoho.com/crm/org886526684/tab/CustomModule22/begin
    /// </summary>
    public interface IZohoRegistrationService
    {
        Task<bool> SyncDoctorsToZohoAsync(int skip, int take);
        Task<bool> SyncClinicsToZohoAsync(int skip, int take);
        Task<bool> SyncSchedulesToZohoAsync(int skip, int take);
        Task<bool> SyncClinicsWithSchedulesToZohoAsync(int skip, int take);
        Task<bool> PushClinicToZohoAsync(int healthEntityId);
        Task<bool> PushClinicSchedulesToZohoAsync(int healthEntityId);

        /// <summary>
        /// Pulls all schedules from Zoho CustomModule7, then creates or updates
        /// the matching DoctorWorkingDay + DoctorWorkingDayTime in the local DB.
        /// Match key: ZohoScheduleId (primary) or Code/Name (fallback).
        /// Returns the total number of records processed successfully.
        /// </summary>
        Task<int> ImportSchedulesFromZohoModule7Async();
        Task<bool> SyncDoctorsToZohoAsyncId(int doctorId);
        Task<bool> PushDocumentImageToZohoAsync(string doctorCode, string imageUrl, string fieldName);
        Task<bool> UpsertDoctorAsync(ZohoRegistrationDoctorDto doctor);
        Task<bool> UpsertDoctorsBulkAsync(IEnumerable<ZohoRegistrationDoctorDto> doctors);
        Task<bool> DeleteDoctorAsync(string doctorId);
        Task<bool> DeleteDoctorsBulkAsync(IEnumerable<string> doctorIds);
        Task<bool> DeleteFirstNDoctorsAsync(int count);
        Task<IEnumerable<ZohoRegistrationDoctorDto>> GetDoctorsFromZohoAsync();
        Task<List<ZohoRegistrationDoctorDto>> GetDoctorsLightAsync();
        Task<ZohoRegistrationDoctorDto> GetDoctorFromZohoByIdAsync(string zohoId);
        Task<ZohoRegistrationDoctorDto> GetDoctorFromZohoByMobileAsync(string mobile);
        Task<IEnumerable<ZohoRegistrationCertificateDto>> GetDoctorCertificatesFromZohoAsync(string zohoId);
        Task<IEnumerable<ZohoClinicRegistrationDto>> GetClinicRegistrationsFromZohoAsync(string zohoId);
        Task<int?> CreateHealthEntityFromClinicRegistrationAsync(string zohoId);
        Task<bool> UpsertDoctorFromZohoAsync(string zohoId, string mobile = null);
        Task<bool> CreateDoctorFromZohoAsync(string zohoId = null, string mobile = null);
        Task<bool> UpdateDoctorFromZohoAsync(string zohoId, string mobile = null);
        Task<int> ImportUsersFromZohoAsync();
        Task<int> ImportDoctorCertificatesFromZohoAsync(string zohoId);
        Task<bool> PushDoctorCertificatesToZohoAsync(int doctorId);
        Task<(int Deleted, int Failed)> DeleteAllCertificatesFromZohoAsync();
        Task<IEnumerable<string>> GetAllSpecialistNamesAsync();
        Task<bool> PushSubspecialtiesToZohoAsync();
        Task<string> RefreshAccessTokenAsync();
        /// <summary>
        /// Upload all images for a specific doctor to Zoho Attachments.
        /// Fetches images from Azure Blob and uploads to Zoho via HTTPS.
        /// Returns diagnostic info: urls tried, uploaded count, failed count.
        /// </summary>
        Task<(int Uploaded, int Failed, List<string> Details)> UploadDoctorImagesByCodeAsync(string doctorCode, string zohoContactId);
    }
}
