using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.ErpDashboard;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IErpDashboardBLL
    {
        Task<IResponse<GetErpDashboardDto>> GetDashboardAsync(int? healthEntityId, int userId, string lang);
        Task<IResponse<List<ErpBranchDto>>> GetBranchesAsync(int? healthEntityId, int userId, string lang);
        Task<IResponse<GetErpConsumptionLogDto>> GetConsumptionLogAsync(GetErpConsumptionLogRequestDto request, int userId, string lang);
    }
}
