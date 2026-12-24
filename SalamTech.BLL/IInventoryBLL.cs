using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Inventory;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IInventoryBLL
    {
        // Lookups & overview
        IResponse<GetInventoryLookupsDto> GetLookups(string lang);
        Task<IResponse<GetInventoryOverviewDto>> GetOverviewAsync(int healthEntityId, int userId, string lang);

        // Stock
        Task<IResponse<GetStockBalanceDto>> GetStockBalanceAsync(GetStockBalanceRequestDto request, int userId, string lang);
        Task<IResponse<AdjustStockResultDto>> AdjustStockAsync(AdjustStockDto dto, int userId, string lang);
        Task<IResponse<List<GetDispensableItemDto>>> GetDispensableItemsAsync(int healthEntityId, int userId, string lang);
        Task<IResponse<DispenseToPatientResultDto>> DispenseToPatientAsync(DispenseToPatientDto dto, int userId, string lang);

        // Catalog
        Task<IResponse<List<CatalogItemDto>>> GetCatalogAsync(GetCatalogRequestDto request, int userId, string lang);
        Task<IResponse<int>> CreateInventoryItemAsync(CreateInventoryItemDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> UpdateInventoryItemAsync(UpdateInventoryItemDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> DeleteInventoryItemAsync(InventoryIdDto dto, int userId, string lang);

        // Suppliers
        Task<IResponse<List<SupplierDto>>> GetSuppliersAsync(int? healthEntityId, int userId, string lang);
        Task<IResponse<int>> CreateSupplierAsync(CreateSupplierDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> UpdateSupplierAsync(UpdateSupplierDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> DeleteSupplierAsync(InventoryIdDto dto, int userId, string lang);
        Task<IResponse<List<SupplierInvoiceDto>>> GetSupplierInvoicesAsync(GetSupplierInvoicesRequestDto request, int userId, string lang);
        Task<IResponse<SupplierPaymentResultDto>> CreateSupplierPaymentAsync(CreateSupplierPaymentDto dto, int userId, string lang);

        // Purchase orders
        Task<IResponse<List<PurchaseOrderDto>>> GetPurchaseOrdersAsync(GetPurchaseOrdersRequestDto request, int userId, string lang);
        Task<IResponse<CreatePurchaseOrderResultDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderDto dto, int userId, string lang);
        Task<IResponse<ReceivePurchaseOrderResultDto>> ReceivePurchaseOrderAsync(PurchaseOrderActionDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> CancelPurchaseOrderAsync(PurchaseOrderActionDto dto, int userId, string lang);

        // Goods receipts (إذن استلام)
        Task<IResponse<ReceivePurchaseOrderResultDto>> CreateGoodsReceiptAsync(CreateGoodsReceiptDto dto, int userId, string lang);
        Task<IResponse<List<GoodsReceiptDto>>> GetGoodsReceiptsAsync(GetGoodsReceiptsRequestDto request, int userId, string lang);

        // Reports
        Task<IResponse<ItemMovementsDto>> GetItemMovementsAsync(GetItemMovementsRequestDto request, int userId, string lang);
        Task<IResponse<SupplierStatementDto>> GetSupplierStatementAsync(GetSupplierStatementRequestDto request, int userId, string lang);
        Task<IResponse<List<ReorderSuggestionDto>>> GetReorderSuggestionsAsync(int healthEntityId, int userId, string lang);
    }
}
