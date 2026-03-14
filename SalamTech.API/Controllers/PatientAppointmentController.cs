using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.Patient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    public class PatientAppointmentController : BaseController
    {
        public readonly IAppointmentBLL _appointmentBLL;
        public PatientAppointmentController(IAppointmentBLL appointmentBLL)
        {

            _appointmentBLL = appointmentBLL;

        }


        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetPatientAppointmentDto>>> GetPatientAppointmentes(int? medicalExaminationTypeId)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetPatientAppointmentes(int.Parse(userId), lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<GetPatientAppointmentDto>> GetLatestPatientAppointment()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetLatestPatientAppointment(int.Parse(userId), lang);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentDto>>> GetBookedAppointmentes(int doctorWorkingDayTimeId, DateTime BookingDate)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetBookedAppointmentes(doctorWorkingDayTimeId, lang, BookingDate);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<OperationStatues>> CancelPatientAppointment(CancelPatientAppointment cancelAppointmentDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];

            var userId = GetUserIdFromToken();
            var response = await _appointmentBLL.CancelPatientAppointment(cancelAppointmentDto, Convert.ToInt32(userId), lang);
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
        public async Task<ActionResult<List<GetPatientAppointmentDto>>> GetNotifications()
        {
            var userId = GetUserIdFromToken();
            var patientAppoinytments = await _appointmentBLL.GetPatientAppointmentIsSeen(int.Parse(userId));
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<GetNewPatientAppointment>> GetNewNotificationCount()
        {
            var userId = GetUserIdFromToken();
            var patientAppoinytments = await _appointmentBLL.GetNewNotificationCount(int.Parse(userId));
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentDto>>> GetUpcomingAppointmentes(int? medicalExaminationTypeId)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetUpcomingAppointmentes(int.Parse(userId), lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentDto>>> GetMedicalHistoryAppointmentes(int? medicalExaminationTypeId)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetMedicalHistoryAppointmentes(int.Parse(userId), lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentDto>>> GetCanceledAppointmentes(int? medicalExaminationTypeId)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetCanceledAppointmentes(int.Parse(userId), lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentCSDto>>> GetUpcomingAppointmentesCS(int PatientID, int? medicalExaminationTypeId)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetUpcomingAppointmentesCS(PatientID, lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentCSDto>>> GetMedicalHistoryAppointmentesCS(int PatientID, int? medicalExaminationTypeId)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetMedicalHistoryAppointmentesCS(PatientID, lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<List<GetPatientAppointmentCSDto>>> GetCanceledAppointmentesCS(int PatientID, int? medicalExaminationTypeId)
        {

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var patientAppoinytments = await _appointmentBLL.GetCanceledAppointmentesCS(PatientID, lang, medicalExaminationTypeId);
            if (patientAppoinytments != null)
            {
                if (patientAppoinytments.Success)
                {
                    return Ok(patientAppoinytments);
                }
                else
                {
                    return BadRequest(patientAppoinytments);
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
        public async Task<ActionResult<OperationStatues>> CancelPatientAppointmentByCS(CancelPatientAppointmentCS cancelAppointmentDto)
        {

            var userId = GetUserIdFromToken();

            var response = await _appointmentBLL.CancelPatientAppointmentCS(cancelAppointmentDto, Convert.ToInt32(userId));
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
        public async Task<ActionResult<OperationStatues>> EditPatientAppointment(EditPatientAppointment editAppointmentDto)
        {

            var userId = GetUserIdFromToken();
            var response = await _appointmentBLL.EditPatientAppointment(editAppointmentDto, Convert.ToInt32(userId));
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
    }
}
