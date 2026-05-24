using System.Threading.Tasks;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    public interface IZohoOffersService
    {
        Task<ZohoOffersPushResultDto> PushAllServiceNamesToOffersAsync(int Skip, int Take);
        Task<ZohoOffersRecordsPushResultDto> PushAllHealthEntityOffersAsync(int Skip, int Take);
        Task<string> RefreshAccessTokenAsync();
    }
}
