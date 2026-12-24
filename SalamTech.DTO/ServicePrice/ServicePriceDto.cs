using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.ServicePrice
{
    // Category ids: 1 Consultation, 2 Minor procedures, 3 Radiology & ultrasound, 4 Pain management & injections, 99 Other.

    // ── Price list (display, localized by route culture) ─────────
    public class GetServicePriceListRequestDto
    {
        [Required] public int HealthEntityId { get; set; }
        /// <summary>Null = all categories ("الكل").</summary>
        public int? CategoryId { get; set; }
        /// <summary>Matches name or description in Arabic or English.</summary>
        public string Search { get; set; }
    }

    public class GetServicePriceListDto
    {
        /// <summary>All categories with item counts (ignoring the category filter) for the filter tabs.</summary>
        public List<ServicePriceCategoryDto> Categories { get; set; }
        public List<ServicePriceItemDto> Items { get; set; }
    }

    public class ServicePriceCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Count { get; set; }
    }

    public class ServicePriceItemDto
    {
        /// <summary>"Custom" = price list entry (editable); "Schedule" = consultation fees from the doctor's schedule (read-only).</summary>
        public string Source { get; set; }
        /// <summary>ClinicServicePrice id for Custom; MedicalExaminationType id for Schedule.</summary>
        public int Id { get; set; }
        public bool IsEditable { get; set; }
        /// <summary>Null = applies to all of the doctor's clinics.</summary>
        public int? HealthEntityId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? DurationMinutes { get; set; }
        /// <summary>e.g. "20 دقيقة" / "20 min".</summary>
        public string DurationText { get; set; }
        public decimal Price { get; set; }
        public decimal? FollowUpPrice { get; set; }
    }

    // ── Manage (owner only) ───────────────────────────────────────
    public class CreateServicePriceDto
    {
        /// <summary>Clinic the doctor is managing (ownership is checked against it).</summary>
        [Required] public int HealthEntityId { get; set; }
        /// <summary>True = the entry applies to all of the doctor's clinics.</summary>
        public bool ApplyToAllClinics { get; set; }
        [Required] public int CategoryId { get; set; }
        [MaxLength(300)] public string Name { get; set; }
        [MaxLength(300)] public string NameAr { get; set; }
        [MaxLength(1000)] public string Description { get; set; }
        [MaxLength(1000)] public string DescriptionAr { get; set; }
        [Range(1, 1440)] public int? DurationMinutes { get; set; }
        [Required, Range(typeof(decimal), "0", "10000000")] public decimal Price { get; set; }
        public int SortOrder { get; set; }
    }

    public class UpdateServicePriceDto : CreateServicePriceDto
    {
        [Required] public int Id { get; set; }
    }

    public class DeleteServicePriceDto
    {
        [Required] public int Id { get; set; }
    }

    /// <summary>Both languages, for the edit form.</summary>
    public class GetServicePriceForEditDto
    {
        public int Id { get; set; }
        public int? HealthEntityId { get; set; }
        public bool ApplyToAllClinics { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public int? DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public int SortOrder { get; set; }
    }
}
