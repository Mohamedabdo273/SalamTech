using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class NursingConfirmation : EntityBase
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? NursingServiceId { get; set; }

        // Form header text
        public string Text { get; set; }

        // Patient information
        public string FullName { get; set; }
        public int? GenderId { get; set; }

        // Request Details
        public int? NumberOfDays { get; set; }
        public DateTime? FromDay { get; set; }
        public DateTime? ToDay { get; set; }
        public TimeSpan? FromHour { get; set; }
        public TimeSpan? ToHour { get; set; }

        // Service
        public string ServiceLevel { get; set; }

        // Pricing
        public decimal? FeesPerDay { get; set; }
        public decimal? TotalFees { get; set; }

        // Doctor's Equipment & Extra Medication Fees (stored as JSON: [{Service, Amount}])
        public string ExtraMedicationAndEquipmentFees { get; set; }

        // Payment
        public string PayNowUrl { get; set; }
        public bool IsPaid { get; set; }
        public bool IsShow { get; set; }

        // Metadata
        public DateTime? CreatedDate { get; set; }

        public virtual User User { get; set; }
        public virtual NursingService NursingService { get; set; }
        public virtual Gender Gender { get; set; }
    }
}
