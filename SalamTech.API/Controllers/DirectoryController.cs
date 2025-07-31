
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.Ads;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DirectoryController : BaseController
    {

        public readonly ILookUpBLL _lookUpBLL;
        public readonly IHealthEntityBLL _healthEntityBLL;

        public DirectoryController(ILookUpBLL lookUp, IHealthEntityBLL healthEntityBLL)
        {

            _lookUpBLL = lookUp;
            _healthEntityBLL = healthEntityBLL;


        }


        [Route("[action]")]
        [HttpGet]
        [ProducesResponseType(typeof(ProblemDetails), (int)System.Net.HttpStatusCode.Unauthorized)]
        public async Task<ActionResult<GetLabDashboardDto>> GetLabDashboard(DateTime? dateFrom = null, DateTime? dateTo = null)
        {
            // استخرج userId من التوكن
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            if (dateTo == null)
                dateTo = DateTime.Now.Date;

            if (dateFrom == null)
                dateFrom = DateTime.Now.Date;

            var response = await _healthEntityBLL.GetLabDashboard(int.Parse(userId), lang, dateFrom.Value, dateTo.Value);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return Unauthorized(new { message = "Unauthorized", messageCode = 401, success = false, Data = "" });
            }
        }



        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetBranchAppointments(
           string patientName = null,
           DateTime? dateFrom = null,
           DateTime? dateTo = null)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _healthEntityBLL.GetBranchAppointments(int.Parse(userId), lang, patientName, dateFrom, dateTo);

            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response.Message);
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> ChangeAppointmentStatus(StatusDto appointmentStatusDto)
        {


            var response = await _healthEntityBLL.ChangeAppointmentStatus(appointmentStatusDto);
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
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CancelAppointment(CancelAppointment cancelAppointmentDto)
        {

            var response = await _healthEntityBLL.CancelAppointmentAsync(cancelAppointmentDto);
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
                return Unauthorized(
                  new BaseResponse()
                  {

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetBranches()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _healthEntityBLL.GetBranches(int.Parse(userId), lang);

            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response.Message);
        }
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetBranchDetails(int branchId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _healthEntityBLL.GetBranchDetails(branchId, lang);

            if (response.Success)
            {
                return Ok(response);
            }
            return NotFound(response.Message);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> AddLabService(AddLabServiceDto service)
        {
            var response = await _healthEntityBLL.AddLabService(service);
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
                return Unauthorized(
                  new BaseResponse()
                  {
                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateLabService([FromBody] UpdateLabServiceDto service)
        {
            var response = await _healthEntityBLL.UpdateLabService(service);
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
                return Unauthorized(new BaseResponse()
                {
                    MessageCode = StatusCodes.Status404NotFound,
                });
            }
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<OperationStatues>> DeleteLabService(int labId, int serviceId)
        {
            var response = await _healthEntityBLL.DeleteLabService(labId, serviceId);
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
                return Unauthorized(new BaseResponse()
                {
                    MessageCode = StatusCodes.Status404NotFound,
                });
            }
        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateLabAvailability([FromBody] CreateLabAvailabilityDto createLabAvailabilityDto)
        {
            var response = await _healthEntityBLL.CreateLabAvailability(createLabAvailabilityDto);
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
                return Unauthorized(new BaseResponse()
                {
                    MessageCode = StatusCodes.Status404NotFound,
                });
            }
        }
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> EditLabAvailability(EditLabAvailabilityDto editLabAvailabilityDto)
        {
            var response = await _healthEntityBLL.EditLabAvailability(editLabAvailabilityDto);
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
                return Unauthorized(
                  new BaseResponse()
                  {
                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<OperationStatues>> DeleteLabAvailability(int id)
        {
            var response = await _healthEntityBLL.DeleteLabAvailability(id);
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
                return Unauthorized(
                  new BaseResponse()
                  {
                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }
        }









    }


}
