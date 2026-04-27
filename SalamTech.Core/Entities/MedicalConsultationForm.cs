using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class MedicalConsultationForm : EntityBase
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public int SpecialityId { get; set; }
        public string Symptoms { get; set; }
        public string Question { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property
        public virtual User User { get; set; }
    }
}
