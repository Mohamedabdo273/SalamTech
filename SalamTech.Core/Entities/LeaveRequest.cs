using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class LeaveRequest : EntityBase
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Reason { get; set; }
        public int Status { get; set; }
        public DateTime RequestedDate { get; set; }
        public int? ReviewedByUserId { get; set; }
        public string ReviewNote { get; set; }
        public DateTime? ReviewedDate { get; set; }

        public virtual Employee Employee { get; set; }
        public virtual User ReviewedByUser { get; set; }
    }
}
