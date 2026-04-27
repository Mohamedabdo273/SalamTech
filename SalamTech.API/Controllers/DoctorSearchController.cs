using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.DoctorSearchOutput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace SalamTech.API.Controllers
{

    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorSearchController : Controller
    {
        public readonly IDoctorSearchBLL _doctorSearchBLL;
        public DoctorSearchController(IDoctorSearchBLL doctorSearchBLL)
        {

            _doctorSearchBLL = doctorSearchBLL;

        }



        /// <param name="doctorSearchInput"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<IResponse<PagedResultDto<DoctorSearchOutputDto>>>> DoctorSearch(DoctorSearchInputDto doctorSearchInput)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var search = await _doctorSearchBLL.DoctorSearched(doctorSearchInput,lang);
            if (search != null)
            {
                if (search.Success)
                {
                    return Ok(search);
                }
                else
                {
                    return BadRequest(search);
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

     
        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<List<DoctorSearchOutputDto>>> DoctorSearch2(DoctorSearchInputDto doctorSearchInput)
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];
        //    var search = await _doctorSearchBLL.DoctorSearched2(doctorSearchInput, lang);
        //    if (search != null)
        //    {
        //        if (search.Success)
        //        {
        //            return Ok(search);
        //        }
        //        else
        //        {
        //            return BadRequest(search);
        //        }

        //    }
        //    else
        //    {
        //        return Unauthorized(
        //          new BaseResponse()
        //          {

        //              MessageCode = StatusCodes.Status404NotFound,
        //          });
        //    }

        //}

        [Route("[action]")]
        [HttpPost]

        public async Task<ActionResult<DoctorDetailsDto>> GetDoctorDetail (DoctorDetailInputDto doctorDetailInput )
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var search = await _doctorSearchBLL.GetDoctorDetails(doctorDetailInput, lang);
            if (search != null)
            {
                if (search.Success)
                {
                    return Ok(search);
                }
                else
                {
                    return BadRequest(search);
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

        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<DoctorDetailsDto>> GetDoctorSchedualSlots(int scheduleId, DateTime schedualDay)
        //{

        //    var search = await _doctorSearchBLL.GetDoctorScheduleSlots(scheduleId, schedualDay);
        //    if (search != null)
        //    {
        //        if (search.Success)
        //        {
        //            return Ok(search);
        //        }
        //        else
        //        {
        //            return BadRequest(search);
        //        }

        //    }
        //    else
        //    {
        //        return Unauthorized(
        //          new BaseResponse()
        //          {

        //              MessageCode = StatusCodes.Status404NotFound,
        //          });
        //    }

        //}

        /// <summary>
        /// Get Maximum Fees and Minimum Fees 
        /// </summary>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetFilteredFeesDto>> FilteredFees()
        {

            var search = await _doctorSearchBLL.FillterByFees();
            if (search != null)
            {
                if (search.Success)
                {
                    return Ok(search);
                }
                else
                {
                    return BadRequest(search);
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
        public async Task<ActionResult<IResponse<PagedResultDto<DoctorSearchOutputDto>>>> DoctorSearch3(DoctorSearchInputDto3 doctorSearchInput)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var search = await _doctorSearchBLL.DoctorSearched3(doctorSearchInput, lang);
            if (search != null)
            {
                if (search.Success)
                {
                    return Ok(search);
                }
                else
                {
                    return BadRequest(search);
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
