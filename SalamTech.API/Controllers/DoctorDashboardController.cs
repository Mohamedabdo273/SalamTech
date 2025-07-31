using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AspNetCore.Authorization;
using SalamTech.DTO.DoctorDashboard;
using SalamTech.DTO;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class DoctorDashboardController : BaseController
    {
        public readonly IDoctorDashboardBLL _doctorDashboardBLL;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doctorDashboardBLL"></param>
        public DoctorDashboardController(IDoctorDashboardBLL doctorDashboardBLL)
        {

            _doctorDashboardBLL = doctorDashboardBLL;

        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        [ProducesResponseType(typeof(ProblemDetails), (int)System.Net.HttpStatusCode.Unauthorized)]

        public async Task<ActionResult<GetDoctorDashboardDto>> GetDoctorDashboardByClinicID(DateTime? DateFrom, DateTime? DateTo, int? clinicID)
        {


            var userId = int.Parse(GetUserIdFromToken());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (DateTo == null)
                DateTo = DateTime.Now.Date;


            if (DateFrom == null)
                DateFrom = DateTime.Now.Date;
            var response = await _doctorDashboardBLL.GetDoctorDashboard(userId, DateFrom.Value, DateTo.Value, clinicID ?? 0, lang);
            if (response.Success)
            {

                //return Unauthorized(response);
                return Ok(response);
            }
            else
            {
                return Unauthorized(new { message = "Unauthrized", messageCode = 401, success = false, Data = "" });

                // return Unauthorized(response);
            }



        }

        [Route("[action]")]
        [HttpGet]
        [ProducesResponseType(typeof(ProblemDetails), (int)System.Net.HttpStatusCode.Unauthorized)]

        public async Task<ActionResult<GetDoctorDashboardDto>> GetPolyClinicDashboard(int PolyInfoID, int? DoctorID, DateTime? DateFrom, DateTime? DateTo, int? clinicID)
        {


             
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (DateTo == null)
                DateTo = DateTime.Now.Date;


            if (DateFrom == null)
                DateFrom = DateTime.Now.Date;
            var response = await _doctorDashboardBLL.GetPolyClinicDashboard(PolyInfoID, DoctorID, DateFrom.Value, DateTo.Value, clinicID , lang);
            if (response.Success)
            {

                //return Unauthorized(response);
                return Ok(response);
            }
            else
            {
                return Unauthorized(new { message = "Unauthrized", messageCode = 401, success = false, Data = "" });

                // return Unauthorized(response);
            }



        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetDoctorDashboardDto>> GetDoctorDashboard(DateTime? DateFrom, DateTime? DateTo)
        {

            var userId = int.Parse(GetUserIdFromToken());
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            if (DateTo == null)
                DateTo = DateTime.Now.Date;


            if (DateFrom == null)
                DateFrom = DateTime.Now.Date;
            //  var response = await _doctorDashboardBLL.GetDashboard(userId, DateFrom.Value, DateTo.Value, lang);
            var response = await _doctorDashboardBLL.GetDoctorDashboard(userId, DateFrom.Value, DateTo.Value, 0, lang);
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
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateSeen()
        {

            var userId = int.Parse(GetUserIdFromToken());
            
            //  var response = await _doctorDashboardBLL.GetDashboard(userId, DateFrom.Value, DateTo.Value, lang);
            var response = await _doctorDashboardBLL.UpdateSeen(userId);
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
