using System.ComponentModel;

namespace SalamTech.BLL.Enums
{
    /// <summary>طلب الشراء: Pending → Approved (sent as RFQ) → Ordered, or Rejected / Cancelled.</summary>
    public enum PurchaseRequestStatus
    {
        [Description("Pending")]
        Pending = 1,

        [Description("Approved")]
        Approved = 2,

        [Description("Rejected")]
        Rejected = 3,

        [Description("Ordered")]
        Ordered = 4,

        [Description("Cancelled")]
        Cancelled = 5
    }

    public enum SupplierQuotationStatus
    {
        [Description("Submitted")]
        Submitted = 1,

        [Description("Accepted")]
        Accepted = 2,

        [Description("Rejected")]
        Rejected = 3
    }

    public enum EmployeeContractType
    {
        [Description("Permanent")]
        Permanent = 1,

        [Description("FixedTerm")]
        FixedTerm = 2,

        [Description("PartTime")]
        PartTime = 3,

        [Description("Probation")]
        Probation = 4
    }
}
