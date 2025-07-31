
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.SubArea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]

    public class AreaController : BaseController
    {

        public readonly IAreaBLL _areaBLL;

        public AreaController(IAreaBLL areaBLL)
        {

            _areaBLL = areaBLL;

        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        /// <param name="cityId"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetAreaDto>> GetAreasByCityId(int cityId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            setCulture(Request.Path.ToUriComponent());
            var areaListDto = await _areaBLL.GetAreaByCityId(cityId, lang);
            if (areaListDto != null)
            {

                return Ok(areaListDto);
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
        public async Task<ActionResult<GetAreaDto>> CreateArea([FromBody] CreateAreaDto areaDto)
        {


            var area = await _areaBLL.Create(areaDto);
            if (area != null)
            {
                if (area.Success)
                {
                    return Ok(area);
                }
                else
                {
                    return BadRequest(area);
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
        public async Task<ActionResult<GetAreaDto>> EditArea([FromBody] UpdateAreaDto areaDto)
        {


            var area = await _areaBLL.Update(areaDto);
            if (area != null)
            {
                if (area.Success)
                {
                    return Ok(area);
                }
                else
                {
                    return BadRequest(area);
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
        /// Set All area data For (Admin panel)
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetAllAreaDto>> GetAllAreas()
        {

            var response = await _areaBLL.GetAllAreas();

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
        ///Get area data by area Id For (Admin panel)
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAllCitiesDto>> GetAreaById([FromQuery] GetAreaInputDto areaInputDto)
        {


            var response = await _areaBLL.GetAreaById(areaInputDto);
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
        /// GetAllAreasPagedList 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAllAreaDto>> GetAllAreasPagedList([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {

            var response = await _areaBLL.GetAllAreasPagedList(pagedResultRequestDto);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<GetSubAreaDto>> GetSubAreasByAreaId(int areaId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var areaListDto = await _areaBLL.GetSubAreaByAreaId(areaId, lang);
            if (areaListDto != null)
            {

                return Ok(areaListDto);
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
        public async Task<ActionResult<GetSubAreaDto>> CreateSubArea([FromBody] CreateSubArea areaDto)
        {


            var area = await _areaBLL.CreateSubArea(areaDto);
            if (area != null)
            {
                if (area.Success)
                {
                    return Ok(area);
                }
                else
                {
                    return BadRequest(area);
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
        public async Task<ActionResult<GetSubAreaDto>> UpdateSubArea([FromBody] UpdateSubAreaDto areaDto)
        {


            var area = await _areaBLL.UpdateSubArea(areaDto);
            if (area != null)
            {
                if (area.Success)
                {
                    return Ok(area);
                }
                else
                {
                    return BadRequest(area);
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
        public async Task<ActionResult<OperationStatues>> DeleteSubArea([FromQuery] SubAreaInputDto subAreaInputDto)
        {
            var response = await _areaBLL.DeleteSubArea(subAreaInputDto.Id);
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
        public async Task<ActionResult<GetAllSubAreaDto>> GetAllSubAreasPagedList(subAreaSearchDto pagedResultRequestDto)
        {

            var response = await _areaBLL.GetAllSubAreasPagedList(pagedResultRequestDto);

            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAllSubAreaDto>> GetSubAreaById([FromQuery] GetSubAreaInputDto areaInputDto)
        {


            var response = await _areaBLL.GetSubAreaById(areaInputDto);
            if (response.Success)
            {
                return Ok(response);
            }
            else
            {
                return BadRequest(response);
            }

        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetAllAreaDto>>> getAreasBySubAreaID(int subAreaId)
        {


            var response = await _areaBLL.getAreasBySubAreaID(subAreaId);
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
