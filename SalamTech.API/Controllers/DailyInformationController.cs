using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    //[Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DailyInformationController : ControllerBase
    {
        private readonly IDailyInformationBLL _bll;

        public DailyInformationController(IDailyInformationBLL bll)
        {
            _bll = bll;
        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetDailyInformationDto>>>> GetAll([FromRoute] string culture)
        {
            var result = await _bll.GetAll(culture);
            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [Route("[action]/{id}")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<GetDailyInformationDto>>> GetById(int id, [FromRoute] string culture)
        {
            var result = await _bll.GetById(id, culture);
            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<GetDailyInformationDto>>> GetRotatingByMinute([FromRoute] string culture)
        {
            var result = await _bll.GetRotatingByMinute(culture);
            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<IResponse<GetDailyInformationDto>>> Create([FromBody] CreateDailyInformationDto createDto)
        {
            var result = await _bll.Create(createDto);
            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [Route("[action]/{id}")]
        [HttpPut]
        public async Task<ActionResult<IResponse<GetDailyInformationDto>>> Update(int id, [FromBody] CreateDailyInformationDto updateDto)
        {
            var result = await _bll.Update(id, updateDto);
            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }

        [Route("[action]/{id}")]
        [HttpDelete]
        public async Task<ActionResult<IResponse<bool>>> Delete(int id)
        {
            var result = await _bll.Delete(id);
            if (result.Success)
            {
                return Ok(result);
            }

            return BadRequest(result);
        }
    }
}
