using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.QandA
{
    public class CreateMedicalConsultationFormDto
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string MobileNumber { get; set; }

        [Required]
        public int SpecialityId { get; set; }

        [MaxLength(500)]
        public string Symptoms { get; set; }

        [Required]
        [MaxLength(500)]
        public string Question { get; set; }
    }

    public class UpdateMedicalConsultationFormDto : CreateMedicalConsultationFormDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class GetMedicalConsultationFormDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string MobileNumber { get; set; }
        public int SpecialityId { get; set; }
        public string SpecialistName { get; set; }
        public string Symptoms { get; set; }
        public string Question { get; set; }
        public System.DateTime CreatedAt { get; set; }
    }
}
