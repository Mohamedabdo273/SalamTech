using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMobileClinicFormBLL
    {
        Task<IResponse<List<GetMobileClinicFormDto>>> GetAll(string token, string lang);
        Task<IResponse<List<GetMobileClinicFormDto>>> GetAllWithoutUser(string lang);
        Task<IResponse<GetMobileClinicFormDto>> GetById(int id, string token, string lang);
        Task<IResponse<GetMobileClinicFormDto>> Create(CreateMobileClinicFormDto dto, string token, string lang);
        Task<IResponse<GetMobileClinicFormDto>> Update(UpdateMobileClinicFormDto dto, string token, string lang);
        Task<IResponse<bool>> Delete(int id, string token);
    }
}