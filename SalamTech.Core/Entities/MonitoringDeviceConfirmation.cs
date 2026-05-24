using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class MonitoringDeviceConfirmation : EntityBase
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int? MonitoringDeviceRequestId { get; set; }
        public int? MonitoringDeviceLevelId { get; set; }

        // Form header text
        public string Text { get; set; }

        // Doctor/agent information
        public string DoctorOrAgentName { get; set; }

        // Monitoring service information
        public string MonitoringDevicesLevel { get; set; }

        // Request details
        public int? NumberOfDays { get; set; }
        public DateTime? FromDay { get; set; }
        public DateTime? ToDay { get; set; }
        public TimeSpan? FromHour { get; set; }
        public TimeSpan? ToHour { get; set; }

        // Pricing
        public decimal? FeesPerDay { get; set; }
        public decimal? TotalFees { get; set; }

        // Payment
        public string PayNowUrl { get; set; }
        public bool IsPaid { get; set; }
        public bool IsShow { get; set; }

        // Metadata
        public DateTime? CreatedDate { get; set; }

        public virtual User User { get; set; }
        public virtual MonitoringDeviceRequest MonitoringDeviceRequest { get; set; }
        public virtual MonitoringDeviceLevel MonitoringDeviceLevel { get; set; }
    }
}
