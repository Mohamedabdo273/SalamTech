using Microsoft.AspNetCore.Mvc;
using SalamTech.API.Models;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.ServicePhase2;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class NursingFormController : BaseController
    {
        private readonly INursingServiceBLL _nursingServiceBLL;
        private readonly IServicePhase2BLL _servicePhase2BLL;

        public NursingFormController(INursingServiceBLL nursingServiceBLL, IServicePhase2BLL servicePhase2BLL)
        {
            _nursingServiceBLL = nursingServiceBLL;
            _servicePhase2BLL = servicePhase2BLL;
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

        [HttpGet("GetAllServices")]
        public async Task<IActionResult> GetAllServices([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var result = await _servicePhase2BLL.GetAll(culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllForUser")]
        public async Task<IActionResult> GetAll([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _nursingServiceBLL.GetAll(token, culture);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAllForCS")]
        public async Task<IActionResult> GetAllWithoutUser([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var result = await _nursingServiceBLL.GetAllWithoutUser(culture);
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

            var result = await _nursingServiceBLL.GetById(id, token, culture);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateNursingFormRequestDto request, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!request.TryToDomain(out var dto, out var error))
                return BadRequest(new { message = error });

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _nursingServiceBLL.Create(dto, token, culture);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id, culture = culture }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateNursingFormRequestDto request, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!request.TryToDomain(out var createDto, out var error))
                return BadRequest(new { message = error });

            var dto = new UpdateNursingServiceDto
            {
                Id = id,
                FullName = createDto.FullName,
                MobailPhone = createDto.MobailPhone,
                BuildingNumber = createDto.BuildingNumber,
                Street = createDto.Street,
                Floor = createDto.Floor,
                Apartment = createDto.Apartment,
                CityId = createDto.CityId,
                AreaId = createDto.AreaId,
                FromDay = createDto.FromDay,
                ToDay = createDto.ToDay,
                FromHour = createDto.FromHour,
                ToHour = createDto.ToHour,
                GenderId = createDto.GenderId,
                ServiceId = createDto.ServiceId,
                Service = createDto.Service,
                SpecialRequiremets = createDto.SpecialRequiremets
            };

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _nursingServiceBLL.Update(dto, token, culture);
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

            var result = await _nursingServiceBLL.Delete(id, token);
            if (!result.Success)
                return BadRequest(result);

            return NoContent();
        }
    }
}