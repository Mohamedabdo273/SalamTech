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
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        
        public readonly ICityBLL _cityBLL;
        private readonly IMapper _mapper;
        public CityController(ICityBLL cityBLL, IMapper mapper)
        {
            
            _cityBLL = cityBLL;
            _mapper = mapper;
        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetCityDto>> GetCities([FromQuery]CityInputDto cityInputDto)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var cities =  await _cityBLL.GetCityByCountryId(cityInputDto.CountryId,lang);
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
        public async Task<ActionResult<GetCityDto>> CreateCity([FromBody] CreateCityDto cityDto)
        {


            var cities = await  _cityBLL.Create(cityDto);
            if (cities != null )
            {
                if (cities.Success)
                {
                    return Ok(cities );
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
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetCityDto>> EditCity([FromBody] UpdateCityDto cityDto)
        {


            var cities = await _cityBLL.Update(cityDto);
            if (cities != null)
            {
                if (cities.Success)
                {
                    return Ok( cities );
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
        /// Set All cities data For (Admin panel)
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetAllCitiesDto>> GetAllCities()
        {

            var response = await _cityBLL.GetAllCities();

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
        ///Get city data by city Id For (Admin panel)
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAllCitiesDto>> GetCityById([FromQuery] GetCityInputDto cityInputDto)
        {

        
            var response = await _cityBLL.GetCityById(cityInputDto);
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
        /// GetAllCitiesPagedList
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAllCitiesDto>> GetAllCitiesPagedList([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {
            
            var response = await _cityBLL.GetAllCitiesPagedList(pagedResultRequestDto);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }
    }
}
