using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMonitoringDeviceBLL
    {
        Task<IResponse<List<GetMonitoringDeviceDto>>> GetAll(string lang);

        Task<IResponse<GetMonitoringDeviceDto>> GetById(int id, string lang);

        Task<IResponse<List<GetMonitoringDeviceDto>>> GetByLevelId(int levelId, string lang);

        Task<IResponse<GetMonitoringDeviceDto>> Create(CreateMonitoringDeviceDto createDto, string imagePath);

        Task<IResponse<GetMonitoringDeviceDto>> Update(int id, CreateMonitoringDeviceDto updateDto, string imagePath = null);

        Task<IResponse<bool>> Delete(int id);
    }
}
