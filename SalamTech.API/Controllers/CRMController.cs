using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.CRM;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class CRMController : BaseController
    {

        public readonly ICRMBLL _crmBLL;

        public CRMController(ICRMBLL crmBLL)
        {

            _crmBLL = crmBLL;



        }

        [Route("[action]")]

        [HttpGet]

        public async Task<ActionResult<GetInquryDTO>> GetMainInqueries()
        {
            //var userId = GetUserIdFromToken();
            //var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetMainInqueries();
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

        public async Task<ActionResult<List<GetActivitiesDTO>>> GetActivitiesByUserID(int? UserID )
        {
            var userId = GetUserIdFromToken();
            if (!UserID.HasValue)
                UserID = Convert.ToInt32(userId);
            

                var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetActivitiesByUserID(UserID.Value, lang);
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

        public async Task<ActionResult<GetActivitiesDTO>> GetActivitiesByID(int ID)
        {
           


            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetActivitiesByID(ID,lang);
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

        public async Task<ActionResult<GetTicketsDTO>> GetticketsByID(int ID)
        {



            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetTicketsByID(ID, lang);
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

        public async Task<ActionResult<GetInquryDTO>> GetSubInqueries([FromQuery] InqueryInput inqueryInput)
        {
            //var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetSubInqueries(inqueryInput.Parent_InquryId);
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
        public async Task<ActionResult<OperationStatues>> CreateActivity([FromBody] CreateActivitiesDTO createActivitiesDTO)
        {
             

               var userId = GetUserIdFromToken();
            var survey = await _crmBLL.CreateActivity(createActivitiesDTO, Convert.ToInt32(userId));
            if (survey != null)
            {
                if (survey.Success)
                {
                    return Ok(survey);
                }
                else
                {
                    return BadRequest(survey);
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
        public async Task<ActionResult<OperationStatues>> CreateTicket([FromBody] CreateTicketsDTO createTickets)
        {


            var userId = GetUserIdFromToken();
            var survey = await _crmBLL.CreateTicket(createTickets,Convert.ToInt32(userId));
            if (survey != null)
            {
                if (survey.Success)
                {
                    return Ok(survey);
                }
                else
                {
                    return BadRequest(survey);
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
        public async Task<ActionResult<OperationStatues>> UpdateTicket([FromBody] UpdateTicketsDTO updateTickets)
        {


            var userId = GetUserIdFromToken();
            var survey = await _crmBLL.UpdateTicket(updateTickets);
            if (survey != null)
            {
                if (survey.Success)
                {
                    return Ok(survey);
                }
                else
                {
                    return BadRequest(survey);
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

        public async Task<ActionResult<List<GetTicketsDTO>>> GetTicketsByUserID()
        {
            var userId = GetUserIdFromToken();
            


            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetTicketsByUserID(Convert.ToInt32(userId), lang);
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

        public async Task<ActionResult<List<GetTicketsDTO>>> GetTicketsByCreateUserID()
        {
            var userId = GetUserIdFromToken();



            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetTicketsByCreateUserID(Convert.ToInt32(userId), lang);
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

        public async Task<ActionResult<List<GetTicketsDTO>>> GetTicketsByDoctorUserID(int UserID)
        {
            //var userId = GetUserIdFromToken();



            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _crmBLL.GetTicketsByDoctorUserID(UserID, lang);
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
