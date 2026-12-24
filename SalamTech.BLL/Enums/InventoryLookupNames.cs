using System;

namespace SalamTech.BLL.Enums
{
    /// <summary>Arabic / English display names for the inventory enums.</summary>
    public static class InventoryLookupNames
    {
        private static string Pick(string lang, string en, string ar) => lang == "ar" ? ar : en;

        public static bool IsDefined<TEnum>(int value) where TEnum : Enum
        {
            return Enum.IsDefined(typeof(TEnum), value);
        }

        public static string Category(int category, string lang)
        {
            switch ((InventoryItemCategory)category)
            {
                case InventoryItemCategory.Medicines: return Pick(lang, "Medicines", "أدوية");
                case InventoryItemCategory.MedicalSupplies: return Pick(lang, "Medical supplies", "مستلزمات طبية");
                case InventoryItemCategory.Equipment: return Pick(lang, "Devices & equipment", "أجهزة ومعدات");
                case InventoryItemCategory.Laboratory: return Pick(lang, "Lab & tests", "معمل وتحاليل");
                default: return null;
            }
        }

        public static string PaymentMethod(SupplierPaymentMethod method, string lang)
        {
            switch (method)
            {
                case SupplierPaymentMethod.BankTransfer: return Pick(lang, "Bank transfer", "تحويل بنكي");
                case SupplierPaymentMethod.Cash: return Pick(lang, "Cash (clinic drawer)", "نقدي (خزينة العيادة)");
                case SupplierPaymentMethod.Cheque: return Pick(lang, "Cheque", "شيك بنكي");
                default: return null;
            }
        }

        /// <summary>Payments store the method as its enum name ("BankTransfer"…).</summary>
        public static string PaymentMethod(string storedMethod, string lang)
        {
            return Enum.TryParse(storedMethod, out SupplierPaymentMethod method) ? PaymentMethod(method, lang) : storedMethod;
        }

        public static string AdjustmentReason(int reason, string lang)
        {
            switch ((StockAdjustmentReason)reason)
            {
                case StockAdjustmentReason.PeriodicCount: return Pick(lang, "Periodic stock count", "جرد دوري شهري وتطابق فعلي");
                case StockAdjustmentReason.Damaged: return Pick(lang, "Damaged or broken", "تلف صنف أو كسر أثناء العمل");
                case StockAdjustmentReason.Expired: return Pick(lang, "Expired and removed", "انتهاء صلاحية صنف واستبعاده");
                case StockAdjustmentReason.EntryCorrection: return Pick(lang, "Correction of a previous entry", "تصحيح خطأ إدخال سابق");
                default: return null;
            }
        }

        public static string PurchaseOrderStatus(int status, string lang)
        {
            switch ((Enums.PurchaseOrderStatus)status)
            {
                case Enums.PurchaseOrderStatus.Pending: return Pick(lang, "Pending delivery", "قيد التوريد");
                case Enums.PurchaseOrderStatus.Received: return Pick(lang, "Received — stock updated", "تم الاستلام وزيادة المخزون");
                case Enums.PurchaseOrderStatus.Cancelled: return Pick(lang, "Cancelled", "ملغي");
                case Enums.PurchaseOrderStatus.PartiallyReceived: return Pick(lang, "Partially received", "استلام جزئي");
                default: return null;
            }
        }

        public static string PurchaseRequestStatus(int status, string lang)
        {
            switch ((Enums.PurchaseRequestStatus)status)
            {
                case Enums.PurchaseRequestStatus.Pending: return Pick(lang, "Awaiting approval", "في انتظار الاعتماد");
                case Enums.PurchaseRequestStatus.Approved: return Pick(lang, "Approved — collecting quotations", "معتمد — جاري جمع عروض الأسعار");
                case Enums.PurchaseRequestStatus.Rejected: return Pick(lang, "Rejected", "مرفوض");
                case Enums.PurchaseRequestStatus.Ordered: return Pick(lang, "Purchase order issued", "تم إصدار أمر الشراء");
                case Enums.PurchaseRequestStatus.Cancelled: return Pick(lang, "Cancelled", "ملغي");
                default: return null;
            }
        }

        public static string QuotationStatus(int status, string lang)
        {
            switch ((SupplierQuotationStatus)status)
            {
                case SupplierQuotationStatus.Submitted: return Pick(lang, "Under review", "قيد المراجعة");
                case SupplierQuotationStatus.Accepted: return Pick(lang, "Accepted", "مقبول");
                case SupplierQuotationStatus.Rejected: return Pick(lang, "Not selected", "غير مقبول");
                default: return null;
            }
        }

        public static string ContractType(int? type, string lang)
        {
            switch ((EmployeeContractType?)type)
            {
                case EmployeeContractType.Permanent: return Pick(lang, "Permanent", "دائم");
                case EmployeeContractType.FixedTerm: return Pick(lang, "Fixed term", "محدد المدة");
                case EmployeeContractType.PartTime: return Pick(lang, "Part time", "دوام جزئي");
                case EmployeeContractType.Probation: return Pick(lang, "Probation", "تحت الاختبار");
                default: return null;
            }
        }

        public static string Gender(int? gender, string lang)
        {
            switch (gender)
            {
                case 1: return Pick(lang, "Male", "ذكر");
                case 2: return Pick(lang, "Female", "أنثى");
                default: return null;
            }
        }

        /// <summary>Movement row label for the item ledger (كارت الصنف).</summary>
        public static string MovementType(int type, string referenceType, string lang)
        {
            switch (referenceType)
            {
                case "GoodsReceipt":
                case "PurchaseOrder": return Pick(lang, "Goods receipt", "وارد - إذن استلام");
                case "Consumption": return Pick(lang, "Dispensed to patient", "منصرف - لمريض");
            }
            switch ((StockMovementType)type)
            {
                case StockMovementType.In: return Pick(lang, "In", "وارد");
                case StockMovementType.Out: return Pick(lang, "Out", "منصرف");
                case StockMovementType.Adjustment: return Pick(lang, "Stock count adjustment", "تسوية جرد");
                default: return null;
            }
        }

        /// <summary>حرج (≤ minimum) / يحتاج إعادة طلب (≤ reorder level) / مستقر.</summary>
        public static string StockLevel(bool isBelowThreshold, bool needsReorder, string lang)
        {
            if (isBelowThreshold)
                return StockStatus(true, lang);
            return needsReorder
                ? Pick(lang, "Reorder (at purchase level)", "يحتاج طلب شراء (وصل حد الشراء)")
                : StockStatus(false, lang);
        }

        public static string InvoiceStatus(int status, string lang)
        {
            switch ((SupplierInvoiceStatus)status)
            {
                case SupplierInvoiceStatus.Unpaid: return Pick(lang, "Unpaid", "غير مسددة");
                case SupplierInvoiceStatus.PartiallyPaid: return Pick(lang, "Partially paid", "مسددة جزئياً");
                case SupplierInvoiceStatus.Paid: return Pick(lang, "Paid", "مسددة");
                default: return null;
            }
        }

        public static string StockStatus(bool isBelowThreshold, string lang)
        {
            return isBelowThreshold
                ? Pick(lang, "Critical (below minimum)", "حرج (أقل من الحد)")
                : Pick(lang, "Stable", "مستقر");
        }
    }
}
