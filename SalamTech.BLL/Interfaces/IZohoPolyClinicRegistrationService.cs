using System.Threading.Tasks;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    /// <summary>
    /// Service for fetching and importing PolyClinic owner registration data
    /// from Zoho CRM CustomModule1.
    /// </summary>
    public interface IZohoPolyClinicRegistrationService
    {
        /// <summary>
        /// Fetches raw PolyClinic registration data from Zoho CRM by the given Zoho record ID.
        /// </summary>
        Task<ZohoPolyClinicOwnerRegistrationDto> GetPolyClinicRegistrationByZohoIdAsync(string zohoId);

        /// <summary>
        /// Creates or updates a PolyClinic (Poly_owner + Poly_info) in the database
        /// using data fetched from Zoho CRM for the given Zoho record ID.
        /// Downloads and saves all image/file fields.
        /// </summary>
        Task<PolyClinicOwnerRegistrationResultDto> CreateOrUpdatePolyClinicFromZohoAsync(string zohoId);

        /// <summary>
        /// Fetches PolyClinic HealthEntity data from Zoho CRM CustomModule3 by record id.
        /// </summary>
        Task<ZohoPolyClinicHealthEntityDto> GetPolyClinicHealthEntityByZohoIdAsync(string zohoId);

        /// <summary>
        /// Creates a new local HealthEntity (HealthEntityTypeId = 6 / Polyclinic)
        /// from Zoho CRM CustomModule3 record.
        /// Returns null if the Zoho record is not found.
        /// Returns an existing record (IsNew=false) if a duplicate is detected by ZohoId, Code, or Poly_infoID.
        /// </summary>
        Task<PolyClinicHealthEntityCreateResultDto> CreateHealthEntityFromPolyClinicModuleAsync(string zohoId);

        /// <summary>
        /// Forces a new Zoho access token to be retrieved and returns it.
        /// </summary>
        Task<string> RefreshAccessTokenAsync();

        /// <summary>
        /// Fetches PolyClinic doctor data from Zoho CRM CustomModule4 by record id.
        /// </summary>
        Task<ZohoPolyClinicDoctorDto> GetPolyClinicDoctorByZohoIdAsync(string zohoId);

        /// <summary>
        /// Creates or updates a local doctor from Zoho CRM CustomModule4 and links it to its PolyClinic lookup.
        /// Also downloads doctor images and creates doctor documents/certificate.
        /// </summary>
        Task<PolyClinicDoctorCreateResultDto> CreateDoctorToPolyClinicFromZohoAsync(string zohoId);

        /// <summary>
        /// Fetches PolyClinic certificate data from Zoho CRM CustomModule9 by record id.
        /// </summary>
        Task<ZohoPolyClinicCertificateDto> GetPolyClinicCertificateByZohoIdAsync(string zohoId);

        /// <summary>
        /// Creates or updates a local certificate from Zoho CRM CustomModule9.
        /// Upsert is matched by Zoho certificate id or certificate code.
        /// </summary>
        Task<PolyClinicCertificateCreateResultDto> CreateOrUpdatePolyClinicCertificateFromZohoAsync(string zohoId);

        /// <summary>
        /// Pushes all PolyClinic data to Zoho CRM with pagination.
        /// Includes: PolyClinic owner (CustomModule1), HealthEntity clinics (CustomModule3), 
        /// linked doctors (CustomModule4), and their certificates (CustomModule9).
        /// Also uploads all associated images.
        /// </summary>
        Task<PolyClinicPushBatchResultDto> PushPolyClinicDataToZhoAsync(int skip, int take);
    }
}
