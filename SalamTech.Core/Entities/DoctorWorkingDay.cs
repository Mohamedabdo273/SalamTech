using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class DoctorWorkingDay : EntityBase
    {
        public DoctorWorkingDay()
        {
            DoctorWorkingDayTimes = new HashSet<DoctorWorkingDayTime>();
        }

        public int Id { get; set; }
        public int? DoctorMedicalExaminationTypeId { get; set; }
        public int? HealthEntityDoctorId { get; set; }
        public int? DayId { get; set; }
       
        public bool Inactive { get; set; }
        public DateTime? WorkingDate { get; set; }

        public virtual Day Day { get; set; }
        public virtual DoctorMedicalExaminationType DoctorMedicalExaminationType { get; set; }
        public virtual HealthEntityDoctor HealthEntityDoctor { get; set; }
        public virtual ICollection<DoctorWorkingDayTime> DoctorWorkingDayTimes { get; set; }
    }
}
