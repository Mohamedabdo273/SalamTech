using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorServiceCSController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorBLL"></param>
        public DoctorServiceCSController(IDoctorBLL doctorBLL)
        {

            _doctorBLL = doctorBLL;

        }

        /// <summary>
        /// Get  doctor service schedual by serviceId By Cs
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByServiceIdByCS(int doctorId , int serviceId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
           // var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByServiceByCS( doctorId,serviceId, lang);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {

                return BadRequest(response);
            }



        }


        /// <summary>
        /// Get  doctor service schedual by dayId By CS
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorServiceSchedualByServiceDayIdByCS(int doctorId, [FromQuery] DayInputDto dayInputDto, int serviceId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
           // var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByServiceDayIdByCS(doctorId, dayInputDto.DayId, serviceId, lang);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {

                return BadRequest(response);
            }


        }



        /// <summary>
        /// create doctor Service schedual By medical service id
        /// </summary>
        /// <param name=" createHealthEntityDoctorWorkingSchedualDtoByCS"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorServiceSchedualByServiceId([FromBody] CreateHealthEntityDoctorWorkingSchedualDtoByCS  createHealthEntityDoctorWorkingSchedualDtoByCS)
        {
            var response = await _doctorBLL.CreateDoctorServicesWorkingSchedualByCS(createHealthEntityDoctorWorkingSchedualDtoByCS, createHealthEntityDoctorWorkingSchedualDtoByCS.MedicalExaminationTypeId);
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }



        }


    }
}
