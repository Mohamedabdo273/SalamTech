using AutoMapper.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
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
    public class DoctorAppointmentController : BaseController
    {
        public readonly IAppointmentBLL _appointmentBLL;
       
 
        public DoctorAppointmentController(IAppointmentBLL appointmentBLL)
        {
            _appointmentBLL = appointmentBLL;
            
        }
        /// <summary>
        /// Search for Appointment 
        /// </summary>
        /// <param name="doctorSearchAppointmentInPutDto"></param>
        /// <returns></returns>
     
        [Route("[action]")]

        [HttpGet]
        public ActionResult<PagedResultDto<GetBookingInformationDetails>> GetAllAppointments([FromQuery] PagedResultRequestDto doctorSearchAppointmentInPutDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
         //   var userId = GetUserIdFromToken();

            var appointmentList = _appointmentBLL.GetAllAppointments(doctorSearchAppointmentInPutDto, lang);

            if (appointmentList != null)
            {
                if (appointmentList.Success)
                {

                    return Ok(appointmentList);
                }
                else
                {
                    return BadRequest(appointmentList);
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
        public ActionResult<DoctorSearchAppointmentOutPutDto> SearchForDoctorAppointment([FromBody] DoctorSearchAppointmentInPutDto doctorSearchAppointmentInPutDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();

            var appointmentList = _appointmentBLL.GetDoctorSearchAppointment(doctorSearchAppointmentInPutDto, lang,int.Parse(userId));

            if (appointmentList != null)
            {
                if (appointmentList.Success)
                {

                    return Ok(appointmentList);
                }
                else
                {
                    return BadRequest(appointmentList);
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
        /// Get Appointment History
        /// </summary>
        /// <param name="doctorSearchAppointmentInPutDto"></param>
        /// <returns></returns>
        [Route("[action]")]

        [HttpGet]
        public ActionResult<DoctorSearchAppointmentOutPutDto> GetHistoryDoctorAppointment([FromQuery]PagedResultRequestDto  doctorSearchAppointmentInPutDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();

            var appointmentList =  _appointmentBLL.GetDoctorHistoryAppointment(doctorSearchAppointmentInPutDto,lang,int.Parse( userId));
            
            if (appointmentList != null)
            {
                if (appointmentList.Success)
                {
                   
                    return Ok(appointmentList);
                }
                else
                {
                    return BadRequest(appointmentList);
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
        /// Get Today Appointment 
        /// </summary>
        /// <param name="doctorSearchAppointmentInPutDto"></param>
        /// <returns></returns>
        [Route("[action]")]

        [HttpGet]
        public ActionResult<DoctorSearchAppointmentOutPutDto> GetCurrentDoctorAppointment([FromQuery] PagedResultRequestDto doctorSearchAppointmentInPutDto, DateTime? DateFrom, DateTime? DateTo, int? ClinicID,int? medicalTypeId, string PatientName="",int DoctorID=0)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            if (DateTo == null)
                DateTo = new DateTime(2200, 1,
                    1, 23, 59, 59);


            if (DateFrom == null)
                DateFrom = new DateTime(2000, 1,
                    1, 0, 0, 0);
            var appointmentList = _appointmentBLL.GetDoctorCurrentAppointment(doctorSearchAppointmentInPutDto, lang,int.Parse(userId), DateFrom.Value, DateTo.Value, ClinicID??0, medicalTypeId??0,PatientName,DoctorID);

            if (appointmentList != null)
            {
                if (appointmentList.Success)
                {

                    return Ok(appointmentList);
                }
                else
                {
                    return BadRequest(appointmentList);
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
        /// Cancel appointment By doctor
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<OperationStatues>> CancelAppointment(CancelAppointmentDto cancelAppointmentDto)
        {

            var userId = GetUserIdFromToken();
            var response = await _appointmentBLL.CancelAppointment(cancelAppointmentDto, Convert.ToInt32(userId));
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
        public async Task<ActionResult<OperationStatues>> ChangeAppointmentStatus(AppointmentStatusDto appointmentStatusDto)
        {


            var response = await _appointmentBLL.ChangeAppointmentStatus(appointmentStatusDto);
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
        public async Task<ActionResult<GetBookingInformationDetails>> GetBookingInformation(int appointmentId)
        {
          
            var bookingDetails = await _appointmentBLL.GetBookingdetails(appointmentId);
            if (bookingDetails != null)
            {
                if (bookingDetails.Success)
                {
                    return Ok(bookingDetails);
                }
                else
                {
                    return BadRequest(bookingDetails);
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
        /// Get Today Appointment 
        /// </summary>
        /// <param name="doctorSearchAppointmentInPutDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<DoctorSearchAppointmentOutPutDto>> GetCurrentDoctorAppointmentByCs([FromBody] GetCurrentAppointmentByCsDto currentAppointmentByCsDto, int userId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (currentAppointmentByCsDto.DateTo == null)
                currentAppointmentByCsDto.DateTo = new DateTime(2200, 1,
                    1, 23, 59, 59);


            if (currentAppointmentByCsDto.DateFrom == null)
                currentAppointmentByCsDto.DateFrom = new DateTime(2000, 1,
                    1, 0, 0, 0);
            var appointmentList = await _appointmentBLL.GetDoctorCurrentAppointmentByCs(currentAppointmentByCsDto, lang, userId);

            if (appointmentList != null)
            {
                if (appointmentList.Success)
                {

                    return Ok(appointmentList);
                }
                else
                {
                    return BadRequest(appointmentList);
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
        public async Task<ActionResult<DoctorSearchAppointmentOutPutDto>> GetCurrentDoctorAppointmentPolyclinic( GetCurrentAppointmentPolyClinicDto currentAppointmentDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (currentAppointmentDto.DateTo == null)
                currentAppointmentDto.DateTo = new DateTime(2200, 1,
                    1, 23, 59, 59);


            if (currentAppointmentDto.DateFrom == null)
                currentAppointmentDto.DateFrom = new DateTime(2000, 1,
                    1, 0, 0, 0);
            var appointmentList = await _appointmentBLL.GetDoctorCurrentAppointmentPolyclinic(currentAppointmentDto, lang);

            if (appointmentList != null)
            {
                if (appointmentList.Success)
                {

                    return Ok(appointmentList);
                }
                else
                {
                    return BadRequest(appointmentList);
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
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<List<GetBookingInformationDetails>>> GetAllAppointmentsCs([FromBody]GetAllAppointmentCS pagedResultRequestDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _appointmentBLL.GetAllAppointmentss(pagedResultRequestDto, lang);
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


