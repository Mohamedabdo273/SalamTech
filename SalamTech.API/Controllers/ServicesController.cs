using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.Features;
using SalamTech.DTO.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class ServicesController : BaseController
    {
        public readonly IServicesBLL _servicesBLL;
        public ServicesController(IServicesBLL servicesBLL)
        {

            _servicesBLL = servicesBLL;

        }



        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<GetServicesDto>> GetServicesBySpecialistId(int SpecialistId)
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];

        //    var ServicesListDto = await _servicesBLL.GetServicesBySpecialistId(SpecialistId, lang);
        //    if (ServicesListDto != null)
        //    {

        //        return Ok(ServicesListDto);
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

        /// </summary>
        /// <param name=" Create services"></param>
        /// <returns></returns>

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetServicesDto>> CreateService([FromBody] CreateServicesDto ServicesDto)
        {


            var service = await _servicesBLL.Create(ServicesDto);
            if (service != null)
            {
                if (service.Success)
                {
                    return Ok(service);
                }
                else
                {
                    return BadRequest(service);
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

        /// </summary>
        /// <param name=" Create servicesSpecialistDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<ServicesSpecialistDto>> CreateServiceSpecialist([FromBody] CreateServicesSpecialistDto servicesSpecialistDto)
        {


            var service = await _servicesBLL.CreateServicesSpecialist(servicesSpecialistDto);
            if (service != null)
            {
                if (service.Success)
                {
                    return Ok(service);
                }
                else
                {
                    return BadRequest(service);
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
        /// </summary>
        /// <param name="Edit servicesDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetServicesDto>> EditService([FromBody] UpdateServicesDto servicesDto)
        {


            var services = await _servicesBLL.Update(servicesDto);
            if (services != null)
            {
                if (services.Success)
                {
                    return Ok(services);
                }
                else
                {
                    return BadRequest(services);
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
        public async Task<ActionResult<GetServicesDto>> GetServicesBySpecialist()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var ServicesListDto = await _servicesBLL.GetServicesBySpecialist(int.Parse(userId), lang);
            if (ServicesListDto != null)
            {

                return Ok(ServicesListDto);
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
        /// GetAllServicessPagedList 
        /// </summary>

        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAllServicesDto>> GetAllServicessPagedList([FromQuery] PagedResultRequestDto pagedResultRequestDto)
        {

            var response = await _servicesBLL.GetAllServicessPagedList(pagedResultRequestDto);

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
        /// GetServicebyId
        /// </summary>
        /// <returns></returns>

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetServices>> GetServicesById(int Id)
        {
            var patient = await _servicesBLL.GetServicesById(Id);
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
        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetServicesDto>>> GetServices()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _servicesBLL.GetServices(lang);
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
        public async Task<ActionResult<List<GetServicesDto>>> GetServicesBySpecialistId(int Id)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _servicesBLL.GetServicesBySpecialistID(Id , lang);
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
        public async Task<ActionResult<List<GetServicesDto>>> GetServicesBySpecialityID(int userID=0)
        {

            if (userID == 0)
            {
                userID =Convert.ToInt32( GetUserIdFromToken());
            }
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _servicesBLL.GetServicesBySpecialityID(userID, lang);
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
        public async Task<ActionResult<List<GetServicesDto>>> GetServicesBySpecialityIDByCS(int userId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var specialist = await _servicesBLL.GetServicesBySpecialityID(userId, lang);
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
        [HttpDelete]
        public async Task<ActionResult<List<GetDoctorCertificateDto>>> DeleteService([FromQuery] ServiceInputDto certificateInputDto)
        {

            setCulture(Request.Path.ToUriComponent());
            var response = await _servicesBLL.DeleteService(certificateInputDto.serviceId);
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


        /// <summary>
        /// Set culture ar to get arabic data ,en for english data 
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<GetFeaturesDto>>> GetFeatures()
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var Feature = await _servicesBLL.GetFeatures(lang);
            if (Feature.Success)
            {

                return Ok(Feature);
            }
            else
            {
                return BadRequest(Feature);

            }

        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<GetFeaturesDto>> CreateFeatures([FromBody] CreateFeatureDto  createFeatureDto)
        {


            var feature = await _servicesBLL.CreateFeatures(createFeatureDto);
            if (feature != null)
            {
                if (feature.Success)
                {
                    return Ok(feature);
                }
                else
                {
                    return BadRequest(feature);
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
