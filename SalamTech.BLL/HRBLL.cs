using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.HR;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class HRBLL : BaseBLL, IHRBLL
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IRepository<Attendance> _attendanceRepository;
        private readonly IRepository<LeaveRequest> _leaveRequestRepository;
        private readonly IRepository<PayrollSlip> _payrollSlipRepository;
        private readonly IHealthEntityAccessService _accessService;

        public HRBLL(IUnitOfWork unitOfWork, IMapper mapper,
            IRepository<Employee> employeeRepository,
            IRepository<Attendance> attendanceRepository,
            IRepository<LeaveRequest> leaveRequestRepository,
            IRepository<PayrollSlip> payrollSlipRepository,
            IHealthEntityAccessService accessService) : base(mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _employeeRepository = employeeRepository;
            _attendanceRepository = attendanceRepository;
            _leaveRequestRepository = leaveRequestRepository;
            _payrollSlipRepository = payrollSlipRepository;
            _accessService = accessService;
        }

        /// <summary>Egyptian social insurance shares (Law 148/2019): 11% employee, 18.75% employer.</summary>
        public const decimal EmployeeInsuranceRate = 0.11m;
        public const decimal EmployerInsuranceRate = 0.1875m;

        private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static Response<T> Error<T>(int code, string message) =>
            new Response<T> { Success = false, MessageCode = code, Message = message };

        private static string Localize(string lang, string en, string ar) => lang == "ar" ? ar : en;

        private static string ValidateEmployee(CreateEmployeeDto dto, string lang)
        {
            if (string.IsNullOrWhiteSpace(dto.FullName) && string.IsNullOrWhiteSpace(dto.FullNameAr))
                return Localize(lang, "Employee name is required.", "اسم الموظف مطلوب.");
            if (dto.BaseSalary < 0 || dto.InsuranceSalary < 0)
                return Localize(lang, "Salaries cannot be negative.", "الرواتب لا يمكن أن تكون بالسالب.");
            var nationalId = Clean(dto.NationalId);
            if (nationalId != null && (nationalId.Length != 14 || !nationalId.All(char.IsDigit)))
                return Localize(lang, "The national ID must be 14 digits.", "الرقم القومي يجب أن يكون 14 رقماً.");
            if (dto.Gender != null && dto.Gender != 1 && dto.Gender != 2)
                return Localize(lang, "Invalid gender.", "النوع غير صحيح.");
            if (dto.ContractType != null && !Enum.IsDefined(typeof(EmployeeContractType), dto.ContractType.Value))
                return Localize(lang, "Invalid contract type.", "نوع العقد غير صحيح.");
            if (dto.ContractEndDate != null && dto.HireDate != null && dto.ContractEndDate < dto.HireDate)
                return Localize(lang, "The contract end date cannot be before the hire date.", "تاريخ انتهاء العقد لا يمكن أن يكون قبل تاريخ التعيين.");
            if (dto.IsInsured && Clean(dto.InsuranceNumber) == null)
                return Localize(lang, "The insurance number is required for an insured employee.", "الرقم التأميني مطلوب للموظف المؤمن عليه.");
            return null;
        }

        private static void ApplyEmployee(Employee employee, CreateEmployeeDto dto)
        {
            employee.UserId = dto.UserId;
            employee.FullName = Clean(dto.FullName) ?? Clean(dto.FullNameAr);
            employee.FullNameAr = Clean(dto.FullNameAr);
            employee.JobTitle = Clean(dto.JobTitle);
            employee.Phone = Clean(dto.Phone);
            employee.BaseSalary = dto.BaseSalary;
            employee.HireDate = dto.HireDate;
            employee.EmployeeCode = Clean(dto.EmployeeCode);
            employee.NationalId = Clean(dto.NationalId);
            employee.BirthDate = dto.BirthDate;
            employee.Gender = dto.Gender;
            employee.Address = Clean(dto.Address);
            employee.Qualification = Clean(dto.Qualification);
            employee.ContractType = dto.ContractType;
            employee.ContractEndDate = dto.ContractEndDate;
            employee.IsInsured = dto.IsInsured;
            employee.InsuranceNumber = dto.IsInsured ? Clean(dto.InsuranceNumber) : null;
            employee.InsuranceSalary = dto.IsInsured ? dto.InsuranceSalary : null;
            employee.InsuranceStartDate = dto.IsInsured ? (dto.InsuranceStartDate ?? dto.HireDate) : null;
        }

        private static GetEmployeeDto ToEmployeeDto(Employee e, string lang) => new GetEmployeeDto
        {
            Id = e.Id,
            HealthEntityId = e.HealthEntityId,
            FullName = e.FullName,
            FullNameAr = e.FullNameAr,
            JobTitle = e.JobTitle,
            Phone = e.Phone,
            BaseSalary = e.BaseSalary,
            HireDate = e.HireDate,
            IsActive = e.IsActive,
            EmployeeCode = e.EmployeeCode,
            NationalId = e.NationalId,
            BirthDate = e.BirthDate,
            Gender = e.Gender,
            Address = e.Address,
            Qualification = e.Qualification,
            ContractType = e.ContractType,
            ContractTypeName = InventoryLookupNames.ContractType(e.ContractType, lang),
            ContractEndDate = e.ContractEndDate,
            TerminationDate = e.TerminationDate,
            TerminationReason = e.TerminationReason,
            IsInsured = e.IsInsured,
            InsuranceNumber = e.InsuranceNumber,
            InsuranceSalary = e.InsuranceSalary,
            InsuranceStartDate = e.InsuranceStartDate
        };

        /// <summary>(insurance wage, employee share, employer share) for one month.</summary>
        private static (decimal Wage, decimal EmployeeShare, decimal EmployerShare) InsuranceShares(Employee employee)
        {
            if (!employee.IsInsured)
                return (0, 0, 0);
            var wage = employee.InsuranceSalary ?? employee.BaseSalary;
            return (wage, Math.Round(wage * EmployeeInsuranceRate, 2), Math.Round(wage * EmployerInsuranceRate, 2));
        }

        private static Response<T> ForbiddenResponse<T>()
        {
            return new Response<T>
            {
                Success = false,
                MessageCode = 403,
                Message = "Unauthorized: you don't have access to this employee/clinic."
            };
        }

        // ── Employees ────────────────────────────────────────────────
        public async Task<IResponse<OperationStatues>> CreateEmployeeAsync(CreateEmployeeDto dto, int userId, string lang = "ar")
        {
            var response = new Response<OperationStatues>();
            try
            {
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();

                var error = ValidateEmployee(dto, lang);
                if (error != null)
                    return Error<OperationStatues>(400, error);

                var employee = new Employee
                {
                    HealthEntityId = dto.HealthEntityId,
                    IsActive = true,
                    CreatedDate = DateTime.Now
                };
                ApplyEmployee(employee, dto);

                await _employeeRepository.AddAsync(employee);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetEmployeeDto>>> GetEmployeesAsync(int healthEntityId, string lang = "ar")
        {
            var response = new Response<List<GetEmployeeDto>>();
            try
            {
                var employees = await _employeeRepository.Where(e => e.HealthEntityId == healthEntityId && e.IsActive).ToListAsync();
                response.Data = employees.Select(e => ToEmployeeDto(e, lang)).ToList();
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        // ── Employee file (دفتر التعيين) ──────────────────────────────
        public async Task<IResponse<OperationStatues>> UpdateEmployeeAsync(UpdateEmployeeDto dto, int userId, string lang)
        {
            try
            {
                var employee = await _employeeRepository.Where(e => e.Id == dto.Id).FirstOrDefaultAsync();
                if (employee == null)
                    return Error<OperationStatues>(404, Localize(lang, "Employee not found.", "الموظف غير موجود."));
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, employee.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();

                var error = ValidateEmployee(dto, lang);
                if (error != null)
                    return Error<OperationStatues>(400, error);

                ApplyEmployee(employee, dto);
                _employeeRepository.Update(employee);
                _unitOfWork.Commit();

                return new Response<OperationStatues> { Data = new OperationStatues { Statues = true } };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                return Error<OperationStatues>(500, ErrorMessage.InternalServerError);
            }
        }

        /// <summary>إنهاء خدمة: deactivates the employee but keeps them in the hiring register.</summary>
        public async Task<IResponse<OperationStatues>> EndEmployeeServiceAsync(EndEmployeeServiceDto dto, int userId, string lang)
        {
            try
            {
                var employee = await _employeeRepository.Where(e => e.Id == dto.EmployeeId).FirstOrDefaultAsync();
                if (employee == null)
                    return Error<OperationStatues>(404, Localize(lang, "Employee not found.", "الموظف غير موجود."));
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, employee.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();
                if (!employee.IsActive)
                    return Error<OperationStatues>(400, Localize(lang, "The employee's service has already ended.", "تم إنهاء خدمة الموظف من قبل."));
                if (employee.HireDate != null && dto.TerminationDate.Date < employee.HireDate.Value.Date)
                    return Error<OperationStatues>(400, Localize(lang, "The end date cannot be before the hire date.", "تاريخ إنهاء الخدمة لا يمكن أن يكون قبل تاريخ التعيين."));

                employee.IsActive = false;
                employee.TerminationDate = dto.TerminationDate.Date;
                employee.TerminationReason = Clean(dto.TerminationReason);
                _employeeRepository.Update(employee);
                _unitOfWork.Commit();

                return new Response<OperationStatues> { Data = new OperationStatues { Statues = true } };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                return Error<OperationStatues>(500, ErrorMessage.InternalServerError);
            }
        }

        /// <summary>دفتر التعيين: every employee ever hired at the clinic, in hire order. Owner only.</summary>
        public async Task<IResponse<List<HiringRegisterRowDto>>> GetHiringRegisterAsync(int healthEntityId, int userId, string lang)
        {
            try
            {
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, healthEntityId))
                    return ForbiddenResponse<List<HiringRegisterRowDto>>();

                var employees = await _employeeRepository
                    .Where(e => e.HealthEntityId == healthEntityId)
                    .OrderBy(e => e.HireDate ?? e.CreatedDate).ThenBy(e => e.Id)
                    .ToListAsync();

                var serial = 0;
                var rows = employees.Select(e => new HiringRegisterRowDto
                {
                    Serial = ++serial,
                    EmployeeId = e.Id,
                    EmployeeCode = e.EmployeeCode,
                    FullName = lang == "ar" ? (e.FullNameAr ?? e.FullName) : (e.FullName ?? e.FullNameAr),
                    NationalId = e.NationalId,
                    BirthDate = e.BirthDate,
                    GenderName = InventoryLookupNames.Gender(e.Gender, lang),
                    Address = e.Address,
                    Qualification = e.Qualification,
                    JobTitle = e.JobTitle,
                    HireDate = e.HireDate,
                    ContractTypeName = InventoryLookupNames.ContractType(e.ContractType, lang),
                    ContractEndDate = e.ContractEndDate,
                    BaseSalary = e.BaseSalary,
                    IsInsured = e.IsInsured,
                    InsuranceNumber = e.InsuranceNumber,
                    TerminationDate = e.TerminationDate,
                    TerminationReason = e.TerminationReason,
                    IsActive = e.IsActive,
                    StatusName = e.IsActive
                        ? Localize(lang, "On duty", "على رأس العمل")
                        : Localize(lang, "Service ended", "انتهت الخدمة")
                }).ToList();

                return new Response<List<HiringRegisterRowDto>> { Data = rows };
            }
            catch (Exception)
            {
                return Error<List<HiringRegisterRowDto>>(500, ErrorMessage.InternalServerError);
            }
        }

        /// <summary>
        /// سجل التأمينات الاجتماعية for a month: employees on duty during the month with their insurance wage and shares.
        /// Uses the month's payroll slip when one was generated, otherwise the employee's current insurance data. Owner only.
        /// </summary>
        public async Task<IResponse<SocialInsuranceRegisterDto>> GetSocialInsuranceRegisterAsync(GetSocialInsuranceRegisterRequestDto request, int userId, string lang)
        {
            try
            {
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, request.HealthEntityId))
                    return ForbiddenResponse<SocialInsuranceRegisterDto>();

                var monthStart = new DateTime(request.Year, request.Month, 1);
                var monthEnd = monthStart.AddMonths(1);

                var employees = await _employeeRepository
                    .Where(e => e.HealthEntityId == request.HealthEntityId
                        && (e.HireDate == null || e.HireDate < monthEnd)
                        && (e.TerminationDate == null || e.TerminationDate >= monthStart)
                        && (e.IsActive || e.TerminationDate != null))
                    .OrderBy(e => e.HireDate ?? e.CreatedDate).ThenBy(e => e.Id)
                    .ToListAsync();

                var employeeIds = employees.Select(e => e.Id).ToList();
                var slips = await _payrollSlipRepository
                    .Where(p => employeeIds.Contains(p.EmployeeId) && p.Month == request.Month && p.Year == request.Year)
                    .Select(p => new { p.EmployeeId, p.InsuranceEmployeeShare, p.InsuranceEmployerShare })
                    .ToListAsync();

                var rows = employees.Select(e =>
                {
                    var shares = InsuranceShares(e);
                    var slip = slips.FirstOrDefault(s => s.EmployeeId == e.Id);
                    var fromPayroll = slip != null && (slip.InsuranceEmployeeShare > 0 || slip.InsuranceEmployerShare > 0);
                    var employeeShare = fromPayroll ? slip.InsuranceEmployeeShare : shares.EmployeeShare;
                    var employerShare = fromPayroll ? slip.InsuranceEmployerShare : shares.EmployerShare;
                    return new SocialInsuranceRowDto
                    {
                        EmployeeId = e.Id,
                        EmployeeCode = e.EmployeeCode,
                        FullName = lang == "ar" ? (e.FullNameAr ?? e.FullName) : (e.FullName ?? e.FullNameAr),
                        NationalId = e.NationalId,
                        JobTitle = e.JobTitle,
                        IsInsured = e.IsInsured,
                        InsuranceNumber = e.InsuranceNumber,
                        InsuranceStartDate = e.InsuranceStartDate,
                        InsuranceSalary = shares.Wage,
                        EmployeeShare = employeeShare,
                        EmployerShare = employerShare,
                        Total = employeeShare + employerShare,
                        IsFromPayroll = fromPayroll
                    };
                }).ToList();

                var insured = rows.Where(r => r.IsInsured).ToList();
                return new Response<SocialInsuranceRegisterDto>
                {
                    Data = new SocialInsuranceRegisterDto
                    {
                        HealthEntityId = request.HealthEntityId,
                        Month = request.Month,
                        Year = request.Year,
                        EmployeeRate = EmployeeInsuranceRate,
                        EmployerRate = EmployerInsuranceRate,
                        InsuredCount = insured.Count,
                        UninsuredCount = rows.Count - insured.Count,
                        TotalInsuranceSalary = insured.Sum(r => r.InsuranceSalary),
                        TotalEmployeeShare = rows.Sum(r => r.EmployeeShare),
                        TotalEmployerShare = rows.Sum(r => r.EmployerShare),
                        GrandTotal = rows.Sum(r => r.Total),
                        Rows = rows
                    }
                };
            }
            catch (Exception)
            {
                return Error<SocialInsuranceRegisterDto>(500, ErrorMessage.InternalServerError);
            }
        }

        // ── Attendance ───────────────────────────────────────────────
        public async Task<IResponse<OperationStatues>> CheckInAsync(CheckInDto dto, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                if (!await _accessService.IsSameEmployeeAsync(userId, dto.EmployeeId))
                    return ForbiddenResponse<OperationStatues>();

                var today = DateTime.Today;
                var attendance = await _attendanceRepository.GetAsync(a => a.EmployeeId == dto.EmployeeId && a.AttendanceDate == today);
                if (attendance == null)
                {
                    attendance = new Attendance
                    {
                        EmployeeId = dto.EmployeeId,
                        AttendanceDate = today,
                        CheckInTime = DateTime.Now,
                        CreatedDate = DateTime.Now
                    };
                    await _attendanceRepository.AddAsync(attendance);
                }
                else
                {
                    attendance.CheckInTime = DateTime.Now;
                    _attendanceRepository.Update(attendance);
                }

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> CheckOutAsync(CheckOutDto dto, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                if (!await _accessService.IsSameEmployeeAsync(userId, dto.EmployeeId))
                    return ForbiddenResponse<OperationStatues>();

                var today = DateTime.Today;
                var attendance = await _attendanceRepository.GetAsync(a => a.EmployeeId == dto.EmployeeId && a.AttendanceDate == today);
                if (attendance == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                attendance.CheckOutTime = DateTime.Now;
                _attendanceRepository.Update(attendance);

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetAttendanceDto>>> GetAttendanceAsync(int employeeId)
        {
            var response = new Response<List<GetAttendanceDto>>();
            try
            {
                var records = await _attendanceRepository
                    .Where(a => a.EmployeeId == employeeId)
                    .Include(a => a.Employee)
                    .OrderByDescending(a => a.AttendanceDate)
                    .ToListAsync();

                response.Data = records.Select(a => new GetAttendanceDto
                {
                    Id = a.Id,
                    EmployeeId = a.EmployeeId,
                    EmployeeName = a.Employee?.FullName,
                    AttendanceDate = a.AttendanceDate,
                    CheckInTime = a.CheckInTime,
                    CheckOutTime = a.CheckOutTime
                }).ToList();
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        // ── Leave requests ───────────────────────────────────────────
        public async Task<IResponse<OperationStatues>> CreateLeaveRequestAsync(CreateLeaveRequestDto dto, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                if (!await _accessService.IsSameEmployeeAsync(userId, dto.EmployeeId))
                    return ForbiddenResponse<OperationStatues>();

                var leaveRequest = new LeaveRequest
                {
                    EmployeeId = dto.EmployeeId,
                    FromDate = dto.FromDate,
                    ToDate = dto.ToDate,
                    Reason = dto.Reason,
                    Status = (int)LeaveRequestStatus.Pending,
                    RequestedDate = DateTime.Now
                };

                await _leaveRequestRepository.AddAsync(leaveRequest);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> ReviewLeaveRequestAsync(ReviewLeaveRequestDto dto, int reviewerUserId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var leaveRequest = await _leaveRequestRepository
                    .Where(l => l.Id == dto.LeaveRequestId)
                    .Include(l => l.Employee)
                    .FirstOrDefaultAsync();

                if (leaveRequest == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                if (leaveRequest.Employee == null || !await _accessService.IsOwnerOfHealthEntityAsync(reviewerUserId, leaveRequest.Employee.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();

                leaveRequest.Status = dto.Approve ? (int)LeaveRequestStatus.Approved : (int)LeaveRequestStatus.Rejected;
                leaveRequest.ReviewedByUserId = reviewerUserId > 0 ? reviewerUserId : null;
                leaveRequest.ReviewNote = dto.ReviewNote;
                leaveRequest.ReviewedDate = DateTime.Now;
                _leaveRequestRepository.Update(leaveRequest);

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetLeaveRequestDto>>> GetLeaveRequestsAsync(int employeeId)
        {
            var response = new Response<List<GetLeaveRequestDto>>();
            try
            {
                var requests = await _leaveRequestRepository
                    .Where(l => l.EmployeeId == employeeId)
                    .Include(l => l.Employee)
                    .OrderByDescending(l => l.RequestedDate)
                    .ToListAsync();

                response.Data = requests.Select(l => new GetLeaveRequestDto
                {
                    Id = l.Id,
                    EmployeeId = l.EmployeeId,
                    EmployeeName = l.Employee?.FullName,
                    FromDate = l.FromDate,
                    ToDate = l.ToDate,
                    Reason = l.Reason,
                    Status = l.Status,
                    StatusName = ((LeaveRequestStatus)l.Status).ToString(),
                    RequestedDate = l.RequestedDate,
                    ReviewNote = l.ReviewNote
                }).ToList();
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        // ── Payroll ──────────────────────────────────────────────────

        /// <summary>
        /// Working days = every day in the month except Fridays (weekly day off),
        /// capped at "today" if the requested month hasn't finished yet.
        /// </summary>
        private static List<DateTime> GetWorkingDaysOfMonth(int month, int year)
        {
            var monthStart = new DateTime(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);
            var cappedEnd = monthEnd > DateTime.Today ? DateTime.Today : monthEnd;

            var days = new List<DateTime>();
            for (var day = monthStart; day <= cappedEnd; day = day.AddDays(1))
            {
                if (day.DayOfWeek != DayOfWeek.Friday)
                    days.Add(day);
            }
            return days;
        }

        public async Task<IResponse<OperationStatues>> GeneratePayrollAsync(GeneratePayrollDto dto, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var employee = _employeeRepository.GetById(dto.EmployeeId);
                if (employee == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, employee.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();

                var existing = await _payrollSlipRepository.GetAsync(p => p.EmployeeId == dto.EmployeeId && p.Month == dto.Month && p.Year == dto.Year);
                if (existing != null)
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = ErrorMessage.InternalServerError;
                    return response;
                }

                // ── Automatic absence-based deduction ──────────────────
                var workingDays = GetWorkingDaysOfMonth(dto.Month, dto.Year);
                var monthStart = new DateTime(dto.Year, dto.Month, 1);
                var monthEnd = monthStart.AddMonths(1).AddDays(-1);

                var attendedDays = (await _attendanceRepository
                        .Where(a => a.EmployeeId == dto.EmployeeId
                            && a.AttendanceDate >= monthStart && a.AttendanceDate <= monthEnd
                            && a.CheckInTime != null)
                        .ToListAsync())
                    .Select(a => a.AttendanceDate.Date)
                    .ToHashSet();

                var approvedLeaves = await _leaveRequestRepository
                    .Where(l => l.EmployeeId == dto.EmployeeId
                        && l.Status == (int)LeaveRequestStatus.Approved
                        && l.FromDate <= monthEnd && l.ToDate >= monthStart)
                    .ToListAsync();

                int absentDays = workingDays.Count(day =>
                    !attendedDays.Contains(day) &&
                    !approvedLeaves.Any(l => day >= l.FromDate.Date && day <= l.ToDate.Date));

                var dailyRate = workingDays.Count > 0 ? employee.BaseSalary / workingDays.Count : 0;
                var autoDeduction = Math.Round(absentDays * dailyRate, 2);

                var insurance = InsuranceShares(employee);
                var netSalary = employee.BaseSalary - autoDeduction - dto.ExtraDeductions - insurance.EmployeeShare;

                await _payrollSlipRepository.AddAsync(new PayrollSlip
                {
                    EmployeeId = dto.EmployeeId,
                    Month = dto.Month,
                    Year = dto.Year,
                    BaseSalary = employee.BaseSalary,
                    WorkingDays = workingDays.Count,
                    AbsentDays = absentDays,
                    AutoDeductionAmount = autoDeduction,
                    ExtraDeductions = dto.ExtraDeductions,
                    InsuranceEmployeeShare = insurance.EmployeeShare,
                    InsuranceEmployerShare = insurance.EmployerShare,
                    NetSalary = netSalary,
                    Status = (int)PayrollSlipStatus.Draft,
                    GeneratedDate = DateTime.Now
                });

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> MarkPayrollPaidAsync(MarkPayrollPaidDto dto, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var slip = await _payrollSlipRepository
                    .Where(p => p.Id == dto.PayrollSlipId)
                    .Include(p => p.Employee)
                    .FirstOrDefaultAsync();

                if (slip == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.NoData;
                    return response;
                }

                if (slip.Employee == null || !await _accessService.IsOwnerOfHealthEntityAsync(userId, slip.Employee.HealthEntityId))
                    return ForbiddenResponse<OperationStatues>();

                slip.Status = (int)PayrollSlipStatus.Paid;
                slip.PaidDate = DateTime.Now;
                _payrollSlipRepository.Update(slip);

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetPayrollSlipDto>>> GetPayrollSlipsAsync(int employeeId)
        {
            var response = new Response<List<GetPayrollSlipDto>>();
            try
            {
                var slips = await _payrollSlipRepository
                    .Where(p => p.EmployeeId == employeeId)
                    .Include(p => p.Employee)
                    .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month)
                    .ToListAsync();

                response.Data = slips.Select(p => new GetPayrollSlipDto
                {
                    Id = p.Id,
                    EmployeeId = p.EmployeeId,
                    EmployeeName = p.Employee?.FullName,
                    Month = p.Month,
                    Year = p.Year,
                    BaseSalary = p.BaseSalary,
                    WorkingDays = p.WorkingDays,
                    AbsentDays = p.AbsentDays,
                    AutoDeductionAmount = p.AutoDeductionAmount,
                    ExtraDeductions = p.ExtraDeductions,
                    InsuranceEmployeeShare = p.InsuranceEmployeeShare,
                    InsuranceEmployerShare = p.InsuranceEmployerShare,
                    TotalDeductions = p.AutoDeductionAmount + p.ExtraDeductions + p.InsuranceEmployeeShare,
                    NetSalary = p.NetSalary,
                    Status = p.Status,
                    StatusName = ((PayrollSlipStatus)p.Status).ToString(),
                    GeneratedDate = p.GeneratedDate,
                    PaidDate = p.PaidDate
                }).ToList();
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
    }
}
