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

    public class UpdateDoctorHealthEntityAddressDto
    {
        public int RowNumber { get; set; }
        public string SyndicateId { get; set; }
        public string HealthEntityNameEN { get; set; }
        public string HealthEntityNameAR { get; set; }
        public string CityNameAR { get; set; }
        public string AreaNameAR { get; set; }
        public string Street { get; set; }
        public string Landmark { get; set; }
        public string BlockNo { get; set; }
        public string FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public string AddressFull { get; set; }
    }

    public class UpdateDoctorHealthEntityAddressResultDto
    {
        public int RowNumber { get; set; }
        public int? DoctorId { get; set; }
        public int? HealthEntityId { get; set; }
        public bool IsUpdated { get; set; }
        public string Message { get; set; }
    }

    public class UpdateDoctorHealthEntityAddressExcelResultDto
    {
        public List<UpdateDoctorHealthEntityAddressResultDto> Results { get; set; } = new List<UpdateDoctorHealthEntityAddressResultDto>();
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

    public class UpdateHealthEntityCityAreaDto
    {
        public long Id { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
    }

    public class UpdateHealthEntityCityAreaResultDto
    {
        public long Id { get; set; }
        public bool IsUpdated { get; set; }
        public string Message { get; set; }
    }

    public class UpdateHealthEntityCityAreaExcelResultDto
    {
        public List<UpdateHealthEntityCityAreaResultDto> Results { get; set; } = new List<UpdateHealthEntityCityAreaResultDto>();
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
    }
}
