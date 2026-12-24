using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.Accounting
{
    public class CreateExpenseDto
    {
        [Required] public int HealthEntityId { get; set; }
        [Required] public string Category { get; set; }
        [Required] public decimal Amount { get; set; }
        public DateTime? ExpenseDate { get; set; }
        public string Description { get; set; }
        /// <summary>رقم الإيصال / إذن صرف النقدية (optional).</summary>
        [MaxLength(100)] public string ReceiptNumber { get; set; }
        /// <summary>1 Bank transfer, 2 Cash, 3 Cheque (optional).</summary>
        public int? PaymentMethodId { get; set; }
    }

    public class GetExpenseDto
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
        public string ReceiptNumber { get; set; }
        public int? PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; }
    }

    public class GetFinancialSummaryRequestDto
    {
        [Required] public int HealthEntityId { get; set; }
        [Required] public int Month { get; set; }
        [Required] public int Year { get; set; }
    }

    public class GetFinancialSummaryDto
    {
        public int HealthEntityId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public decimal AppointmentRevenue { get; set; }
        /// <summary>Cash receipts (أذون استلام النقدية).</summary>
        public decimal OtherRevenue { get; set; }
        public decimal TotalRevenue { get; set; }

        public decimal SupplierExpenses { get; set; }
        public decimal PayrollExpenses { get; set; }
        public decimal OtherExpenses { get; set; }
        public decimal TotalExpenses { get; set; }

        public decimal NetProfit { get; set; }
    }

    // ── إذن استلام نقدية (سند قبض) ─────────────────────────────────
    public class CreateCashReceiptDto
    {
        [Required] public int HealthEntityId { get; set; }
        /// <summary>Manual voucher number; generated ("CR-2026-0001") when empty.</summary>
        [MaxLength(100)] public string ReceiptNumber { get; set; }
        public DateTime? ReceiptDate { get; set; }
        /// <summary>البند.</summary>
        [Required, MaxLength(200)] public string Category { get; set; }
        [Required, Range(typeof(decimal), "0.01", "100000000")] public decimal Amount { get; set; }
        [MaxLength(300)] public string ReceivedFrom { get; set; }
        /// <summary>1 Bank transfer, 2 Cash, 3 Cheque.</summary>
        public int? PaymentMethodId { get; set; }
        [MaxLength(1000)] public string Description { get; set; }
    }

    public class GetCashReceiptsRequestDto
    {
        [Required] public int HealthEntityId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class GetCashReceiptDto
    {
        public int Id { get; set; }
        public int HealthEntityId { get; set; }
        public string ReceiptNumber { get; set; }
        public DateTime ReceiptDate { get; set; }
        public string Category { get; set; }
        public decimal Amount { get; set; }
        public string ReceivedFrom { get; set; }
        public int? PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; }
        public string Description { get; set; }
        public string CreatedByName { get; set; }
    }
}
