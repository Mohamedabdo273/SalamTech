
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SalamTech.BLL;

using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.Ads;
using SalamTech.DTO.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;


namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class NotificationController : BaseController
    {

        private readonly INotificationService _notificationService;
        private readonly IPatientBLL _patientBll;
        private readonly IAppointmentBLL _appointmentBLL;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IUserBLL _userBLL;

        public NotificationController(INotificationService notificationService, IUserBLL userBLL, IDoctorBLL doctorBLL, IAppointmentBLL appointmentBLL, IPatientBLL patientBll)
        {
            _notificationService = notificationService;
            _userBLL = userBLL;
            _doctorBLL = doctorBLL;
            _appointmentBLL = appointmentBLL;
            _patientBll = patientBll;
        }

        //[Route("send")]
        //[HttpPost]
        //[AllowAnonymous]
        //public async Task<IActionResult> SendNotification(NotificationModel notificationModel)
        //{
        //    var result = await _notificationService.SendNotification(notificationModel);
        //    return Ok(result);
        //}

        [Route("[action]")]
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<AgoraObject>> GetAgoraMeeting(int AppointmentID)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _notificationService.GetAgoraMeeting(lang, AppointmentID);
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
        [AllowAnonymous]
        public async Task<ActionResult<OperationStatues>> ResendInvitation(int AppointmentID)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var response = await _notificationService.GetAgoraMeeting(lang, AppointmentID);
            if (response != null)
            {
                OperationStatues operationStatues = new OperationStatues();
                if (response.Success)
                {
                    operationStatues.Statues = true;
                    return Ok(operationStatues);
                }
                else
                {
                    operationStatues.Statues = false;
                    return BadRequest(operationStatues);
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
        // [Authorize]

        public async Task<ActionResult<NotificationsDto>> GetUserNotifications()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = Convert.ToInt32(GetUserIdFromToken());
            var Notifications = await _notificationService.GetUserNotifications(userId);
            if (Notifications != null)
            {

                return Ok(Notifications);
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

    }
}
