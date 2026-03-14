using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.CRM;
using SalamTech.DTO.Offers;

namespace SalamTech.BLL
{


    public interface IOffersBLL
    {
        Task<IResponse<List<ActiveOffersCountDTO>>> GetActiveOffers(string lang);
        Task<IResponse<List<ActiveOffersDTO>>> GetActiveOffersDetails(string lang,int OfferCategoryID);
        Task<IResponse<ActiveOffersDTO>> GetActiveOffersByOfferID(string lang, int OfferID);

        // ActiveOffers_Totals Methods
        Task<IResponse<GetActiveOffers_TotalsDto>> CreateActiveOffers_Totals(CreateActiveOffers_TotalsDto dto);
        Task<IResponse<GetActiveOffers_TotalsDto>> UpdateActiveOffers_Totals(UpdateActiveOffers_TotalsDto dto);
        Task<IResponse<GetActiveOffers_TotalsDto>> GetActiveOffers_TotalsById(int id);
        Task<IResponse<List<GetActiveOffers_TotalsDto>>> GetAllActiveOffers_Totals();
        Task<IResponse<bool>> DeleteActiveOffers_Totals(int id);
    }
}
