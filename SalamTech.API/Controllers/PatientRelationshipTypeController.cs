using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO.Patient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class PatientRelationshipTypeController : BaseController
    {
        private readonly IPatientRelationshipTypeBLL _patientRelationshipTypeBLL;

        public PatientRelationshipTypeController(IPatientRelationshipTypeBLL patientRelationshipTypeBLL)
        {
            _patientRelationshipTypeBLL = patientRelationshipTypeBLL;
        }

        [HttpGet("GetAllPatientRelationshipType")]
        public async Task<IActionResult> GetAll([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            var result = await _patientRelationshipTypeBLL.GetAll(culture);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            var result = await _patientRelationshipTypeBLL.GetById(id, culture);
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePatientRelationshipTypeDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _patientRelationshipTypeBLL.Create(dto);
            if (!result.Success)
                return BadRequest(result);

            return CreatedAtAction(nameof(GetById), new { id = result.Data.Id, culture = culture }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePatientRelationshipTypeDto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            if (id != dto.Id)
                return BadRequest("ID in the URL does not match ID in the request body");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _patientRelationshipTypeBLL.Update(dto);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            var result = await _patientRelationshipTypeBLL.Delete(id);
            if (!result.Success)
                return BadRequest(result);

            return NoContent();
        }
    }
}
