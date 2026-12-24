using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PayrollSlip : EntityBase
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BaseSalary { get; set; }
        public int WorkingDays { get; set; }
        public int AbsentDays { get; set; }
        public decimal AutoDeductionAmount { get; set; }
        public decimal ExtraDeductions { get; set; }
        /// <summary>Social insurance deducted from the employee (11% of the insurance wage).</summary>
        public decimal InsuranceEmployeeShare { get; set; }
        /// <summary>Social insurance paid by the clinic on top of the salary (18.75%).</summary>
        public decimal InsuranceEmployerShare { get; set; }
        public decimal NetSalary { get; set; }
        public int Status { get; set; }
        public DateTime GeneratedDate { get; set; }
        public DateTime? PaidDate { get; set; }

        public virtual Employee Employee { get; set; }
    }
}
