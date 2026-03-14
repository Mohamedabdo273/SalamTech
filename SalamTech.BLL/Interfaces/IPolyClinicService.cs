using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    public interface IPolyClinicService
    {
        Task<IEnumerable<ZohoPolyClinicDto>> GetAllPolyClinicsAsync();
        Task<ZohoPolyClinicDto> GetPolyClinicAsync(string zohoId = null, string code = null);
        Task<ZohoPolyClinicDto> GetPolyClinicByZohoIdAsync(string zohoId);
        Task<ZohoPolyClinicDto> GetPolyClinicByCodeAsync(string code);
        Task<PolyClinicCreateResultDto> CreatePolyClinicFromZohoAsync(string zohoId = null, string code = null);
        IEnumerable<ZohoFileUploadRefDto> GetPolyClinicFileUploadReferences(ZohoPolyClinicDto polyClinic);
        Task<Dictionary<string, string>> DownloadPolyClinicFileUploadsAsync(ZohoPolyClinicDto polyClinic);
        ZohoFileUploadRefDto ExtractFileUploadReference(string fieldApiName, object fileFieldValue);
    }
}