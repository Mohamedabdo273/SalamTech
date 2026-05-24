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

    public class UpdateHealthEntityNameDto
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }

    public class UpdateHealthEntityNameResultDto
    {
        public long Id { get; set; }
        public bool IsUpdated { get; set; }
        public string Message { get; set; }
    }

    public class UpdateHealthEntityNameExcelResultDto
    {
        public List<UpdateHealthEntityNameResultDto> Results { get; set; } = new List<UpdateHealthEntityNameResultDto>();
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
    }
}
