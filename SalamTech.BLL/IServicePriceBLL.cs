using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.ServicePrice;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IServicePriceBLL
    {
        Task<IResponse<GetServicePriceListDto>> GetPriceListAsync(GetServicePriceListRequestDto request, int userId, string lang);
        Task<IResponse<GetServicePriceForEditDto>> GetForEditAsync(int id, int userId, string lang);
        Task<IResponse<int>> CreateAsync(CreateServicePriceDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> UpdateAsync(UpdateServicePriceDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> DeleteAsync(DeleteServicePriceDto dto, int userId, string lang);
    }
}
