using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IRoyalMediaBLL
    {
        Task<IResponse<GetRoyalMediaFormcsDto>> CreateForm(CreateRoyalMediaFormcsDto dto);
        Task<IResponse<GetRoyalMediaFormcsDto>> UpdateForm(UpdateRoyalMediaFormcsDto dto);
        Task<IResponse<bool>> DeleteForm(int id);
        Task<IResponse<GetRoyalMediaFormcsDto>> GetFormById(int id);
        Task<IResponse<List<GetRoyalMediaFormcsDto>>> GetAllForms();

        Task<IResponse<GetRequestTypeRoyalMediaDto>> CreateRequestType(CreateRequestTypeRoyalMediaDto dto, string lang);
        Task<IResponse<GetRequestTypeRoyalMediaDto>> UpdateRequestType(UpdateRequestTypeRoyalMediaDto dto, string lang);
        Task<IResponse<bool>> DeleteRequestType(int id);
        Task<IResponse<GetRequestTypeRoyalMediaDto>> GetRequestTypeById(int id, string lang);
        Task<IResponse<List<GetRequestTypeRoyalMediaDto>>> GetAllRequestTypes(string lang);
    }
}
