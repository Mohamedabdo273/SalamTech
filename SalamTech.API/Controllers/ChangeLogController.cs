
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Ads;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ChangeLogController : BaseController
    {

        public readonly IChangeLogBLL _changeLogBLL;

        public ChangeLogController(IChangeLogBLL changeLogBLL)
        {

            _changeLogBLL = changeLogBLL;

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetChangeTypeDto>> GetALllChangedLog(int StatusID)
        {

            var response = await _changeLogBLL.GetAllChanges(StatusID);

            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetChangeTypeDto>> CreateChangeLog(CreateChangeTypeDto createChangeTypeDto)
        {

            var response = await _changeLogBLL.Create(createChangeTypeDto);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetChangeTypeDto>> UpdateChangeLog( UpdateChangeTypeDto updateChangeTypeDto)
        {

            var response = await _changeLogBLL.Update(updateChangeTypeDto);
            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetChangeLog_DetailsDto>> GetAllChangesByID(int ChangeLogID)
        {

            var response = await _changeLogBLL.GetAllChangesByID(ChangeLogID);

            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetChangeTypeDto>> GetAllChangesByDoctorID(int DoctorID,int StatusID)
        {

            var response = await  _changeLogBLL.GetAllChangesByDoctorID(DoctorID, StatusID);

            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }
        [Route("[action]")]
        [HttpGet]
        public async Task< ActionResult<GetDoctorDto>> GetDoctorsWithNotifications([FromQuery]LogSearchInput logSearchInput)
        {

            var response = await _changeLogBLL.GetDoctorsWithNotifications(logSearchInput);

            if (response != null)
            {
                if (response.Success)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }


            }
            else
            {
                return BadRequest(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status204NoContent,
                  });
            }

        }
    }
}
