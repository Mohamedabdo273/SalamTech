using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class V_Packages : EntityBase
    {
        public V_Packages()
        {

        }

        public string AreaNameEn { get; set; }
        public string AreaNameAr { get; set; }
        public string CityNameEN { get; set; }
        public string CityNameAr { get; set; }
        public string SpecNameEn { get; set; }
        public string SpecNameAr { get; set; }
        public bool access_to_sponsored_ads { get; set; }
        public bool One_month_free_sponsored_Ads { get; set; }

        public int cashback_on_repeat_patient { get; set; }

        public string PackageName { get; set; }
        public string PackageNameAr { get; set; }
        public int? PackageID { get; set; }

        public int PackagePrice { get; set; }
        public int AreaID { get; set; }
        public int SpecID { get; set; }



        public int Extra_inclinic_patientPrice { get; set; }

        public int inclinic_patients { get; set; }


        public int Extra_teleconsultationPrice { get; set; }

        public int tele_consultations { get; set; }

        public int Extra_inclinic_insurance_Price { get; set; }

        public int inclinic_insurance_Petients { get; set; }




    }
}
