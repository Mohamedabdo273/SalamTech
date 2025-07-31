using AutoMapper.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.AppVersion;
using SalamTech.DTO.Day;
using SalamTech.DTO.DoctorVacations;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.NationalVacations;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Status;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [AllowAnonymous]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorVacationController : BaseController
    {
        public readonly ILookUpBLL _lookUpBLL;
        public readonly IDoctorBLL _doctorBLL;

        public DoctorVacationController(ILookUpBLL lookUpBLL, IDoctorBLL doctorBLL)
        {
            _lookUpBLL = lookUpBLL;
            _doctorBLL = doctorBLL;
        }

        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]

        [HttpGet]
        public async Task<ActionResult<GetNationalVacationsDto>> GetNationalVacations()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _lookUpBLL.GetNationalVacations(lang);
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

        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<GetDoctorVacationsDto>> GetDoctorVacations(int ClinicID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _lookUpBLL.GetDoctorVacations(int.Parse(userId), ClinicID,lang);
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
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<GetDoctorVacationsDto>> GetDoctorVacationsCs(int DoctorId,int ClinicID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _lookUpBLL.GetDoctorVacationsCs(int.Parse(userId),DoctorId, ClinicID, lang);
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
        [Authorize]
        public async Task<ActionResult<GetDoctorVacationsDto>> CreateDoctorVacations([FromBody] CreateDoctorVacationsDto createDoctorVacationsDto)
        {

            var userId = GetUserIdFromToken();
            var account = await _lookUpBLL.CreateDoctorVacations(createDoctorVacationsDto, int.Parse(userId));
            if (account != null)
            {
                if (account.Success)
                {
                    return Ok(account);
                }
                else
                {
                    return BadRequest(account);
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
        [Authorize]
        public async Task<ActionResult<GetDoctorVacationsDto>> UpdateDoctorVacation([FromBody] UpdateDoctorVacationsDtto updateDoctorVacations)
        {

            var userId = GetUserIdFromToken();
            var acount = await _lookUpBLL.UpdatePatientAccount(updateDoctorVacations, int.Parse(userId));
            if (acount != null)
            {
                if (acount.Success)
                {
                    return Ok(acount);
                }
                else
                {
                    return BadRequest(acount);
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
        [Authorize]
        public async Task<ActionResult<OperationStatues>> DeleteDoctorVacations([FromQuery] DoctorVacationInputDto doctorVacationInputDto)
        {
            var userId = GetUserIdFromToken();
            var response = await _lookUpBLL.DeleteDoctorVacation(doctorVacationInputDto.DoctorVacationId,Convert.ToInt32(userId));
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
