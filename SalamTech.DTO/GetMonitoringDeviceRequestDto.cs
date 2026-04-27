namespace SalamTech.DTO;

public class GetMonitoringDeviceRequestDto
{
    public int Id { get; set; }

    public string Text { get; set; }

    public string FullName { get; set; }

    public string MobileNumber { get; set; }

    public string BuildingNumber { get; set; }

    public string StreetName { get; set; }

    public string FloorNumber { get; set; }

    public string ApartmentNumber { get; set; }

    public int CityId { get; set; }

    public string CityName { get; set; }

    public int AreaId { get; set; }

    public string AreaName { get; set; }

    public int NumberOfDays { get; set; }

    public string FromDate { get; set; }

    public string ToDate { get; set; }

    public string Hours { get; set; }

    public string FromTime { get; set; }

    public string ToTime { get; set; }

    public int UserId { get; set; }

    public int MonitoringDeviceId { get; set; }

    public GetMonitoringDeviceDto MonitoringDevice { get; set; }
}
