using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class CRM_Tickets : EntityBase
    {
        public CRM_Tickets()
        {
            //HealthEntities = new HashSet<HealthEntity>();
            //Patients = new HashSet<Patient>();
        }

        public int Id { get; set; }
       public int ActivityID { get; set; }
       public int AssignedToUserID { get; set; }
       public int Priority { get; set; }
       public int Status { get; set; }
       public int? ParentID { get; set; }
       
       public DateTime CreateDate { get; set; }
       public string Comment { get; set; }
        public int? CreatedByUserID { get; set; }

        
        //public virtual City City { get; set; }
        //public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        //public virtual ICollection<Patient> Patients { get; set; }
    }
}
