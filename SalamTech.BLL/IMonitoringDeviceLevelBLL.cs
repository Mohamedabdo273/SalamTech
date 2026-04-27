using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMonitoringDeviceLevelBLL
    {
        Task<IResponse<List<GetMonitoringDeviceLevelDto>>> GetAll(string lang);

        Task<IResponse<GetMonitoringDeviceLevelDto>> GetById(int id, string lang);

        Task<IResponse<GetMonitoringDeviceLevelDto>> Create(CreateMonitoringDeviceLevelDto createDto);

        Task<IResponse<GetMonitoringDeviceLevelDto>> Update(int id, CreateMonitoringDeviceLevelDto updateDto);

        Task<IResponse<bool>> Delete(int id);
    }
}
