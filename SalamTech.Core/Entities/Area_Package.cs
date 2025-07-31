using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Area_Package:EntityBase
    {
        public Area_Package()
        {
            //HealthEntities = new HashSet<HealthEntity>();
           
        }

        public int Id { get; set; }
        public int AreaID { get; set; }
        public int SpecID { get; set; }
        public int PackageID { get; set; }
        public int Price { get; set; }
        public int Extra_inclinic_patientPrice { get; set; }
        public int Extra_teleconsultationPrice { get; set; }
        public int Extra_inclinic_insurance_Price { get; set; }

        //public virtual Package package { get; set; }
        //public virtual Area area { get; set; }
        ///public virtual Specialist specialist { get; set; }
   //     public virtual ICollection<HealthEntity> HealthEntities { get; set; }
        
    }
}
