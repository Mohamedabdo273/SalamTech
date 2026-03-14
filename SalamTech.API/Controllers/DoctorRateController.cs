using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.DoctorRate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [AllowAnonymous]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorRateController : BaseController
    {

        public readonly IDoctorRateBLL _doctorRateBLL;
        private readonly IMapper _mapper;
        public DoctorRateController(IDoctorRateBLL doctorRateBLL, IMapper mapper)
        {

            _doctorRateBLL = doctorRateBLL;
            _mapper = mapper;
        }
        /// <summary>
        /// </summary>
        /// <param name="createDoctorRateDto"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorRate([FromBody] CreateDoctorRateDto createDoctorRateDto)
        {

            var PatientId = GetUserIdFromToken();
            var doctorRate = await _doctorRateBLL.CreateDoctorRate(createDoctorRateDto, int.Parse(PatientId));
            if (doctorRate != null)
            {
                if (doctorRate.Success)
                {
                    return Ok(doctorRate);
                }
                else
                {
                    return BadRequest(doctorRate);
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
     

        /// <summary>
        /// GetDoctorRateByDoctorId
        /// </summary>
        /// <param name="doctorRatePagedList"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorRateDto>> GetDoctorRateByDoctorIdPagedList([FromQuery] DoctorRatePagedList doctorRatePagedList)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response =await _doctorRateBLL.GetDoctorRateByDoctorIdPagedList(doctorRatePagedList,lang);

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
        /// Only  StatueId  that can be update 
        /// </summary>
        /// <param name="updateDoctorRateDto"></param>
        /// <returns></returns>
         
        /// <summary>
        /// GetAllDoctorRateByDoctorIdPagedList(byCS)
        /// </summary>
        /// <param name="doctorRatePagedList"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorRateDto>> GetAllDoctorRateByDoctorIdPagedList([FromQuery] DoctorRatePagedList doctorRatePagedList)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorRateBLL.GetAllDoctorRateByDoctorIdPagedList(doctorRatePagedList,lang);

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
        /// GetAllDoctorRateByDoctorIdPagedList(byCS)
        /// </summary>
        /// <param name="doctorRatePagedList"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorRateDto>> GetAllDoctorRateByDoctorIdPagedListCS([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorRateBLL.GetAllDoctorRateByDoctorIdPagedListCs(pagedResultRequestDto, lang);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }



        [AllowAnonymous]
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> GetDoctorReviews(int doctorId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorRateBLL.GetDoctorReviews(doctorId, lang);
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
