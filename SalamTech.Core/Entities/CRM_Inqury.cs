using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class CRM_Inqury : EntityBase
    {
        public CRM_Inqury()
        {
            //HealthEntities = new HashSet<HealthEntity>();
            //Patients = new HashSet<Patient>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public int? Parent_InquryId { get; set; }
       
        
        public virtual CRM_Inqury Parent_Inqury { get; set; }
        //public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        //public virtual ICollection<Patient> Patients { get; set; }
    }
}
