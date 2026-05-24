using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMonitoringDeviceConfirmationBLL
    {
        Task<IResponse<List<MonitoringDeviceConfirmationDto>>> GetAll(string token, string lang);
        Task<IResponse<List<MonitoringDeviceConfirmationDto>>> GetByUserId(string token, string lang);
        Task<IResponse<List<MonitoringDeviceConfirmationDto>>> GetAllForCS(string lang);
        Task<IResponse<MonitoringDeviceConfirmationDto>> GetById(int id, string token, string lang);
        Task<IResponse<MonitoringDeviceConfirmationDto>> GetByMonitoringDeviceRequestId(int monitoringDeviceRequestId, string lang);
        Task<IResponse<MonitoringDeviceConfirmationDto>> Create(MonitoringDeviceConfirmationDto dto, string token, string lang);
        Task<IResponse<MonitoringDeviceConfirmationDto>> Update(MonitoringDeviceConfirmationDto dto, string token, string lang);
        Task<IResponse<bool>> Delete(int id, string token);
    }
}
