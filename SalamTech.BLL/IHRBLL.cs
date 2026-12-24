using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.HR;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IHRBLL
    {
        // Employees
        Task<IResponse<OperationStatues>> CreateEmployeeAsync(CreateEmployeeDto dto, int userId, string lang = "ar");
        Task<IResponse<List<GetEmployeeDto>>> GetEmployeesAsync(int healthEntityId, string lang = "ar");
        Task<IResponse<OperationStatues>> UpdateEmployeeAsync(UpdateEmployeeDto dto, int userId, string lang);
        Task<IResponse<OperationStatues>> EndEmployeeServiceAsync(EndEmployeeServiceDto dto, int userId, string lang);

        // Registers
        Task<IResponse<List<HiringRegisterRowDto>>> GetHiringRegisterAsync(int healthEntityId, int userId, string lang);
        Task<IResponse<SocialInsuranceRegisterDto>> GetSocialInsuranceRegisterAsync(GetSocialInsuranceRegisterRequestDto request, int userId, string lang);

        // Attendance
        Task<IResponse<OperationStatues>> CheckInAsync(CheckInDto dto, int userId);
        Task<IResponse<OperationStatues>> CheckOutAsync(CheckOutDto dto, int userId);
        Task<IResponse<List<GetAttendanceDto>>> GetAttendanceAsync(int employeeId);

        // Leave requests
        Task<IResponse<OperationStatues>> CreateLeaveRequestAsync(CreateLeaveRequestDto dto, int userId);
        Task<IResponse<OperationStatues>> ReviewLeaveRequestAsync(ReviewLeaveRequestDto dto, int reviewerUserId);
        Task<IResponse<List<GetLeaveRequestDto>>> GetLeaveRequestsAsync(int employeeId);

        // Payroll
        Task<IResponse<OperationStatues>> GeneratePayrollAsync(GeneratePayrollDto dto, int userId);
        Task<IResponse<OperationStatues>> MarkPayrollPaidAsync(MarkPayrollPaidDto dto, int userId);
        Task<IResponse<List<GetPayrollSlipDto>>> GetPayrollSlipsAsync(int employeeId);
    }
}
