using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoCrmService
    {
        Task<bool> SyncDoctorsToZohoAsync(int skip, int take);
        Task<bool> UpsertDoctorAsync(ZohoDoctorDto doctor);
        Task<bool> UpsertDoctorsBulkAsync(IEnumerable<ZohoDoctorDto> doctors);
        Task<bool> DeleteDoctorAsync(string doctorId);
        Task<bool> DeleteDoctorsBulkAsync(IEnumerable<string> doctorIds);
        Task<bool> DeleteFirstNDoctorsAsync(int count);
        Task<IEnumerable<ZohoDoctorDto>> GetDoctorsFromZohoAsync();
        Task<ZohoDoctorDto> GetDoctorFromZohoByIdAsync(string zohoId);
        Task<ZohoDoctorDto> GetDoctorFromZohoByMobileAsync(string mobile);
        Task<bool> UpsertDoctorFromZohoAsync(string zohoId, string mobile = null);
        Task<bool> CreateDoctorFromZohoAsync(string zohoId = null, string mobile = null);
        Task<bool> UpdateDoctorFromZohoAsync(string zohoId, string mobile = null);
        Task<int> ImportUsersFromZohoAsync();
        Task<IEnumerable<string>> GetAllSpecialistNamesAsync();
        Task<bool> PushSubspecialtiesToZohoAsync();
        Task<string> RefreshAccessTokenAsync();
    }
}