using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface INursingServiceBLL
    {
        Task<IResponse<List<GetNursingServiceDto>>> GetAll(string token, string lang);
        Task<IResponse<List<GetNursingServiceDto>>> GetAllWithoutUser(string lang);
        Task<IResponse<GetNursingServiceDto>> GetById(int id, string token, string lang);
        Task<IResponse<GetNursingServiceDto>> Create(CreateNursingServiceDto dto, string token, string lang);
        Task<IResponse<GetNursingServiceDto>> Update(UpdateNursingServiceDto dto, string token, string lang);
        Task<IResponse<bool>> Delete(int id, string token);
    }
}