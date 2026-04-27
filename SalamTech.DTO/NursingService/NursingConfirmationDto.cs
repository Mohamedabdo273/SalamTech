using System;
using System.Collections.Generic;

namespace SalamTech.DTO
{
    public class NursingConfirmationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int? NursingServiceId { get; set; }

        public string Text { get; set; }
        public string FullName { get; set; }
        public int? GenderId { get; set; }
        public string GenderName { get; set; }

        public int? NumberOfDays { get; set; }
        public DateTime? FromDay { get; set; }
        public DateTime? ToDay { get; set; }
        public TimeSpan? FromHour { get; set; }
        public TimeSpan? ToHour { get; set; }

        public string ServiceLevel { get; set; }
        public decimal? FeesPerDay { get; set; }
        public decimal? TotalFees { get; set; }

        public List<NursingConfirmationExtraFeeItemDto> ExtraMedicationAndEquipmentFees { get; set; } = new List<NursingConfirmationExtraFeeItemDto>();

        public string PayNowUrl { get; set; }
        public bool IsPaid { get; set; }
        public bool IsShow { get; set; }
        public string PaymentStatus { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }

    public class NursingConfirmationExtraFeeItemDto
    {
        public string Name { get; set; }
        public decimal? Amount { get; set; }
    }
}
