using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.Queue
{
    public class CreateWalkInQueueTicketDto
    {
        [Required]
        public int HealthEntityId { get; set; }
        public int? HospitalDepartmentId { get; set; }
        public int? HealthEntityDoctorId { get; set; }
    }

    public class GetQueueTicketDto
    {
        public int Id { get; set; }
        public int TicketPosition { get; set; }
        public string PatientName { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public bool IsWalkIn { get; set; }
        /// <summary>The slot the patient originally booked (date and time).</summary>
        public DateTime OriginalBookingTime { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? ServiceStartTime { get; set; }
        public string DoctorName { get; set; }
        public string DepartmentName { get; set; }
    }

    public class GetQueueBoardDto
    {
        public int? CurrentlyServingTicketId { get; set; }
        public int? CurrentlyServingPosition { get; set; }
        public string CurrentlyServingPatientName { get; set; }
        public List<GetQueueTicketDto> WaitingList { get; set; } = new List<GetQueueTicketDto>();
    }

    public class GetPatientQueueStatusDto
    {
        public int TicketId { get; set; }
        public int TicketPosition { get; set; }
        public string PatientName { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public bool IsWalkIn { get; set; }
        /// <summary>The slot the patient originally booked (date and time).</summary>
        public DateTime OriginalBookingTime { get; set; }
        public DateTime? CheckInTime { get; set; }
        public DateTime? ServiceStartTime { get; set; }
        public string DoctorName { get; set; }
        public string DepartmentName { get; set; }
        public int? CurrentlyServingPosition { get; set; }
        public int PeopleAhead { get; set; }
        public int EstimatedWaitMinutes { get; set; }
    }

    public class QueueTicketActionDto
    {
        [Required]
        public int TicketId { get; set; }
    }

    public class CancelQueueTicketDto : QueueTicketActionDto
    {
        public string CancelReason { get; set; }
    }

    public class UpdateQueueSettingsDto
    {
        [Required]
        public int HealthEntityId { get; set; }
        public int? AvgServiceTimeMinutes { get; set; }
        public int? QueueGracePeriodMinutes { get; set; }
    }

    public class GetQueueBoardRequestDto
    {
        [Required]
        public int HealthEntityId { get; set; }
        public DateTime? QueueDate { get; set; }
    }
}
