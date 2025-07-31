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


    }
}
