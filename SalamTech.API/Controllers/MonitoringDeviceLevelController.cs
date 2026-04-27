using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    //[Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MonitoringDeviceLevelController : ControllerBase
    {
        private readonly IMonitoringDeviceLevelBLL _bll;
        private readonly IMapper _mapper;

        public MonitoringDeviceLevelController(IMonitoringDeviceLevelBLL bll, IMapper mapper)
        {
            _bll = bll;
            _mapper = mapper;
        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetMonitoringDeviceLevelDto>>>> GetAll([FromRoute] string culture)
        {
            var result = await _bll.GetAll(culture);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]/{id}")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<GetMonitoringDeviceLevelDto>>> GetById(int id, [FromRoute] string culture)
        {
            var result = await _bll.GetById(id, culture);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<IResponse<GetMonitoringDeviceLevelDto>>> Create([FromForm] CreateMonitoringDeviceLevelDto createDto)
        {
            var result = await _bll.Create(createDto);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]/{id}")]
        [HttpPut]
        public async Task<ActionResult<IResponse<GetMonitoringDeviceLevelDto>>> Update(int id, [FromForm] CreateMonitoringDeviceLevelDto updateDto)
        {
            var result = await _bll.Update(id, updateDto);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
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
            else
            {
                return BadRequest(result);
            }
        }
    }
}
