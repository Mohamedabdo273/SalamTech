using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Package:EntityBase
    {
        public Package()
        {
           // HealthEntities = new HashSet<HealthEntity>();
           // area_Packages = new HashSet<Area_Package>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
      
        public int inclinic_patients { get; set; }
        public int tele_consultations { get; set; }
        public int inclinic_insurance_Petients { get; set; }
        public bool access_to_sponsored_ads { get; set; }
        public bool One_month_free_sponsored_Ads { get; set; }
        public int cashback_on_repeat_patient { get; set; }
 
        
      //  public virtual ICollection<HealthEntity> HealthEntities { get; set; }*9**********************
       // public virtual ICollection<Area_Package> area_Packages { get; set; }
    }
}
