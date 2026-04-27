using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface INursingConfirmationBLL
    {
        Task<IResponse<List<NursingConfirmationDto>>> GetAll(string token, string lang);
        Task<IResponse<List<NursingConfirmationDto>>> GetAllForCS(string lang);
        Task<IResponse<NursingConfirmationDto>> GetById(int id, string token, string lang);
        Task<IResponse<NursingConfirmationDto>> GetByNursingServiceId(int nursingServiceId, string lang);
        Task<IResponse<NursingConfirmationDto>> Create(NursingConfirmationDto dto, string token, string lang);
        Task<IResponse<NursingConfirmationDto>> Update(NursingConfirmationDto dto, string token, string lang);
        Task<IResponse<bool>> Delete(int id, string token);
    }
}
