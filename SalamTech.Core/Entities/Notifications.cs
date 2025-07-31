using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Notifications : EntityBase
    {
        public Notifications()
        {

        }

        public int Id { get; set; }
        public int UserID { get; set; }
        public string Message { get; set; }
        public DateTime SentDate { get; set; }
        public bool IsSeen { get; set; }
        public string Title { get; set; }

        // public virtual City City { get; set; }
        // public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        //public virtual ICollection<Patient> Patients { get; set; }
    }
}
