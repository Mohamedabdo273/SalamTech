using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MobileClinicFormController : BaseController
    {
        private readonly IMobileClinicFormBLL _mobileClinicFormBLL;

        public MobileClinicFormController(IMobileClinicFormBLL mobileClinicFormBLL)
        {
            _mobileClinicFormBLL = mobileClinicFormBLL;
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
        public async Task<IActionResult> GetAll([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _mobileClinicFormBLL.GetAll(token, culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllForCS")]
        public async Task<IActionResult> GetAllWithoutUser([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var result = await _mobileClinicFormBLL.GetAllWithoutUser(culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _mobileClinicFormBLL.GetById(id, token, culture);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMobileClinicFormDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _mobileClinicFormBLL.Create(dto, token, culture);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id, culture = culture }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMobileClinicFormDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (id != dto.Id)
                return BadRequest("ID in URL does not match ID in request body");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _mobileClinicFormBLL.Update(dto, token, culture);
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

            var result = await _mobileClinicFormBLL.Delete(id, token);
            if (!result.Success)
                return BadRequest(result);

            return NoContent();
        }
    }
}