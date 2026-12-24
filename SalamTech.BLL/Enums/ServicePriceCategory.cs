using System;
using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    public enum ServicePriceCategory
    {
        [Description("Consultation")]
        Consultation = 1,

        [Description("MinorProcedure")]
        MinorProcedure = 2,

        [Description("RadiologyUltrasound")]
        RadiologyUltrasound = 3,

        [Description("PainManagementInjections")]
        PainManagementInjections = 4,

        [Description("Other")]
        Other = 99
    }

    public static class ServicePriceCategoryNames
    {
        public static string GetName(ServicePriceCategory category, string lang)
        {
            var isAr = lang == "ar";
            switch (category)
            {
                case ServicePriceCategory.Consultation: return isAr ? "كشف واستشارة" : "Consultation";
                case ServicePriceCategory.MinorProcedure: return isAr ? "عمليات وتدخلات صغرى" : "Minor procedures";
                case ServicePriceCategory.RadiologyUltrasound: return isAr ? "أشعة وسونار" : "Radiology & ultrasound";
                case ServicePriceCategory.PainManagementInjections: return isAr ? "علاج ألم وحقن" : "Pain management & injections";
                default: return isAr ? "أخرى" : "Other";
            }
        }

        public static bool IsDefined(int category)
        {
            return Enum.IsDefined(typeof(ServicePriceCategory), category);
        }
    }
}
