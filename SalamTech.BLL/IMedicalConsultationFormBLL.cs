using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.QandA;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IMedicalConsultationFormBLL
    {
        Task<IResponse<List<GetMedicalConsultationFormDto>>> GetAll(string token, string culture);
        Task<IResponse<GetMedicalConsultationFormDto>> GetById(int id, string token, string culture);
        Task<IResponse<GetMedicalConsultationFormDto>> Create(CreateMedicalConsultationFormDto dto, string token);
        Task<IResponse<GetMedicalConsultationFormDto>> Update(UpdateMedicalConsultationFormDto dto, string token);
        Task<IResponse<bool>> Delete(int id, string token);
    }
}
