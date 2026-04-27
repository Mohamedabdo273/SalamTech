using System;
using System.Collections.Generic;

namespace SalamTech.DTO
{
    public class MobileClinicConfirmationFormDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int? MobileClinicFormId { get; set; }

        // Doctor Information
        public string DoctorName { get; set; }
        public int? GenderId { get; set; }
        public int? SpecialityId { get; set; }
        public int? SeniorityLevelId { get; set; }
        public string GenderName { get; set; }
        public string SpecialityName { get; set; }
        public string SeniorityLevelName { get; set; }

        // Pricing
        public decimal? ConsultationFees { get; set; }
        public List<MobileClinicExtraFeeItemDto> ExtraMedicationAndEquipmentFees { get; set; } = new List<MobileClinicExtraFeeItemDto>();

        // ETA
        public DateTime? EstimatedArrivalAt { get; set; }
        public string EstimatedArrivalText { get; set; }

        // Payment
        public decimal? TotalAmount { get; set; }
        public string Currency { get; set; } = "L.E";
        public string PayNowUrl { get; set; }
        public bool IsPaid { get; set; }
        public bool IsShow { get; set; }
        public string PaymentStatus { get; set; }

        // Metadata
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

    public class MobileClinicExtraFeeItemDto
    {
        public string Name { get; set; }
        public decimal? Amount { get; set; }
    }
}
