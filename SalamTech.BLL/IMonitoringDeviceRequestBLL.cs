using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMonitoringDeviceRequestBLL
    {
        Task<IResponse<List<GetMonitoringDeviceRequestDto>>> GetAll(string lang);

        Task<IResponse<GetMonitoringDeviceRequestDto>> GetById(int id, string lang);

        Task<IResponse<List<GetMonitoringDeviceRequestDto>>> GetByMonitoringDeviceId(int monitoringDeviceId, string lang);

        Task<IResponse<List<GetMonitoringDeviceDto>>> GetMonitoringDevicesByLevelId(int levelId, string lang);

        Task<IResponse<GetMonitoringDeviceRequestDto>> Create(CreateMonitoringDeviceRequestDto createDto, int userId);

        Task<IResponse<GetMonitoringDeviceRequestDto>> Update(int id, CreateMonitoringDeviceRequestDto updateDto);

        Task<IResponse<bool>> Delete(int id);
    }
}
