namespace SalamTech.Core.Entities;

public class MonitoringDevice
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string NameAr { get; set; }

    public string Image { get; set; }

    public decimal Price { get; set; }

    public int MonitoringDeviceLevelId { get; set; }

    public virtual MonitoringDeviceLevel MonitoringDeviceLevel { get; set; }
}
