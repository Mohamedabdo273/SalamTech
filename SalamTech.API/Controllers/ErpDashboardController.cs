using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.ErpDashboard;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// ERP doctor dashboard (لوحة الطبيب). Text is returned in the route culture: api/ar/... or api/en/...
    /// </summary>
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ErpDashboardController : BaseController
    {
        private readonly IErpDashboardBLL _erpDashboardBLL;

        public ErpDashboardController(IErpDashboardBLL erpDashboardBLL)
        {
            _erpDashboardBLL = erpDashboardBLL;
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

        /// <summary>Header, clinics with monthly revenue, stats cards, daily cash and weekly schedules.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetErpDashboardDto>> GetDashboard(int? healthEntityId)
        {
            var response = await _erpDashboardBLL.GetDashboardAsync(healthEntityId, GetUserId(), GetLang());
            return ToResult(response);
        }

        /// <summary>
        /// Branch switcher (تبديل فرع العيادة): all clinics the doctor is linked to, owned first.
        /// Pass the chosen branch as healthEntityId to every other ERP endpoint; non-owned branches return 403.
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<ErpBranchDto>>> GetBranches(int? healthEntityId)
        {
            var response = await _erpDashboardBLL.GetBranchesAsync(healthEntityId, GetUserId(), GetLang());
            return ToResult(response);
        }

        /// <summary>Medical supplies dispensed to patients (paged, newest first).</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetErpConsumptionLogDto>> GetConsumptionLog([FromQuery] GetErpConsumptionLogRequestDto request)
        {
            var response = await _erpDashboardBLL.GetConsumptionLogAsync(request, GetUserId(), GetLang());
            return ToResult(response);
        }
    }
}
