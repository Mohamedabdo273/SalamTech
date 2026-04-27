using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.ServicePhase2;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IServicePhase2BLL
    {
        Task<IResponse<List<GetServicePhase2Dto>>> GetAll(string lang);
        Task<IResponse<GetServicePhase2Dto>> GetById(int id, string lang);
        Task<IResponse<GetServicePhase2Dto>> Create(CreateServicePhase2Dto dto, string lang);
        Task<IResponse<GetServicePhase2Dto>> Update(UpdateServicePhase2Dto dto, string lang);
        Task<IResponse<bool>> Delete(int id);
    }
}
