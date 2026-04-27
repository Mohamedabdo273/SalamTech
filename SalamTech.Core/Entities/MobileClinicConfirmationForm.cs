using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class MobileClinicConfirmationForm : EntityBase
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? MobileClinicFormId { get; set; }

        // Doctor information
        public string DoctorName { get; set; }
        public int? GenderId { get; set; }
        public int? SpecialityId { get; set; }
        public int? SeniorityLevelId { get; set; }

        // Pricing
        public decimal? ConsultationFees { get; set; }

        // Store extra fees as JSON text (service/medication + amount)
        public string ExtraMedicationAndEquipmentFees { get; set; }

        // ETA
        public DateTime? EstimatedArrivalAt { get; set; }
        public string EstimatedArrivalText { get; set; }

        // Payment
        public decimal? TotalAmount { get; set; }
        public string Currency { get; set; }
        public string PayNowUrl { get; set; }
        public bool IsPaid { get; set; }
        public bool IsShow { get; set; }

        // Metadata
        public DateTime? CreatedDate { get; set; }

        public virtual User User { get; set; }
        public virtual MobileClinicForm MobileClinicForm { get; set; }
        public virtual Gender Gender { get; set; }
        public virtual Specialist Speciality { get; set; }
        public virtual SeniorityLevel SeniorityLevel { get; set; }
    }
}
