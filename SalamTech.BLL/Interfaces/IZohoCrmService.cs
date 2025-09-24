using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoCrmService
    {
        Task<bool> SyncDoctorsToZohoAsync();
        Task<bool> UpsertDoctorAsync(ZohoDoctorDto doctor);
        Task<bool> DeleteDoctorAsync(string doctorId);
        Task<bool> DeleteDoctorsBulkAsync(IEnumerable<string> doctorIds);
        Task<bool> DeleteFirstNDoctorsAsync(int count);
        Task<IEnumerable<ZohoDoctorDto>> GetDoctorsFromZohoAsync();
        Task<int> ImportUsersFromZohoAsync();
    }
}
