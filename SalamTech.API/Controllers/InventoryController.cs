using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Inventory;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// ERP inventory & suppliers (المخزون والموردين). Text is returned in the route culture: api/ar/... or api/en/...
    /// </summary>
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class InventoryController : BaseController
    {
        private readonly IInventoryBLL _inventoryBLL;

        public InventoryController(IInventoryBLL inventoryBLL)
        {
            _inventoryBLL = inventoryBLL;
        }

        private int GetUserId()
        {
            var userIdStr = GetUserIdFromToken();
            return int.TryParse(userIdStr, out var uid) ? uid : 0;
        }

        private string GetLang()
        {
            return Request.Path.ToUriComponent().Split('/')[2] == "ar" ? "ar" : "en";
        }

        private ActionResult ToResult<T>(IResponse<T> response)
        {
            if (response.Success)
                return Ok(response);
            if (response.MessageCode == 403 || response.MessageCode == 404)
                return StatusCode(response.MessageCode, response);
            return BadRequest(response);
        }

        // ── Lookups & overview ───────────────────────────────────────
        /// <summary>Dropdown values: categories, payment methods, adjustment reasons, PO statuses, stock statuses.</summary>
        [Route("[action]")]
        [HttpGet]
        public ActionResult<GetInventoryLookupsDto> GetLookups()
        {
            return ToResult(_inventoryBLL.GetLookups(GetLang()));
        }

        /// <summary>Page cards + low-stock banner for the active clinic. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetInventoryOverviewDto>> GetOverview(int healthEntityId)
        {
            return ToResult(await _inventoryBLL.GetOverviewAsync(healthEntityId, GetUserId(), GetLang()));
        }

        // ── Stock (أرصدة المخزون بالفرع) ──────────────────────────────
        /// <summary>Stock of every catalog item at the clinic with status filter and search. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetStockBalanceDto>> GetStockBalance([FromQuery] GetStockBalanceRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetStockBalanceAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>جرد / تعديل (US-INV-6): set the counted quantity with a reason. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<AdjustStockResultDto>> AdjustStock([FromBody] AdjustStockDto dto)
        {
            return ToResult(await _inventoryBLL.AdjustStockAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>Items and balances for the "صرف مستلزم لمريض" dropdown. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDispensableItemDto>>> GetDispensableItems(int healthEntityId)
        {
            return ToResult(await _inventoryBLL.GetDispensableItemsAsync(healthEntityId, GetUserId(), GetLang()));
        }

        /// <summary>صرف مستلزم لمريض (US-INV-5): deducts stock and logs it against the patient. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DispenseToPatientResultDto>> DispenseToPatient([FromBody] DispenseToPatientDto dto)
        {
            return ToResult(await _inventoryBLL.DispenseToPatientAsync(dto, GetUserId(), GetLang()));
        }

        // ── Catalog (الكتالوج الموحد) ─────────────────────────────────
        /// <summary>The doctor's shared catalog with the balance at each clinic (US-INV-2).</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<CatalogItemDto>>> GetCatalog([FromQuery] GetCatalogRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetCatalogAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>Add an item to the catalog. Returns the new id.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<int>> CreateInventoryItem([FromBody] CreateInventoryItemDto dto)
        {
            return ToResult(await _inventoryBLL.CreateInventoryItemAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateInventoryItem([FromBody] UpdateInventoryItemDto dto)
        {
            return ToResult(await _inventoryBLL.UpdateInventoryItemAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> DeleteInventoryItem([FromBody] InventoryIdDto dto)
        {
            return ToResult(await _inventoryBLL.DeleteInventoryItemAsync(dto, GetUserId(), GetLang()));
        }

        // ── Suppliers (الموردون والمديونيات) ──────────────────────────
        /// <summary>The doctor's suppliers with invoiced / paid / remaining. healthEntityId scopes the totals to one clinic.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<SupplierDto>>> GetSuppliers(int? healthEntityId)
        {
            return ToResult(await _inventoryBLL.GetSuppliersAsync(healthEntityId, GetUserId(), GetLang()));
        }

        /// <summary>Register a supplier shared by all of the doctor's clinics (US-INV-1). Returns the new id.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<int>> CreateSupplier([FromBody] CreateSupplierDto dto)
        {
            return ToResult(await _inventoryBLL.CreateSupplierAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateSupplier([FromBody] UpdateSupplierDto dto)
        {
            return ToResult(await _inventoryBLL.UpdateSupplierAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> DeleteSupplier([FromBody] InventoryIdDto dto)
        {
            return ToResult(await _inventoryBLL.DeleteSupplierAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>A supplier's invoices with their payments.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<SupplierInvoiceDto>>> GetSupplierInvoices([FromQuery] GetSupplierInvoicesRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetSupplierInvoicesAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>سداد دفعة لمورد (US-INV-8): settles the clinic's oldest open invoices first. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<SupplierPaymentResultDto>> CreateSupplierPayment([FromBody] CreateSupplierPaymentDto dto)
        {
            return ToResult(await _inventoryBLL.CreateSupplierPaymentAsync(dto, GetUserId(), GetLang()));
        }

        // ── Purchase orders (أوامر الشراء والتوريد) ───────────────────
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<PurchaseOrderDto>>> GetPurchaseOrders([FromQuery] GetPurchaseOrdersRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetPurchaseOrdersAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>US-INV-3. Unit price defaults to the item's purchase price. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<CreatePurchaseOrderResultDto>> CreatePurchaseOrder([FromBody] CreatePurchaseOrderDto dto)
        {
            return ToResult(await _inventoryBLL.CreatePurchaseOrderAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>تأكيد استلام البضاعة (US-INV-4): adds stock and generates the supplier invoice. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<ReceivePurchaseOrderResultDto>> ReceivePurchaseOrder([FromBody] PurchaseOrderActionDto dto)
        {
            return ToResult(await _inventoryBLL.ReceivePurchaseOrderAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>Only pending orders can be cancelled. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CancelPurchaseOrder([FromBody] PurchaseOrderActionDto dto)
        {
            return ToResult(await _inventoryBLL.CancelPurchaseOrderAsync(dto, GetUserId(), GetLang()));
        }

        // ── Goods receipts (إذن استلام) ───────────────────────────────
        /// <summary>Full or partial receipt of an order's lines: adds stock and generates the invoice for the received value. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<ReceivePurchaseOrderResultDto>> CreateGoodsReceipt([FromBody] CreateGoodsReceiptDto dto)
        {
            return ToResult(await _inventoryBLL.CreateGoodsReceiptAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GoodsReceiptDto>>> GetGoodsReceipts([FromQuery] GetGoodsReceiptsRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetGoodsReceiptsAsync(request, GetUserId(), GetLang()));
        }

        // ── Reports ───────────────────────────────────────────────────
        /// <summary>كارت الصنف: in/out movements with running balance (when one item is selected). Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<ItemMovementsDto>> GetItemMovements([FromQuery] GetItemMovementsRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetItemMovementsAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>كشف حساب المورد: goods received, payments and running balance for a period.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<SupplierStatementDto>> GetSupplierStatement([FromQuery] GetSupplierStatementRequestDto request)
        {
            return ToResult(await _inventoryBLL.GetSupplierStatementAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>Items at or below حد الشراء with the suggested quantity to request. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<ReorderSuggestionDto>>> GetReorderSuggestions(int healthEntityId)
        {
            return ToResult(await _inventoryBLL.GetReorderSuggestionsAsync(healthEntityId, GetUserId(), GetLang()));
        }
    }
}
