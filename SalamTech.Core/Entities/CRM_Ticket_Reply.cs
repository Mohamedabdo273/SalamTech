using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class CRM_Ticket_Reply : EntityBase
    {
        public CRM_Ticket_Reply()
        {
            //HealthEntities = new HashSet<HealthEntity>();
            //Patients = new HashSet<Patient>();
        }

        public int Id { get; set; }
       public int TicketId { get; set; }
       public int AssignedToUserID { get; set; }
       public int FromUserID { get; set; }
       public int ReplyId { get; set; }
       public int Priority { get; set; }
       public int Status { get; set; }
       
       public DateTime CreateDate { get; set; }
       public string Comment { get; set; }
        
        //public virtual City City { get; set; }
        //public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        //public virtual ICollection<Patient> Patients { get; set; }
    }
}
