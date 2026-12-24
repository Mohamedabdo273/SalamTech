using SalamTech.DTO.Inventory;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.Procurement
{
    // Purchasing cycle: طلب شراء (PR) → اعتماد → طلب عرض سعر (RFQ) → عروض أسعار الموردين → قبول عرض → أمر شراء → إذن استلام.
    // Ids: PR status 1 Pending, 2 Approved, 3 Rejected, 4 Ordered, 5 Cancelled — Quotation status 1 Submitted, 2 Accepted, 3 Rejected

    // ── Purchase requests (طلبات الشراء) ───────────────────────────
    public class CreatePurchaseRequestDto
    {
        /// <summary>The requesting clinic (العيادة الطالبة).</summary>
        [Required] public int HealthEntityId { get; set; }
        public DateTime? RequiredDate { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
        [Required, MinLength(1)] public List<CreatePurchaseRequestItemDto> Items { get; set; }
    }

    public class CreatePurchaseRequestItemDto
    {
        [Required] public int InventoryItemId { get; set; }
        [Required, Range(typeof(decimal), "0.01", "1000000")] public decimal Quantity { get; set; }
        [MaxLength(500)] public string Notes { get; set; }
    }

    public class GetPurchaseRequestsRequestDto
    {
        /// <summary>Null = all owned clinics.</summary>
        public int? HealthEntityId { get; set; }
        public int? StatusId { get; set; }
    }

    public class PurchaseRequestDto
    {
        public int Id { get; set; }
        /// <summary>e.g. "PR-2026-0003".</summary>
        public string RequestNumber { get; set; }
        /// <summary>e.g. "RFQ-2026-0003" — the same request sent to suppliers.</summary>
        public string RfqNumber { get; set; }
        public DateTime RequestDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? QuotationDueDate { get; set; }
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public string ClinicAddress { get; set; }
        public string ClinicPhone { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public string RequestedByName { get; set; }
        public string ReviewedByName { get; set; }
        public DateTime? ReviewedDate { get; set; }
        public string ReviewNote { get; set; }
        public string Notes { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string PurchaseOrderNumber { get; set; }
        /// <summary>Owner of the clinic and the request is pending.</summary>
        public bool CanReview { get; set; }
        public bool CanCancel { get; set; }
        /// <summary>Approved and not ordered yet.</summary>
        public bool CanAddQuotation { get; set; }
        public decimal? EstimatedTotal { get; set; }
        public List<PurchaseRequestLineDto> Items { get; set; }
        public List<SupplierQuotationDto> Quotations { get; set; }
    }

    public class PurchaseRequestLineDto
    {
        public int InventoryItemId { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public string QuantityText { get; set; }
        /// <summary>Balance at the requesting clinic now.</summary>
        public decimal CurrentStock { get; set; }
        public decimal? LastPurchasePrice { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>اعتماد طلب الشراء (Request confirmation) — owner only.</summary>
    public class ReviewPurchaseRequestDto
    {
        [Required] public int PurchaseRequestId { get; set; }
        [Required] public bool Approve { get; set; }
        [MaxLength(1000)] public string ReviewNote { get; set; }
        /// <summary>Deadline for suppliers' quotations.</summary>
        public DateTime? QuotationDueDate { get; set; }
    }

    public class PurchaseRequestActionDto
    {
        [Required] public int PurchaseRequestId { get; set; }
    }

    // ── Supplier quotations (عروض الأسعار) ─────────────────────────
    public class CreateSupplierQuotationDto
    {
        [Required] public int PurchaseRequestId { get; set; }
        [Required] public int SupplierId { get; set; }
        public DateTime? QuotationDate { get; set; }
        public DateTime? ValidUntil { get; set; }
        [MaxLength(100)] public string SupplierReference { get; set; }
        [Range(0, 365)] public int? DeliveryDays { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
        /// <summary>One price per request line; Quantity defaults to the requested quantity.</summary>
        [Required, MinLength(1)] public List<CreateSupplierQuotationItemDto> Items { get; set; }
    }

    public class CreateSupplierQuotationItemDto
    {
        [Required] public int InventoryItemId { get; set; }
        [Range(typeof(decimal), "0", "1000000")] public decimal? Quantity { get; set; }
        [Required, Range(typeof(decimal), "0", "10000000")] public decimal UnitPrice { get; set; }
    }

    public class SupplierQuotationDto
    {
        public int Id { get; set; }
        /// <summary>e.g. "QT-2026-0005".</summary>
        public string QuotationNumber { get; set; }
        public int PurchaseRequestId { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public DateTime QuotationDate { get; set; }
        public DateTime? ValidUntil { get; set; }
        public bool IsExpired { get; set; }
        public string SupplierReference { get; set; }
        public int? DeliveryDays { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public decimal TotalAmount { get; set; }
        /// <summary>Cheapest submitted quotation of the request.</summary>
        public bool IsLowest { get; set; }
        public bool CanAccept { get; set; }
        public string Notes { get; set; }
        public List<PurchaseOrderLineDto> Items { get; set; }
    }

    /// <summary>Accepting a quotation confirms the supplier and issues the purchase order.</summary>
    public class AcceptQuotationDto
    {
        [Required] public int SupplierQuotationId { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
    }
}
