using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.CRM;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Offers;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [AllowAnonymous]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class OffersController : BaseController
    {

        public readonly IOffersBLL _offersBLL;
        public readonly IDoctorBLL _doctorBLL;

        public OffersController(IOffersBLL offersBLL, IDoctorBLL doctorBLL)
        {

            _offersBLL = offersBLL;
            _doctorBLL = doctorBLL;



        }

        [Route("[action]")]

        [HttpGet]

        public async Task<ActionResult<ActiveOffersCountDTO>> GetActiveOffers()
        {
            //var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _offersBLL.GetActiveOffers(lang);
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
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetClinicSchedualByClinicId([FromQuery] ClinicInputDto clinicInputDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorClinicSchedualByClinicId(clinicInputDto.ClinicId, clinicInputDto.MedicalExaminationTypeId ?? 0, lang);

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
        public async Task<ActionResult<ActiveOffersDTO>> GetActiveOffersDetails(int? OfferCategoryID)
        {
            //var userId = GetUserIdFromToken();
            int catID = 0;
           if (OfferCategoryID.HasValue) catID = OfferCategoryID.Value; 
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _offersBLL.GetActiveOffersDetails(lang,catID);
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
        public async Task<ActionResult<ActiveOffersDTO>> GetActiveOffersByOfferID(int OfferID)
        {
            //var userId = GetUserIdFromToken();
            
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _offersBLL.GetActiveOffersByOfferID(lang, OfferID);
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
