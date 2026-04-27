using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO.QandA;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MedicalConsultationFormController : BaseController
    {
        private readonly IMedicalConsultationFormBLL _medicalConsultationFormBLL;

        public MedicalConsultationFormController(IMedicalConsultationFormBLL medicalConsultationFormBLL)
        {
            _medicalConsultationFormBLL = medicalConsultationFormBLL;
        }

        /// <summary>
        /// Extract Bearer token from Authorization header
        /// </summary>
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

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            
            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _medicalConsultationFormBLL.GetAll(token, culture);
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

            var result = await _medicalConsultationFormBLL.GetById(id, token, culture);
            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMedicalConsultationFormDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _medicalConsultationFormBLL.Create(dto, token);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id, culture = culture }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalConsultationFormDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            
            if (id != dto.Id)
                return BadRequest("ID in URL does not match ID in request body");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var token = GetTokenFromHeader();
            if (string.IsNullOrEmpty(token))
                return Unauthorized(new { message = "Token is required" });

            var result = await _medicalConsultationFormBLL.Update(dto, token);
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

            var result = await _medicalConsultationFormBLL.Delete(id, token);
            if (!result.Success)
                return BadRequest(result);

            return NoContent();
        }
    }
}
