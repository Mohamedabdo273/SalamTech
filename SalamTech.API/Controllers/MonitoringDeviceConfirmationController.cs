using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MonitoringDeviceConfirmationController : BaseController
    {
        private readonly IMonitoringDeviceConfirmationBLL _bll;

        public MonitoringDeviceConfirmationController(IMonitoringDeviceConfirmationBLL bll)
        {
            _bll = bll;
        }

        private string GetTokenFromHeader()
        {
            var authHeader = Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader))
                return null;

            var parts = authHeader.Split(' ');
            if (parts.Length == 2 && parts[0] == "Bearer")
                return parts[1];

            return null;
        }

        [HttpGet("GetAllForUser")]
        public async Task<IActionResult> GetAllForUser([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _bll.GetAll(token, culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetByUserId")]
        public async Task<IActionResult> GetByUserId([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _bll.GetByUserId(token, culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllForCS")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAllForCS([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var result = await _bll.GetAllForCS(culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetByMonitoringDeviceRequestId/{monitoringDeviceRequestId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByMonitoringDeviceRequestId(int monitoringDeviceRequestId, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var result = await _bll.GetByMonitoringDeviceRequestId(monitoringDeviceRequestId, culture);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _bll.GetById(id, token, culture);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MonitoringDeviceConfirmationDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _bll.Create(dto, token, culture);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id, culture }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MonitoringDeviceConfirmationDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (id != dto.Id)
                return BadRequest("ID in URL does not match ID in request body");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _bll.Update(dto, token, culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _bll.Delete(id, token);
            if (!result.Success)
                return BadRequest(result);

            return NoContent();
        }
    }
}
