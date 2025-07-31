using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO.SeniorityLevel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    
    [Route("api/{culture}/[controller]")]
    [ApiController]
 
    public class SeniorityLevelController : ControllerBase
    {

        public readonly ISeniorityLevelBLL _seniorityLevelBLL;
        private readonly IMapper _mapper;
        public SeniorityLevelController(ISeniorityLevelBLL seniorityLevelBLL, IMapper mapper)
        {

            _seniorityLevelBLL = seniorityLevelBLL;
            _mapper = mapper;
        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetSeniorityLevelDto>> GetSeniorityLevel()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var cities = await _seniorityLevelBLL.GetSeniorityLevel(lang);
            if (cities != null)
            {

                return Ok(cities);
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
        public async Task<ActionResult<GetSeniorityLevelDto>> CreateSeniorityLevel([FromBody] CreateSeniorityLevelDto seniorityLevelDto)
        {


            var cities = await _seniorityLevelBLL.Create(seniorityLevelDto);
            if (cities != null)
            {
                if (cities.Success)
                {
                    return Ok(cities);
                }
                else
                {
                    return BadRequest(cities);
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
        /// Get All SeniorityLevels data 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]

        public async Task<ActionResult<GetAllseniorityLevel>> GetAllSeniorityLevels()
        {

            var response = await _seniorityLevelBLL.GetAllSenioritLevel();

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
        /// GetSeniorityLevelbyId
        /// </summary>
        /// <returns></returns>

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetSeniorityLevel>> GetSeniorityLevelById(int Id)
        {
            var patient = await _seniorityLevelBLL.GetSeniorityLevelById(Id);
            if (patient != null)
            {
                if (patient.Success)
                {
                    return Ok(patient);
                }
                else
                {
                    return BadRequest(patient);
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
        public async Task<ActionResult<GetSeniorityLevelDto>> EditSeniorityLevel([FromBody] UpdateSeniorityLevelDto seniorityLevelDto)
        {


            var cities = await _seniorityLevelBLL.Update(seniorityLevelDto);
            if (cities != null)
            {
                if (cities.Success)
                {
                    return Ok(cities);
                }
                else
                {
                    return BadRequest(cities);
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
