using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMobileClinicConfirmationFormBLL
    {
        Task<IResponse<List<MobileClinicConfirmationFormDto>>> GetAll(string token, string lang);
        Task<IResponse<List<MobileClinicConfirmationFormDto>>> GetAllWithoutUser(string lang);
        Task<IResponse<MobileClinicConfirmationFormDto>> GetById(int id, string token, string lang);
        Task<IResponse<MobileClinicConfirmationFormDto>> Create(MobileClinicConfirmationFormDto dto, string token, string lang);
        Task<IResponse<MobileClinicConfirmationFormDto>> Update(MobileClinicConfirmationFormDto dto, string token, string lang);
        Task<IResponse<bool>> Delete(int id, string token);
    }
}
