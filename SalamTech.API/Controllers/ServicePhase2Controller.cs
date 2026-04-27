using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.ServicePhase2;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ServicePhase2Controller : BaseController
    {
        private readonly IServicePhase2BLL _servicePhase2BLL;

        public ServicePhase2Controller(IServicePhase2BLL servicePhase2BLL)
        {
            _servicePhase2BLL = servicePhase2BLL;
        }

        [HttpGet]
        public async Task<ActionResult<IResponse<List<GetServicePhase2Dto>>>> GetAll([FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            var response = await _servicePhase2BLL.GetAll(culture);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IResponse<GetServicePhase2Dto>>> GetById(int id, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());
            var response = await _servicePhase2BLL.GetById(id, culture);
            if (!response.Success)
                return NotFound(response);
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<IResponse<GetServicePhase2Dto>>> Create([FromBody] CreateServicePhase2Dto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _servicePhase2BLL.Create(dto, culture);
            if (!response.Success)
                return BadRequest(response);

            return CreatedAtAction(nameof(GetById), new { id = response.Data.Id, culture }, response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<IResponse<GetServicePhase2Dto>>> Update(int id, [FromBody] UpdateServicePhase2Dto dto, [FromRoute] string culture)
        {
            base.setCulture(Request.Path.ToUriComponent());

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto.Id = id;
            var response = await _servicePhase2BLL.Update(dto, culture);
            if (!response.Success)
            {
                if (response.MessageCode == 404)
                    return NotFound(response);
                return BadRequest(response);
            }

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<IResponse<bool>>> Delete(int id)
        {
            var response = await _servicePhase2BLL.Delete(id);
            if (!response.Success)
            {
                if (response.MessageCode == 404)
                    return NotFound(response);
                return BadRequest(response);
            }

            return Ok(response);
        }
    }
}
