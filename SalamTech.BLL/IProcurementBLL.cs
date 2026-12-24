using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Inventory;
using SalamTech.DTO.Procurement;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IProcurementBLL
    {
        // Purchase requests (طلبات الشراء / RFQ)
        Task<IResponse<List<PurchaseRequestDto>>> GetPurchaseRequestsAsync(GetPurchaseRequestsRequestDto request, int userId, string lang);
        Task<IResponse<PurchaseRequestDto>> GetPurchaseRequestAsync(int purchaseRequestId, int userId, string lang);
        Task<IResponse<PurchaseRequestDto>> CreatePurchaseRequestAsync(CreatePurchaseRequestDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> ReviewPurchaseRequestAsync(ReviewPurchaseRequestDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> CancelPurchaseRequestAsync(PurchaseRequestActionDto dto, int userId, string lang);

        // Supplier quotations (عروض الأسعار)
        Task<IResponse<SupplierQuotationDto>> CreateSupplierQuotationAsync(CreateSupplierQuotationDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> DeleteSupplierQuotationAsync(InventoryIdDto dto, int userId, string lang);
        Task<IResponse<CreatePurchaseOrderResultDto>> AcceptQuotationAsync(AcceptQuotationDto dto, int userId, string lang);
    }
}
