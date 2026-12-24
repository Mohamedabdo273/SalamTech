using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Employee : EntityBase
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public int? UserId { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string JobTitle { get; set; }
        public string Phone { get; set; }
        public decimal BaseSalary { get; set; }
        public DateTime? HireDate { get; set; }

        // دفتر التعيين
        public string EmployeeCode { get; set; }
        public string NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        /// <summary>1 Male, 2 Female.</summary>
        public int? Gender { get; set; }
        public string Address { get; set; }
        public string Qualification { get; set; }
        /// <summary>1 Permanent, 2 Fixed term, 3 Part time, 4 Probation.</summary>
        public int? ContractType { get; set; }
        public DateTime? ContractEndDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public string TerminationReason { get; set; }

        // سجل التأمينات الاجتماعية
        public bool IsInsured { get; set; }
        public string InsuranceNumber { get; set; }
        /// <summary>الأجر التأميني — the wage contributions are computed on.</summary>
        public decimal? InsuranceSalary { get; set; }
        public DateTime? InsuranceStartDate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual User User { get; set; }
    }
}
