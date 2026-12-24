using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.Hospital;
using SalamTech.DTO.Patient;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class PatientHospitalController : BaseController
    {
        private readonly IHospitalBLL _hospitalBLL;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IPatientBLL _patientBLL;

        public PatientHospitalController(IHospitalBLL hospitalBLL, IDoctorBLL doctorBLL, IPatientBLL patientBLL)
        {
            _hospitalBLL = hospitalBLL;
            _doctorBLL = doctorBLL;
            _patientBLL = patientBLL;
        }

        /// <summary>
        /// Step 1 — Get all hospitals, search by name + filter by city/area
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetAllHospitals(string searchByName = null, int? cityId = null, int? areaId = null, int? specialistId = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _hospitalBLL.GetAllHospitalsAsync(lang, cityId, areaId, searchByName, specialistId);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 2 — Get all doctors in a hospital
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalDoctors(int hospitalId, int? specialistId = null, string searchByDoctorName = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _hospitalBLL.GetHospitalDoctorsAsync(hospitalId, lang, specialistId, searchByDoctorName);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 3 — Get clinics for a specific doctor
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetClinicByDoctorId(int doctorId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _hospitalBLL.GetClinicByDoctorIdAsync(doctorId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 4 — Get doctor profile by doctorId
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetDoctorProfile(int doctorId)
        {
            var userIdStr = GetUserIdFromToken();
            var userId = int.TryParse(userIdStr, out var uid) ? uid : 0;
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorProfileByDoctorId(doctorId, userId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Get available time slots for a clinic on a specific day
        /// Same logic as GetClinicSchedualByClinicDayId — respects MaxNoOfPatients vs booked count
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetClinicTimeSlots(int healthEntityId, int dayId, DateTime? bookDate = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var date = bookDate ?? DateTime.Today;
            var response = await _hospitalBLL.GetClinicTimeSlotsAsync(healthEntityId, dayId, date, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 5 — Patient picks a DoctorWorkingDayTimeId and books the appointment
        /// Request: { DoctorId, DoctorWorkingDayTimeId, AppointmentDate, Fees, MedicalExaminationTypeID }
        /// </summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreatePatientAppointmentDto dto)
        {
            var userIdStr = GetUserIdFromToken();
            if (!int.TryParse(userIdStr, out var userId))
            {
                return Unauthorized(new BaseResponse
                {
                    MessageCode = StatusCodes.Status401Unauthorized,
                    Message = "Missing or invalid Authorization token"
                });
            }

            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.CreatePatientAppointment(dto, userId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }
    }
}
