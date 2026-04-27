namespace SalamTech.Core.Entities;
using System;
public class MonitoringDeviceRequest
{
    public int Id { get; set; }

    public string Text { get; set; }

    public string FullName { get; set; }

    public string MobileNumber { get; set; }

    // Address Details
    public string BuildingNumber { get; set; }

    public string StreetName { get; set; }

    public string FloorNumber { get; set; }

    public string ApartmentNumber { get; set; }

    public int CityId { get; set; }

    public int AreaId { get; set; }

    public virtual City City { get; set; }

    public virtual Area Area { get; set; }

    // Request Details
    public int NumberOfDays { get; set; }

    public string? FromDate { get; set; }

    public string? ToDate { get; set; }

    public string Hours { get; set; }

    public string FromTime { get; set; }

    public string ToTime { get; set; }

    public int UserId { get; set; }

    public int MonitoringDeviceId { get; set; }

    public virtual MonitoringDevice MonitoringDevice { get; set; }
}
