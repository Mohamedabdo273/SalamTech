
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.Ads;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class AdsController : BaseController
    {

        public readonly ILookUpBLL _lookUpBLL;

        public AdsController(ILookUpBLL lookUp)
        {

            _lookUpBLL = lookUp;

        }
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]

        public async Task<ActionResult<GetAdsDto>> GetWhatsAppAds( bool DoctorApp)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _lookUpBLL.GetAds(lang, DoctorApp,BlogType.Whatsapp);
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
        [HttpGet]
        [AllowAnonymous]

        public async Task<ActionResult<GetAdsDto>> GetBlogs(bool DoctorApp)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _lookUpBLL.GetAds(lang, DoctorApp, BlogType.Blog);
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
        [HttpGet]
        public async Task<ActionResult<GetHomeAdsDto>> GetVidoesAds(int PageID, bool DoctorApp)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _lookUpBLL.GetVideosAds(lang, PageID, DoctorApp);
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
