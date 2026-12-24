using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.ServicePrice;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// ERP price list (لائحة أسعار الكشوفات والتدخلات الجراحية). Text is returned in the route culture: api/ar/... or api/en/...
    /// </summary>
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ServicePriceController : BaseController
    {
        private readonly IServicePriceBLL _servicePriceBLL;

        public ServicePriceController(IServicePriceBLL servicePriceBLL)
        {
            _servicePriceBLL = servicePriceBLL;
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

        /// <summary>Price list for a clinic with category tabs and search. Owner or clinic employee.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetServicePriceListDto>> GetPriceList([FromQuery] GetServicePriceListRequestDto request)
        {
            var response = await _servicePriceBLL.GetPriceListAsync(request, GetUserId(), GetLang());
            return ToResult(response);
        }

        /// <summary>One entry in both languages for the edit form. Owner only.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetServicePriceForEditDto>> GetForEdit(int id)
        {
            var response = await _servicePriceBLL.GetForEditAsync(id, GetUserId(), GetLang());
            return ToResult(response);
        }

        /// <summary>Add a service / procedure price. Returns the new id. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] CreateServicePriceDto dto)
        {
            var response = await _servicePriceBLL.CreateAsync(dto, GetUserId(), GetLang());
            return ToResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> Update([FromBody] UpdateServicePriceDto dto)
        {
            var response = await _servicePriceBLL.UpdateAsync(dto, GetUserId(), GetLang());
            return ToResult(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> Delete([FromBody] DeleteServicePriceDto dto)
        {
            var response = await _servicePriceBLL.DeleteAsync(dto, GetUserId(), GetLang());
            return ToResult(response);
        }
    }
}
