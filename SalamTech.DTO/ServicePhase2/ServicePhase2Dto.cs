using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.ServicePhase2
{
    public class CreateServicePhase2Dto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string NameAr { get; set; }
    }

    public class UpdateServicePhase2Dto : CreateServicePhase2Dto
    {
        [Required]
        public int Id { get; set; }

        public bool? Inactive { get; set; }
    }

    public class GetServicePhase2Dto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public string DisplayName { get; set; }
        public bool Inactive { get; set; }
    }
}
