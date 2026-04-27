using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class MonitoringDeviceRequestController : BaseController
    {
        private readonly IMonitoringDeviceRequestBLL _bll;
        private readonly IMapper _mapper;

        public MonitoringDeviceRequestController(IMonitoringDeviceRequestBLL bll, IMapper mapper)
        {
            _bll = bll;
            _mapper = mapper;
        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetMonitoringDeviceRequestDto>>>> GetAll([FromRoute] string culture)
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
        public async Task<ActionResult<IResponse<GetMonitoringDeviceRequestDto>>> GetById(int id, [FromRoute] string culture)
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

        [Route("[action]/{monitoringDeviceId}")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetMonitoringDeviceRequestDto>>>> GetByMonitoringDeviceId(int monitoringDeviceId, [FromRoute] string culture)
        {
            var result = await _bll.GetByMonitoringDeviceId(monitoringDeviceId, culture);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [Route("[action]/{levelId}")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IResponse<List<GetMonitoringDeviceDto>>>> GetMonitoringDevicesByLevelId(int levelId, [FromRoute] string culture)
        {
            var result = await _bll.GetMonitoringDevicesByLevelId(levelId, culture);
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
        public async Task<ActionResult<IResponse<GetMonitoringDeviceRequestDto>>> Create([FromBody] CreateMonitoringDeviceRequestDto createDto)
        {
            var userIdString = GetUserIdFromToken();
            if (userIdString == null || !int.TryParse(userIdString, out int userId))
            {
                return BadRequest(new Response<GetMonitoringDeviceRequestDto> 
                { 
                    Success = false, 
                    Message = "Invalid or missing user ID in token" 
                });
            }

            var result = await _bll.Create(createDto, userId);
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
        public async Task<ActionResult<IResponse<GetMonitoringDeviceRequestDto>>> Update(int id, [FromBody] CreateMonitoringDeviceRequestDto updateDto)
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
