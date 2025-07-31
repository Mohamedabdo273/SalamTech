using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalamTech.DTO
{
   public class ClinicPackageDTO
    {
       
        public string AreaName { get; set; }
   
        public string SpecName { get; set; }
        public string Packagename { get; set; }
        
        public int? PackageID { get; set; }
        public int PackagePrice { get; set; }
        public string DoctorMobile { get; set; }
        public string CityName { get; set; }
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



    public class GetPackageDTO
    {      
        public string AreaNameEn { get; set; }
        public string AreaNameAr { get; set; }
        public string CityNameEN { get; set; }
        public string CityNameAr { get; set; }
        public string SpecNameEn { get; set; }
        public string SpecNameAr { get; set; }
        public bool access_to_sponsored_ads { get; set; }
        public bool One_month_free_sponsored_Ads { get; set; }          
        public string PackageName { get; set; }
        public int? PackageID { get; set; }         
        public int PackagePrice { get; set; }    
        public int Extra_inclinic_patientPrice { get; set; }       
        public int inclinic_patients { get; set; }            
        public int Extra_teleconsultationPrice { get; set; }      
        public int tele_consultations { get; set; }      
        public int Extra_inclinic_insurance_Price { get; set; }       
        public int inclinic_insurance_Petients { get; set; }
      public int cashback_on_repeat_patient { get; set; }
        public string STRinclinic_patients { get; set; }
        public string STRExtra_teleconsultationPrice { get; set; }
        public string STRtele_consultations { get; set; }
        public string STRExtra_inclinic_insurance_Price { get; set; }
        public string STRinclinic_insurance_Petients { get; set; }
        public string STRcashback_on_repeat_patient { get; set; }
    }


}
