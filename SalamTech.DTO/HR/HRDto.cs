using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.HR
{
    // ── Employees ─────────────────────────────────────────────────
    public class CreateEmployeeDto
    {
        [Required] public int HealthEntityId { get; set; }
        public int? UserId { get; set; }
        [Required] public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string JobTitle { get; set; }
        public string Phone { get; set; }
        public decimal BaseSalary { get; set; }
        public DateTime? HireDate { get; set; }

        // دفتر التعيين
        [MaxLength(50)] public string EmployeeCode { get; set; }
        [MaxLength(20)] public string NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        /// <summary>1 Male, 2 Female.</summary>
        public int? Gender { get; set; }
        [MaxLength(500)] public string Address { get; set; }
        [MaxLength(300)] public string Qualification { get; set; }
        /// <summary>1 Permanent, 2 Fixed term, 3 Part time, 4 Probation.</summary>
        public int? ContractType { get; set; }
        public DateTime? ContractEndDate { get; set; }

        // التأمينات الاجتماعية
        public bool IsInsured { get; set; }
        [MaxLength(50)] public string InsuranceNumber { get; set; }
        /// <summary>الأجر التأميني; defaults to the base salary.</summary>
        public decimal? InsuranceSalary { get; set; }
        public DateTime? InsuranceStartDate { get; set; }
    }

    public class UpdateEmployeeDto : CreateEmployeeDto
    {
        [Required] public int Id { get; set; }
    }

    /// <summary>إنهاء خدمة — keeps the employee in the hiring register with the end date.</summary>
    public class EndEmployeeServiceDto
    {
        [Required] public int EmployeeId { get; set; }
        [Required] public DateTime TerminationDate { get; set; }
        [MaxLength(500)] public string TerminationReason { get; set; }
    }

    public class GetEmployeeDto
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string JobTitle { get; set; }
        public string Phone { get; set; }
        public decimal BaseSalary { get; set; }
        public DateTime? HireDate { get; set; }
        public bool IsActive { get; set; }
        public string EmployeeCode { get; set; }
        public string NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Gender { get; set; }
        public string Address { get; set; }
        public string Qualification { get; set; }
        public int? ContractType { get; set; }
        public string ContractTypeName { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string TerminationReason { get; set; }
        public bool IsInsured { get; set; }
        public string InsuranceNumber { get; set; }
        public decimal? InsuranceSalary { get; set; }
        public DateTime? InsuranceStartDate { get; set; }
    }

    // ── Attendance ────────────────────────────────────────────────
    public class CheckInDto
    {
        [Required] public int EmployeeId { get; set; }
    }

    public class CheckOutDto
    {
        [Required] public int EmployeeId { get; set; }
    }

    public class GetAttendanceDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
    }

    // ── Leave requests ────────────────────────────────────────────
    public class CreateLeaveRequestDto
    {
        [Required] public int EmployeeId { get; set; }
        [Required] public DateTime FromDate { get; set; }
        [Required] public DateTime ToDate { get; set; }
        public string Reason { get; set; }
    }

    public class ReviewLeaveRequestDto
    {
        [Required] public int LeaveRequestId { get; set; }
        [Required] public bool Approve { get; set; }
        public string ReviewNote { get; set; }
    }

    public class GetLeaveRequestDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public DateTime RequestedDate { get; set; }
        public string ReviewNote { get; set; }
    }

    // ── Payroll ───────────────────────────────────────────────────
    public class GeneratePayrollDto
    {
        [Required] public int EmployeeId { get; set; }
        [Required] public int Month { get; set; }
        [Required] public int Year { get; set; }
        /// <summary>Extra manual deduction on top of the automatically-computed absence deduction (e.g. a penalty).</summary>
        public decimal ExtraDeductions { get; set; }
    }

    public class MarkPayrollPaidDto
    {
        [Required] public int PayrollSlipId { get; set; }
    }

    public class GetPayrollSlipDto
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BaseSalary { get; set; }
        public int WorkingDays { get; set; }
        public int AbsentDays { get; set; }
        public decimal AutoDeductionAmount { get; set; }
        public decimal ExtraDeductions { get; set; }
        public decimal InsuranceEmployeeShare { get; set; }
        public decimal InsuranceEmployerShare { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public DateTime GeneratedDate { get; set; }
        public DateTime? PaidDate { get; set; }
    }

    // ── دفتر التعيين (Hiring register) ─────────────────────────────
    public class HiringRegisterRowDto
    {
        /// <summary>Serial in hire-date order (م).</summary>
        public int Serial { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public string GenderName { get; set; }
        public string Address { get; set; }
        public string Qualification { get; set; }
        public string JobTitle { get; set; }
        public DateTime? HireDate { get; set; }
        public string ContractTypeName { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public decimal BaseSalary { get; set; }
        public bool IsInsured { get; set; }
        public string InsuranceNumber { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string TerminationReason { get; set; }
        public bool IsActive { get; set; }
        public string StatusName { get; set; }
    }

    // ── سجل التأمينات الاجتماعية (Social insurance register) ───────
    public class GetSocialInsuranceRegisterRequestDto
    {
        [Required] public int HealthEntityId { get; set; }
        [Required, Range(1, 12)] public int Month { get; set; }
        [Required] public int Year { get; set; }
    }

    public class SocialInsuranceRegisterDto
    {
        public int HealthEntityId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        /// <summary>e.g. 0.11.</summary>
        public decimal EmployeeRate { get; set; }
        /// <summary>e.g. 0.1875.</summary>
        public decimal EmployerRate { get; set; }
        public int InsuredCount { get; set; }
        public int UninsuredCount { get; set; }
        public decimal TotalInsuranceSalary { get; set; }
        public decimal TotalEmployeeShare { get; set; }
        public decimal TotalEmployerShare { get; set; }
        public decimal GrandTotal { get; set; }
        public List<SocialInsuranceRowDto> Rows { get; set; }
    }

    public class SocialInsuranceRowDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public string NationalId { get; set; }
        public string JobTitle { get; set; }
        public bool IsInsured { get; set; }
        public string InsuranceNumber { get; set; }
        public DateTime? InsuranceStartDate { get; set; }
        public decimal InsuranceSalary { get; set; }
        public decimal EmployeeShare { get; set; }
        public decimal EmployerShare { get; set; }
        public decimal Total { get; set; }
        /// <summary>True when the amounts come from the month's generated payroll slip.</summary>
        public bool IsFromPayroll { get; set; }
    }
}
