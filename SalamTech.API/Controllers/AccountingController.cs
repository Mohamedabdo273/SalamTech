using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Accounting;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class AccountingController : BaseController
    {
        private readonly IAccountingBLL _accountingBLL;

        public AccountingController(IAccountingBLL accountingBLL)
        {
            _accountingBLL = accountingBLL;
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

        private ActionResult ToResult<T>(SalamTech.BLL.BaseReponse.IResponse<T> response)
        {
            if (response.Success)
                return Ok(response);
            if (response.MessageCode == 403 || response.MessageCode == 404)
                return StatusCode(response.MessageCode, response);
            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateExpense([FromBody] CreateExpenseDto dto)
        {
            var response = await _accountingBLL.CreateExpenseAsync(dto, GetUserId(), GetLang());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetExpenseDto>> GetExpenses(int healthEntityId)
        {
            var response = await _accountingBLL.GetExpensesAsync(healthEntityId, GetLang());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        // ── إذن استلام نقدية (سند قبض) ───────────────────────────────
        /// <summary>Record money received by the clinic (voucher number, date, item, amount). Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetCashReceiptDto>> CreateCashReceipt([FromBody] CreateCashReceiptDto dto)
        {
            return ToResult(await _accountingBLL.CreateCashReceiptAsync(dto, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetCashReceiptDto>>> GetCashReceipts([FromQuery] GetCashReceiptsRequestDto request)
        {
            return ToResult(await _accountingBLL.GetCashReceiptsAsync(request, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> DeleteCashReceipt([FromBody] SalamTech.DTO.Inventory.InventoryIdDto dto)
        {
            return ToResult(await _accountingBLL.DeleteCashReceiptAsync(dto.Id, GetUserId(), GetLang()));
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetFinancialSummaryDto>> GetFinancialSummary([FromQuery] GetFinancialSummaryRequestDto request)
        {
            var response = await _accountingBLL.GetFinancialSummaryAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
