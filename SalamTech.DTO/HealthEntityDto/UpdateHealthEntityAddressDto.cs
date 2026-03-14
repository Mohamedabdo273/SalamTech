using System.Collections.Generic;

namespace SalamTech.DTO.HealthEntityDto
{
    public class UpdateHealthEntityAddressDto
    {
        public long Id { get; set; }
        public string Address { get; set; }
    }

    public class UpdateHealthEntityAddressResultDto
    {
        public long Id { get; set; }
        public bool IsUpdated { get; set; }
        public string Message { get; set; }
    }

    public class UpdateHealthEntityAddressExcelResultDto
    {
        public List<UpdateHealthEntityAddressResultDto> Results { get; set; } = new List<UpdateHealthEntityAddressResultDto>();
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
    }
}
