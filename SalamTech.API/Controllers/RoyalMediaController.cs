using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class RoyalMediaController : ControllerBase
    {
        private readonly IRoyalMediaBLL _royalMediaBLL;

        public RoyalMediaController(IRoyalMediaBLL royalMediaBLL)
        {
            _royalMediaBLL = royalMediaBLL;
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetRequestTypeRoyalMediaDto>>> GetAllRequestTypes()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _royalMediaBLL.GetAllRequestTypes(lang);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetRequestTypeRoyalMediaDto>> GetRequestTypeById(int id)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _royalMediaBLL.GetRequestTypeById(id, lang);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetRequestTypeRoyalMediaDto>> CreateRequestType([FromBody] CreateRequestTypeRoyalMediaDto dto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _royalMediaBLL.CreateRequestType(dto, lang);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetRequestTypeRoyalMediaDto>> UpdateRequestType([FromBody] UpdateRequestTypeRoyalMediaDto dto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _royalMediaBLL.UpdateRequestType(dto, lang);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteRequestType(int id)
        {
            var response = await _royalMediaBLL.DeleteRequestType(id);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetRoyalMediaFormcsDto>>> GetAllForms()
        {
            var response = await _royalMediaBLL.GetAllForms();
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetRoyalMediaFormcsDto>> GetFormById(int id)
        {
            var response = await _royalMediaBLL.GetFormById(id);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetRoyalMediaFormcsDto>> CreateForm([FromBody] CreateRoyalMediaFormcsDto dto)
        {
            var response = await _royalMediaBLL.CreateForm(dto);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetRoyalMediaFormcsDto>> UpdateForm([FromBody] UpdateRoyalMediaFormcsDto dto)
        {
            var response = await _royalMediaBLL.UpdateForm(dto);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }

        [Route("[action]")]
        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteForm(int id)
        {
            var response = await _royalMediaBLL.DeleteForm(id);
            if (response.Success)
            {
                return Ok(response);
            }

            return BadRequest(response);
        }
    }
}
