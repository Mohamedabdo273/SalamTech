using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class V_CurrentClinicPackages : EntityBase
    {
       
      
        public string Packagename { get; set; }
        
        public int PackageID { get; set; }
        public int ID { get; set; }
        public int ClinicID { get; set; }
        public int PackagePrice { get; set; }
     
        public int Month { get; set; }
        public int Year { get; set; }
        public int Extra_inclinic_patientPrice { get; set; }
        public int Extra_inclinic_patientCount { get; set; }
        public int Package_inclinic_patient { get; set; }
        public int Complete_inclinic_patientCount { get; set; }
        public int LastMonth_inclinic_patientCount { get; set; }
        public int Extra_teleconsultationPrice { get; set; }
        public int Extra_teleconsultationCount { get; set; }
        public int Package_teleconsultation { get; set; }
        public int Complete_teleconsultation { get; set; }
        public int Extra_inclinic_insurancePrice { get; set; }
        public int Extra_inclinic_insuranceCount { get; set; }
        public int Package_inclinic_insurance { get; set; }
        public int Complete_inclinic_insurance { get; set; }
    }

  
   


}
