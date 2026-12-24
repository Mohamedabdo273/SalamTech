using System;
using System.Collections.Generic;

namespace SalamTech.DTO.ErpDashboard
{
    // All text fields are returned in the request culture: api/ar/... → Arabic, api/en/... → English.

    // ── Dashboard ─────────────────────────────────────────────────
    public class GetErpDashboardDto
    {
        public ErpDoctorProfileDto Doctor { get; set; }
        public int SelectedHealthEntityId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public List<ErpDashboardClinicDto> Clinics { get; set; }
        public ErpDashboardStatsDto Stats { get; set; }
        public ErpDailyCashDto DailyCash { get; set; }
        public List<ErpClinicScheduleDto> Schedules { get; set; }
        /// <summary>لائحة أسعار الكشوفات of the selected clinic, from the doctor's schedule.</summary>
        public List<ErpConsultationPriceDto> ConsultationPrices { get; set; }
    }

    public class ErpConsultationPriceDto
    {
        public int ExaminationTypeId { get; set; }
        /// <summary>e.g. "كشف بالعيادة" / "Clinic appointment".</summary>
        public string Name { get; set; }
        public string Description { get; set; }
        public int? DurationMinutes { get; set; }
        /// <summary>e.g. "20 دقيقة" / "20 min".</summary>
        public string DurationText { get; set; }
        public decimal Price { get; set; }
        public decimal? FollowUpPrice { get; set; }
    }

    public class ErpDoctorProfileDto
    {
        public int DoctorId { get; set; }
        public string Name { get; set; }
        public string NickName { get; set; }
        public string Image { get; set; }
        public string SeniorityLevel { get; set; }
        public string Specialist { get; set; }
        public string Bio { get; set; }
        public string LicenseNumber { get; set; }
        public string SyndicateId { get; set; }
    }

    public class ErpDashboardClinicDto
    {
        public int HealthEntityId { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string Address { get; set; }
        public string AreaName { get; set; }
        public string CityName { get; set; }
        /// <summary>Localized one-line address: street, building, floor, clinic no., area, city.</summary>
        public string FullAddress { get; set; }
        public string Phone { get; set; }
        /// <summary>The doctor's own clinic (not part of a polyclinic/hospital).</summary>
        public bool IsOwned { get; set; }
        public decimal MonthRevenue { get; set; }
        public bool IsSelected { get; set; }
    }

    // ── Branch switcher (تبديل فرع العيادة) ───────────────────────
    public class ErpBranchDto
    {
        public int HealthEntityId { get; set; }
        public string Name { get; set; }
        public string Logo { get; set; }
        public string FullAddress { get; set; }
        /// <summary>False = clinic inside a polyclinic/hospital; ERP endpoints return 403 for it.</summary>
        public bool IsOwned { get; set; }
        /// <summary>"مملوكة لك" / "Owned by you" or "غير مملوكة" / "Not owned".</summary>
        public string OwnershipText { get; set; }
        public bool IsSelected { get; set; }
    }

    public class ErpDashboardStatsDto
    {
        /// <summary>Revenue of the selected clinic for the month.</summary>
        public decimal SelectedClinicRevenue { get; set; }
        /// <summary>All clinics: revenue − (supplier invoices + payroll + expenses).</summary>
        public decimal TotalRevenue { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        /// <summary>Items in the selected clinic at or below their minimum threshold.</summary>
        public int LowStockItemsCount { get; set; }
        /// <summary>Active employees in the selected clinic.</summary>
        public int EmployeesCount { get; set; }
    }

    public class ErpDailyCashDto
    {
        public DateTime Date { get; set; }
        public int AppointmentsCount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<ErpPaymentMethodTotalDto> PaymentMethods { get; set; }
    }

    public class ErpPaymentMethodTotalDto
    {
        public int? PaymentMethodId { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
        public decimal Amount { get; set; }
    }

    public class ErpClinicScheduleDto
    {
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public string Phone { get; set; }
        /// <summary>True for the clinic currently shown ("العيادة المعروضة حالياً").</summary>
        public bool IsSelected { get; set; }
        /// <summary>Highest total patient capacity across the clinic's working days.</summary>
        public int? DailyCapacity { get; set; }
        /// <summary>Localized day names, week order, e.g. ["السبت","الإثنين","الأربعاء"].</summary>
        public List<string> WorkingDays { get; set; }
        /// <summary>e.g. "السبت • الإثنين • الأربعاء" / "Saturday • Monday • Wednesday".</summary>
        public string WorkingDaysText { get; set; }
        /// <summary>Earliest start / latest end across all days, 24h "HH:mm".</summary>
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        /// <summary>e.g. "05:00 مساءً - 10:30 مساءً" / "05:00 PM - 10:30 PM".</summary>
        public string WorkingHoursText { get; set; }
        public List<ErpScheduleDayDto> Days { get; set; }
    }

    public class ErpScheduleDayDto
    {
        public int DayId { get; set; }
        public string DayName { get; set; }
        /// <summary>Localized hours of this day, e.g. "05:00 مساءً - 10:30 مساءً".</summary>
        public string WorkingHoursText { get; set; }
        public int? Capacity { get; set; }
        public List<ErpScheduleSlotDto> Slots { get; set; }
    }

    public class ErpScheduleSlotDto
    {
        /// <summary>24h "HH:mm".</summary>
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        /// <summary>Localized 12h, e.g. "05:00 مساءً".</summary>
        public string TimeFromText { get; set; }
        public string TimeToText { get; set; }
        public int? MaxNoOfPatients { get; set; }
        public string ExaminationType { get; set; }
        public decimal Fees { get; set; }
        public decimal? FollowUpFees { get; set; }
        public int? DurationMinutes { get; set; }
    }

    // ── Consumption log ───────────────────────────────────────────
    public class GetErpConsumptionLogRequestDto
    {
        /// <summary>Null = all of the doctor's clinics.</summary>
        public int? HealthEntityId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class GetErpConsumptionLogDto
    {
        public int TotalCount { get; set; }
        public List<ErpConsumptionLogItemDto> Items { get; set; }
    }

    public class ErpConsumptionLogItemDto
    {
        public int Id { get; set; }
        public DateTime MovementDate { get; set; }
        public int? PatientId { get; set; }
        public string PatientName { get; set; }
        public int InventoryItemId { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public string DispensedBy { get; set; }
        /// <summary>"رقم الروشتة".</summary>
        public string PrescriptionNumber { get; set; }
        public string Notes { get; set; }
    }
}
