using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Inventory;
using SalamTech.DTO.Procurement;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// ERP purchasing cycle (دورة المشتريات): طلب شراء → اعتماد → طلب عرض سعر (RFQ) → عروض أسعار → قبول عرض وإصدار أمر الشراء.
    /// Receiving goods is InventoryController/CreateGoodsReceipt. Text is returned in the route culture.
    /// </summary>
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ProcurementController : BaseController
    {
        private readonly IProcurementBLL _procurementBLL;

        public ProcurementController(IProcurementBLL procurementBLL)
        {
            _procurementBLL = procurementBLL;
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

        // ── Purchase requests (طلبات الشراء / RFQ) ────────────────────
        /// <summary>Requests of the user's clinics with their items, quotations and the issued order.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<PurchaseRequestDto>>> GetPurchaseRequests([FromQuery] GetPurchaseRequestsRequestDto request)
        {
            return ToResult(await _procurementBLL.GetPurchaseRequestsAsync(request, GetUserId(), GetLang()));
        }

        /// <summary>One request — also the printable RFQ (clinic, date, items, quantities).</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<PurchaseRequestDto>> GetPurchaseRequest(int purchaseRequestId)
        {
            return ToResult(await _procurementBLL.GetPurchaseRequestAsync(purchaseRequestId, GetUserId(), GetLang()));
        }

        /// <summary>Raise a purchase request for a clinic. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<PurchaseRequestDto>> CreatePurchaseRequest([FromBody] CreatePurchaseRequestDto dto)
        {
            return ToResult(await _procurementBLL.CreatePurchaseRequestAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>اعتماد / رفض الطلب (request confirmation). Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> ReviewPurchaseRequest([FromBody] ReviewPurchaseRequestDto dto)
        {
            return ToResult(await _procurementBLL.ReviewPurchaseRequestAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CancelPurchaseRequest([FromBody] PurchaseRequestActionDto dto)
        {
            return ToResult(await _procurementBLL.CancelPurchaseRequestAsync(dto, GetUserId(), GetLang()));
        }

        // ── Supplier quotations (عروض الأسعار) ────────────────────────
        /// <summary>Record a supplier's prices for an approved request. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<SupplierQuotationDto>> CreateSupplierQuotation([FromBody] CreateSupplierQuotationDto dto)
        {
            return ToResult(await _procurementBLL.CreateSupplierQuotationAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> DeleteSupplierQuotation([FromBody] InventoryIdDto dto)
        {
            return ToResult(await _procurementBLL.DeleteSupplierQuotationAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>Accept a quotation: issues the purchase order at the quoted prices. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<CreatePurchaseOrderResultDto>> AcceptQuotation([FromBody] AcceptQuotationDto dto)
        {
            return ToResult(await _procurementBLL.AcceptQuotationAsync(dto, GetUserId(), GetLang()));
        }
    }
}
