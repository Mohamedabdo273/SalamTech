using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientEmr : EntityBase
    {
        public PatientEmr()
        {
            PatientEmrdetails = new HashSet<PatientEmrdetail>();
            PatientEmrdocuments = new HashSet<PatientEmrdocument>();
        }

        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Instructions { get; set; }

        public virtual PatientAppointment Appointment { get; set; }
        public virtual ICollection<PatientEmrdetail> PatientEmrdetails { get; set; }
        public virtual ICollection<PatientEmrdocument> PatientEmrdocuments { get; set; }
    }
}
