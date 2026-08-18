using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.Hospital;
using SalamTech.DTO.Patient;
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
        public async Task<IActionResult> GetAllHospitals(string searchByName = null, int? cityId = null, int? areaId = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _hospitalBLL.GetAllHospitalsAsync(lang, cityId, areaId, searchByName);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 2 — Patient picks a hospital → get its clinics
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetHospitalClinics(int hospitalId)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _hospitalBLL.GetHospitalClinicListAsync(hospitalId, lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 3 — Patient picks a clinic → get its doctors (optional: filter by specialistId)
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetClinicDoctors(int clinicId, int? specialistId = null)
        {
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorByClinicId(clinicId, lang, specialistId, true);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }

        /// <summary>
        /// Step 4 — Patient picks a doctor → get their profile + schedule (working days/times + fees)
        /// </summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<IActionResult> GetDoctorProfile(int doctorId, int clinicId)
        {
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _doctorBLL.GetDoctorProfileByDoctorIdAndClinicID(doctorId, clinicId, int.Parse(userId), lang);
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
            var userId = GetUserIdFromToken();
            var lang = Request.Path.ToUriComponent().Split('/')[2];
            var response = await _patientBLL.CreatePatientAppointment(dto, int.Parse(userId), lang);
            if (response.Success) return Ok(response);
            return BadRequest(response);
        }
    }
}
