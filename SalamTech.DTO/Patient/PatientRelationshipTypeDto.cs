using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.Patient
{
    public class GetPatientRelationshipTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
    }

    public class CreatePatientRelationshipTypeDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string NameAr { get; set; }
    }

    public class UpdatePatientRelationshipTypeDto
    {
        public int Id { get; set; }
        
        [MaxLength(100)]
        public string Name { get; set; }
        
        [MaxLength(100)]
        public string NameAr { get; set; }
    }
}
