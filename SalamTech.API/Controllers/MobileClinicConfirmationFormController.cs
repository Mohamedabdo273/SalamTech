using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MobileClinicConfirmationFormController : BaseController
    {
        private readonly IMobileClinicConfirmationFormBLL _mobileClinicConfirmationFormBLL;

        public MobileClinicConfirmationFormController(IMobileClinicConfirmationFormBLL mobileClinicConfirmationFormBLL)
        {
            _mobileClinicConfirmationFormBLL = mobileClinicConfirmationFormBLL;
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

            var result = await _mobileClinicConfirmationFormBLL.GetAll(token, culture);
            if (!result.Success)
                return BadRequest(result);

            var data = result.Data?.Select(x => new
            {
                x.Id,
                x.UserId,
                x.UserName,
                x.MobileClinicFormId,
                x.DoctorName,
                x.GenderName,
                x.SpecialityName,
                x.SeniorityLevelName,
                x.ConsultationFees,
                x.ExtraMedicationAndEquipmentFees,
                x.EstimatedArrivalAt,
                x.EstimatedArrivalText,
                x.TotalAmount,
                x.Currency,
                x.PayNowUrl,
                x.IsPaid,
                x.IsShow,
                x.PaymentStatus,
                x.CreatedDate
            }).ToList();

            return Ok(new
            {
                result.Message,
                result.MessageCode,
                Data = data,
                result.Success
            });
        }

        [HttpGet("GetAllForCS")]
        public async Task<IActionResult> GetAllWithoutUser([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var result = await _mobileClinicConfirmationFormBLL.GetAllWithoutUser(culture);
            if (!result.Success)
                return BadRequest(result);

            var data = result.Data?.Select(x => new
            {
                x.Id,
                x.UserId,
                x.UserName,
                x.MobileClinicFormId,
                x.DoctorName,
                x.GenderName,
                x.SpecialityName,
                x.SeniorityLevelName,
                x.ConsultationFees,
                x.ExtraMedicationAndEquipmentFees,
                x.EstimatedArrivalAt,
                x.EstimatedArrivalText,
                x.TotalAmount,
                x.Currency,
                x.PayNowUrl,
                x.IsPaid,
                x.IsShow,
                x.PaymentStatus,
                x.CreatedDate
            }).ToList();

            return Ok(new
            {
                result.Message,
                result.MessageCode,
                Data = data,
                result.Success
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _mobileClinicConfirmationFormBLL.GetById(id, token, culture);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MobileClinicConfirmationFormDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _mobileClinicConfirmationFormBLL.Create(dto, null, culture);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id, culture }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] MobileClinicConfirmationFormDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (id != dto.Id)
                return BadRequest("ID in URL does not match ID in request body");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _mobileClinicConfirmationFormBLL.Update(dto, token, culture);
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

            var result = await _mobileClinicConfirmationFormBLL.Delete(id, token);
            if (!result.Success)
                return BadRequest(result);

            return NoContent();
        }
    }
}
