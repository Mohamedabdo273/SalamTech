using AutoMapper;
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
{/// <summary>
/// Set culture ar Or en 
/// </summary>
   [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class SpecialistController : Controller
    {
        public readonly ISpecialistBLL _specialistBLL;
   
        public SpecialistController(ISpecialistBLL specialistBLL)
        {

            _specialistBLL = specialistBLL;
           
        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetSpecialistDto>>> GetSpecialist()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _specialistBLL.GetSpecialist(lang);
            if (specialist.Success )
            {
                
                return Ok(specialist);
            }
            else
            {
                return BadRequest(specialist);
                  
            }

        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetSpecialistDto>>> GetListOfSpecialist()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _specialistBLL.GetListOfSpecialist(lang);
            if (specialist.Success)
            {

                return Ok(specialist);
            }
            else
            {
                return BadRequest(specialist);

            }

        }
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetListOfSubSpecialistDto>>> GetListOfSubSpecialistList(int SpecialistId)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _specialistBLL.GetListOfSubSpecialist(SpecialistId, lang);
            if (specialist.Success)
            {

                return Ok(specialist);
            }
            else
            {
                return BadRequest(specialist);

            }

        }

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetSubSpecialistDto>>> GetSubSpecialistList()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _specialistBLL.GetSubSpecialist(lang);
            if (specialist.Success)
            {

                return Ok(specialist);
            }
            else
            {
                return BadRequest(specialist);

            }

        }


        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetSpecialistDto>> CreateSpecialist([FromBody] CreateSpecialistDto  specialistDto)
        {


            var specialist =await _specialistBLL.Create(specialistDto);
            if (specialist != null)
            {
                if (specialist.Success)
                {
                    return Ok( specialist );
                }
                else
                {
                    return BadRequest(specialist);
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
        public async Task<ActionResult<GetSpecialistDto>> EditSpecialist([FromBody] UpdateSpecialistDto specialistDto)
        {


            var specialist = await _specialistBLL.Update(specialistDto);
            if (specialist != null)
            {
                if (specialist.Success)
                {
                    return Ok( specialist );
                }
                else
                {
                    return BadRequest(specialist);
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
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetSpecialistDto>>> GetSubSpecialist(int specialListId,int? UsertypeID)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var specialist = await _specialistBLL.GetSubSpecialistBySpecial(specialListId,UsertypeID ,lang);
            if (specialist != null)
            {
               
                return Ok(specialist);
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
        public async Task<ActionResult<GetSpecialistDto>> CreateSubSpecialist([FromBody] CreateSpecialistDto specialistDto)
        {


            var specialist = await _specialistBLL.CreateSubSpecialist(specialistDto);
            if (specialist != null)
            {
                if (specialist.Success)
                {
                    return Ok( specialist );
                }
                else
                {
                    return BadRequest(specialist);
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
        public async Task<ActionResult<GetSpecialistDto>> EditSubSpecialist([FromBody] UpdateSpecialistDto specialistDto)
        {


            var specialist = await _specialistBLL.UpdateSubSpecialist(specialistDto);
            if (specialist != null)
            {
                if (specialist.Success)
                {
                    return Ok( specialist );
                }
                else
                {
                    return BadRequest(specialist);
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
        /// GetAllSpecialistsPagedList 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetAllAreaDto>> GetAllSpecialistsPagedList([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {

            var response = await _specialistBLL.GetAllSpecialistsPagedList(pagedResultRequestDto);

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
        /// GetAllSubSpecialistsPagedList 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetSpecialist>> GetAllSubSpecialistsPagedList([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {

            var response = await _specialistBLL.GetAllSubSpecialistsPagedList(pagedResultRequestDto);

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
        /// GetSpecialistbyId
        /// </summary>
        /// <returns></returns>

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetSpecialist>> GetSpecialistById(int Id)
        {
            var response = await _specialistBLL.GetSpecialistById(Id);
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
        [AllowAnonymous]
        public async Task<ActionResult<List<GetSpecialistDto>>> GetTop10Specialist()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _specialistBLL.GetTop10Specialist(lang);
            if (specialist.Success)
            {

                return Ok(specialist);
            }
            else
            {
                return BadRequest(specialist);

            }

        }

    }
}
