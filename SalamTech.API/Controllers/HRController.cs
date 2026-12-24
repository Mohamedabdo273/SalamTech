using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SalamTech.BLL;
using SalamTech.DTO;
using SalamTech.DTO.HR;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [Authorize]
    [Route("api/{culture}/[controller]")]
    [ApiController]
    public class HRController : BaseController
    {
        private readonly IHRBLL _hrBLL;

        public HRController(IHRBLL hrBLL)
        {
            _hrBLL = hrBLL;
        }

        private int GetUserId()
        {
            var userIdStr = GetUserIdFromToken();
            return int.TryParse(userIdStr, out var uid) ? uid : 0;
        }

        private string GetLang()
        {
            return Request.Path.ToUriComponent().Split('/')[2] == "ar" ? "ar" : "en";
        }

        private ActionResult ToResult<T>(SalamTech.BLL.BaseReponse.IResponse<T> response)
        {
            if (response.Success)
                return Ok(response);
            if (response.MessageCode == 403 || response.MessageCode == 404)
                return StatusCode(response.MessageCode, response);
            return BadRequest(response);
        }

        // ── Employees ────────────────────────────────────────────────
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateEmployee([FromBody] CreateEmployeeDto dto)
        {
            var response = await _hrBLL.CreateEmployeeAsync(dto, GetUserId(), GetLang());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetEmployeeDto>> GetEmployees(int healthEntityId)
        {
            var response = await _hrBLL.GetEmployeesAsync(healthEntityId, GetLang());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        /// <summary>Edit the employee file (hiring and insurance data). Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> UpdateEmployee([FromBody] UpdateEmployeeDto dto)
        {
            return ToResult(await _hrBLL.UpdateEmployeeAsync(dto, GetUserId(), GetLang()));
        }

        /// <summary>إنهاء خدمة موظف — stays in the hiring register. Owner only.</summary>
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> EndEmployeeService([FromBody] EndEmployeeServiceDto dto)
        {
            return ToResult(await _hrBLL.EndEmployeeServiceAsync(dto, GetUserId(), GetLang()));
        }

        // ── Registers ────────────────────────────────────────────────
        /// <summary>دفتر التعيين. Owner only.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<List<HiringRegisterRowDto>>> GetHiringRegister(int healthEntityId)
        {
            return ToResult(await _hrBLL.GetHiringRegisterAsync(healthEntityId, GetUserId(), GetLang()));
        }

        /// <summary>سجل التأمينات الاجتماعية for a month. Owner only.</summary>
        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<SocialInsuranceRegisterDto>> GetSocialInsuranceRegister([FromQuery] GetSocialInsuranceRegisterRequestDto request)
        {
            return ToResult(await _hrBLL.GetSocialInsuranceRegisterAsync(request, GetUserId(), GetLang()));
        }

        // ── Attendance ───────────────────────────────────────────────
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CheckIn([FromBody] CheckInDto dto)
        {
            var response = await _hrBLL.CheckInAsync(dto, GetUserId());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CheckOut([FromBody] CheckOutDto dto)
        {
            var response = await _hrBLL.CheckOutAsync(dto, GetUserId());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetAttendanceDto>> GetAttendance(int employeeId)
        {
            var response = await _hrBLL.GetAttendanceAsync(employeeId);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        // ── Leave requests ───────────────────────────────────────────
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> CreateLeaveRequest([FromBody] CreateLeaveRequestDto dto)
        {
            var response = await _hrBLL.CreateLeaveRequestAsync(dto, GetUserId());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> ReviewLeaveRequest([FromBody] ReviewLeaveRequestDto dto)
        {
            var response = await _hrBLL.ReviewLeaveRequestAsync(dto, GetUserId());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetLeaveRequestDto>> GetLeaveRequests(int employeeId)
        {
            var response = await _hrBLL.GetLeaveRequestsAsync(employeeId);
            return response.Success ? Ok(response) : BadRequest(response);
        }

        // ── Payroll ──────────────────────────────────────────────────
        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> GeneratePayroll([FromBody] GeneratePayrollDto dto)
        {
            var response = await _hrBLL.GeneratePayrollAsync(dto, GetUserId());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpPost]
        public async Task<ActionResult<OperationStatues>> MarkPayrollPaid([FromBody] MarkPayrollPaidDto dto)
        {
            var response = await _hrBLL.MarkPayrollPaidAsync(dto, GetUserId());
            return response.Success ? Ok(response) : BadRequest(response);
        }

        [Route("[action]")]
        [HttpGet]
        public async Task<ActionResult<GetPayrollSlipDto>> GetPayrollSlips(int employeeId)
        {
            var response = await _hrBLL.GetPayrollSlipsAsync(employeeId);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
