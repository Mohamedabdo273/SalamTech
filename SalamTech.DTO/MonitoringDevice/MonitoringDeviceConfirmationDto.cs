using System;

namespace SalamTech.DTO
{
    public class MonitoringDeviceConfirmationDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }

        public int? MonitoringDeviceRequestId { get; set; }
        public int? MonitoringDeviceId { get; set; }
        public string MonitoringDeviceName { get; set; }

        public int? MonitoringDeviceLevelId { get; set; }
        public string MonitoringDeviceLevelName { get; set; }

        public string Text { get; set; }
        public string DoctorOrAgentName { get; set; }
        public string MonitoringDevicesLevel { get; set; }

        public int? NumberOfDays { get; set; }
        public string FromDay { get; set; }
        public string ToDay { get; set; }
        public string FromHour { get; set; }
        public string ToHour { get; set; }

        public decimal? FeesPerDay { get; set; }
        public decimal? TotalFees { get; set; }

        public string PayNowUrl { get; set; }
        public bool IsPaid { get; set; }
        public bool IsShow { get; set; }
        public string PaymentStatus { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
