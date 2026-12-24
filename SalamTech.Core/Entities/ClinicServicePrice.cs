using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    /// <summary>ERP price list entry (لائحة أسعار الكشوفات والتدخلات الجراحية).</summary>
    public partial class ClinicServicePrice : EntityBase
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        /// <summary>Null = applies to all of the doctor's clinics.</summary>
        public int? HealthEntityId { get; set; }
        public int Category { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string Description { get; set; }
        public string DescriptionAr { get; set; }
        public int? DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public int? CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual HealthEntity HealthEntity { get; set; }
    }
}
