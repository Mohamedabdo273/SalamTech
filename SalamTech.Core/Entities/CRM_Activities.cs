using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class CRM_Activities : EntityBase
    {
        public CRM_Activities()
        {
            //HealthEntities = new HashSet<HealthEntity>();
            //Patients = new HashSet<Patient>();
        }

        public int Id { get; set; }
       public int CreatedByUserID { get; set; }
       public int UserID { get; set; }
       public int CallType { get; set; }
       public int Inquiries { get; set; }
       public int CallStatus { get; set; }
       public DateTime ActivityDate { get; set; }
       public string Comment { get; set; }
        
      //  public virtual User User { get; set; }
       // public virtual User CreatedByUser { get; set; }
        //public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        //public virtual ICollection<Patient> Patients { get; set; }
    }
}
