
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]

    public class DoctorAccountController : Controller
    {

        public readonly IDoctorAccountBLL _DoctorAccountBLL;

        public DoctorAccountController(IDoctorAccountBLL DoctorAccountBLL)
        {

            _DoctorAccountBLL = DoctorAccountBLL;

        }

        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
       

        public async Task<ActionResult<PackageDTO>> GetClinicPackage(int ClinicID,int Month,int Year)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _DoctorAccountBLL.GetClinicPackage(ClinicID, Month,Year,lang);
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


        public async Task<ActionResult<OperationStatues>> PayClinicPackage(int ClinicID, int Month, int Year)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _DoctorAccountBLL.PayClinicPackage(ClinicID, Month, Year);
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
       

        public async Task<ActionResult<PackageDTO>> AddClinicPackage(int ClinicID, int PackageID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _DoctorAccountBLL.AddClinicPackage(ClinicID, PackageID);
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
       

        public async Task<ActionResult <List<GetPackageDTO>>> getPackagesBySpecAndArea( int SpecID, int AreaID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _DoctorAccountBLL.getPackagesBySpecAndArea(SpecID, AreaID, lang);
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
        public async Task<ActionResult<List<GetPackageDTO>>> getOtherPackagesByClinicID(int ClinicID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _DoctorAccountBLL.getOtherPackagesByClinicID(ClinicID, lang);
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
