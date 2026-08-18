using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class PatientLabController : BaseController
    {
        private readonly IHealthEntityBLL _healthEntityBLL;

        public PatientLabController(IHealthEntityBLL healthEntityBLL)
        {
            _healthEntityBLL = healthEntityBLL;
        }

        /// <summary>
        /// Get all labs with optional filters: name, city, area, services
        /// typeId: 1=Lab, 2=Radiology
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetAllLabs(
            int typeId = 1,
            string labName = null,
            int? cityId = null,
            int? areaId = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetAllLabs(typeId, lang, labName, cityId, areaId, null);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

/// <summary>
        /// Get all services offered by a specific lab — patient selects from these to book
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabServices(int labId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetLabServices(labId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Get lab working hours — patient picks appointment date from available slots
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetLabAvailability(int labId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetLabAvailabilityByLabId(labId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Create appointment — patient selects lab, picks services (multi-select), picks date
        /// Sends notification to patient and lab owner
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentRequest request)
        {
            var userId = GetUserIdFromToken();
            var response = await _healthEntityBLL.CreateAppointmentAsync(
                int.Parse(userId),
                request.LabAvailabilityId,
                request.BranchId,
                request.ServiceIds,
                request.AppointmentDate);

            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Get all appointments for the logged-in patient
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetMyAppointments()
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _healthEntityBLL.GetAppointmentsByPatientIdAsync(int.Parse(userId), lang);
            if (response.Success) return Ok(response);
            return NotFound(response.Message);
        }

        /// <summary>
        /// Cancel an appointment
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CancelAppointment([FromBody] CancelAppointment cancelRequest)
        {
            var response = await _healthEntityBLL.CancelAppointmentAsync(cancelRequest);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }
    }
}
