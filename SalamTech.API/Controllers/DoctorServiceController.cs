using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorServiceController : BaseController
    {
        public readonly IDoctorBLL _doctorBLL;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorBLL"></param>
        public DoctorServiceController(IDoctorBLL doctorBLL)
        {

            _doctorBLL = doctorBLL;

        }
        /// <summary>
        /// create doctor schedual for Home Visit Service
        /// </summary>
        /// <param name="createHealthEntityDoctorWorkingSchedualDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorHomeVisitSchedual([FromBody] HealthEntityDoctorWorkingSchedualDto createHealthEntityDoctorWorkingSchedualDto)
        {
            var userId = GetUserIdFromToken();

            if (createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId != null && createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
            {

            }
            else
            {
                createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.HomeVisit;
            }
            var response = await _doctorBLL.CreateDoctorServicesWorkingSchedual(createHealthEntityDoctorWorkingSchedualDto, int.Parse(userId));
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }


        /// <summary>
        /// create doctor schedual for Call Service
        /// </summary>
        /// <param name="createHealthEntityDoctorWorkingSchedualDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorCallSchedual([FromBody] HealthEntityDoctorWorkingSchedualDto createHealthEntityDoctorWorkingSchedualDto)
        {
            var userId = GetUserIdFromToken();

            if (createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId != null && createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
            {

            }
            else
            {
                createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.HomeVisit;
            }
            var response = await _doctorBLL.CreateDoctorServicesWorkingSchedual(createHealthEntityDoctorWorkingSchedualDto, int.Parse(userId));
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }
        /// <summary>
        /// create doctor schedual for Video Service
        /// </summary>
        /// <param name="createHealthEntityDoctorWorkingSchedualDto"></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorVideoSchedual([FromBody] HealthEntityDoctorWorkingSchedualDto createHealthEntityDoctorWorkingSchedualDto)
        {
            var userId = GetUserIdFromToken();
            if (createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId != null && createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
            {

            }
            else
            {
                createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.VideoAppointment;
            }
            var response = await _doctorBLL.CreateDoctorServicesWorkingSchedual(createHealthEntityDoctorWorkingSchedualDto, int.Parse(userId));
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }

        ///// <summary>
        ///// create doctor schedual for Chat Service
        ///// </summary>
        ///// <param name="createHealthEntityDoctorWorkingSchedualDto"></param>
        ///// <returns></returns>
        //[Route("[action]")]
        //[HttpPost]
        //public async Task<ActionResult<OperationStatues>> CreateDoctorChatSchedual([FromBody] HealthEntityDoctorWorkingSchedualDto createHealthEntityDoctorWorkingSchedualDto)
        //{
        //    var userId = GetUserIdFromToken();
        //    if (createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId != null && createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
        //    {

        //    }
        //    else
        //    {
        //        createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.ChatAppointment;
        //    }
        //    var response = await _doctorBLL.CreateDoctorServicesWorkingSchedual(createHealthEntityDoctorWorkingSchedualDto, int.Parse(userId));
        //    if (response != null)
        //    {
        //        if (response.Success)
        //        {
        //            return Ok(response);
        //        }
        //        else
        //        {

        //            return BadRequest(response);
        //        }

        //    }
        //    else
        //    {
        //        return BadRequest(
        //          new BaseResponse()
        //          {

        //              MessageCode = StatusCodes.Status404NotFound,
        //          });
        //    }






        //}

        /// <summary>
        /// create doctor Service schedual By medical service id
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateDoctorServiceSchedualByServiceId([FromBody] CreateHealthEntityDoctorWorkingSchedualDto createHealthEntityDoctorWorkingSchedualDto)
        {
            var userId = GetUserIdFromToken();
            //if (createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId != null && createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId.Value != 0)
            //{

            //}
            //else
            //{
            //    createHealthEntityDoctorWorkingSchedualDto.MedicalExaminationTypeId = (int)MedicalExaminationTypeEnumList.HomeVisit;
            //}
            var response = await _doctorBLL.CreateDoctorServicesWorkingSchedual(createHealthEntityDoctorWorkingSchedualDto, int.Parse(userId));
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

                      MessageCode = StatusCodes.Status404NotFound,
                  });
            }






        }

        /// <summary>
        /// Get  doctor service schedual by serviceId
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByServiceId(int serviceId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), serviceId, lang);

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
        /// Get  doctor Clinic Appointment schedual 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorClinicAppointmentSchedual()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), (int)MedicalExaminationTypeEnumList.ClinicAppointment, lang);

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
        /// Get  doctor Home Visit schedual 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorHomeVisitSchedual()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();

            var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), (int)MedicalExaminationTypeEnumList.HomeVisit, lang);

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
        /// Get  doctor Call Appointment schedual 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorCallAppointmentSchedual()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), (int)MedicalExaminationTypeEnumList.CallAppointment, lang);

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
        /// Get  doctor Chat Appointment schedual 
        /// </summary>
        /// <returns></returns>
        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorChatAppointmentSchedual()
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];
        //    var userId = GetUserIdFromToken();
        //    var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), (int)MedicalExaminationTypeEnumList.ChatAppointment, lang);

        //    if (response.Success)
        //    {
        //        return Ok(response);
        //    }
        //    else
        //    {

        //        return BadRequest(response);
        //    }








        //}
        ///// <summary>
        /// Get  doctor Video Appointment schedual 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorVideoAppointmentSchedual()
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), (int)MedicalExaminationTypeEnumList.VideoAppointment, lang);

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
        /// Get  doctor service schedual by dayId 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorServiceSchedualByServiceDayId([FromQuery] DayInputDto dayInputDto, int serviceId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByServiceDayId(int.Parse(userId), dayInputDto.DayId, serviceId, lang);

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
        /// Get  doctor Home Visit schedual by dayId 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorHomeVisitSchedualByDayId([FromQuery] DayInputDto dayInputDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            if (dayInputDto.MedicalExaminationTypeID == null || dayInputDto.MedicalExaminationTypeID.Value == 0)
                dayInputDto.MedicalExaminationTypeID = (int)MedicalExaminationTypeEnumList.HomeVisit;
            var response = await _doctorBLL.GetDoctorSchedualByServiceDayId(int.Parse(userId), dayInputDto.DayId, dayInputDto.MedicalExaminationTypeID.Value, lang);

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
        /// Get doctor Call Appointment schedual by dayId 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorCallAppointmentSchedualByDayId([FromQuery] DayInputDto dayInputDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            if (dayInputDto.MedicalExaminationTypeID == null || dayInputDto.MedicalExaminationTypeID.Value == 0)
                dayInputDto.MedicalExaminationTypeID = (int)MedicalExaminationTypeEnumList.CallAppointment;
            var response = await _doctorBLL.GetDoctorSchedualByServiceDayId(int.Parse(userId), dayInputDto.DayId, dayInputDto.MedicalExaminationTypeID.Value, lang);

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
        /// Get  doctor Chat Appointment schedual by dayId
        /// </summary>
        /// <returns></returns>
        //[Route("[action]")]
        //[HttpGet]
        //public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorChatAppointmentSchedualByDayId([FromQuery] DayInputDto dayInputDto)
        //{
        //    var lang = Request.Path.ToUriComponent().Split('/')[2];
        //    var userId = GetUserIdFromToken();
        //    if (dayInputDto.MedicalExaminationTypeID == null || dayInputDto.MedicalExaminationTypeID.Value == 0)
        //        dayInputDto.MedicalExaminationTypeID = (int)MedicalExaminationTypeEnumList.ChatAppointment;
        //    var response = await _doctorBLL.GetDoctorSchedualByServiceDayId(int.Parse(userId), dayInputDto.DayId, dayInputDto.MedicalExaminationTypeID.Value, lang);

        //    if (response.Success)
        //    {
        //        return Ok(response);
        //    }
        //    else
        //    {

        //        return BadRequest(response);
        //    }








        //}
        ///// <summary>
        /// Get  doctor Video Appointment schedual by dayId 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorVideoAppointmentSchedualByDayId([FromQuery] DayInputDto dayInputDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            if (dayInputDto.MedicalExaminationTypeID == null || dayInputDto.MedicalExaminationTypeID.Value == 0)
                dayInputDto.MedicalExaminationTypeID = (int)MedicalExaminationTypeEnumList.VideoAppointment;
            var response = await _doctorBLL.GetDoctorSchedualByServiceDayId(int.Parse(userId), dayInputDto.DayId, dayInputDto.MedicalExaminationTypeID.Value, lang);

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
        /// Get  doctor Clinic Appointment schedual 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorWorkingSchedualDto>>> GetDoctorAppointmentSchedual(int MedicalExaminationTypeId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            var response = await _doctorBLL.GetDoctorSchedualByService(int.Parse(userId), MedicalExaminationTypeId, lang);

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
        /// Get  doctor Video Appointment schedual by dayId 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorAppointmentSchedualByDayId([FromQuery] DayInputDto dayInputDto)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var userId = GetUserIdFromToken();
            if (dayInputDto.MedicalExaminationTypeID == null || dayInputDto.MedicalExaminationTypeID.Value == 0)
                return BadRequest();
            var response = await _doctorBLL.GetDoctorSchedualByServiceDayId(int.Parse(userId), dayInputDto.DayId, dayInputDto.MedicalExaminationTypeID.Value, lang);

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
