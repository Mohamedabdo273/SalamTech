using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO.Inventory
{
    // All display text is returned in the request culture: api/ar/... → Arabic, api/en/... → English.
    // Ids: Category 1 Medicines, 2 Medical supplies, 3 Devices & equipment, 4 Lab & tests
    //      Payment method 1 Bank transfer, 2 Cash, 3 Cheque
    //      Adjustment reason 1 Periodic count, 2 Damaged, 3 Expired, 4 Entry correction
    //      PO status 1 Pending, 2 Received, 3 Cancelled, 4 Partially received — Invoice status 1 Unpaid, 2 Partially paid, 3 Paid
    //      Stock status 1 Below minimum (critical), 2 Sufficient, 3 At purchase (reorder) level

    public class InventoryIdDto
    {
        [Required] public int Id { get; set; }
    }

    public class InventoryLookupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class GetInventoryLookupsDto
    {
        public List<InventoryLookupDto> Categories { get; set; }
        public List<InventoryLookupDto> PaymentMethods { get; set; }
        public List<InventoryLookupDto> AdjustmentReasons { get; set; }
        public List<InventoryLookupDto> PurchaseOrderStatuses { get; set; }
        public List<InventoryLookupDto> StockStatuses { get; set; }
        public List<InventoryLookupDto> PurchaseRequestStatuses { get; set; }
        public List<InventoryLookupDto> QuotationStatuses { get; set; }
        public List<InventoryLookupDto> MovementTypes { get; set; }
        public List<InventoryLookupDto> ContractTypes { get; set; }
    }

    // ── Overview (cards + low-stock banner) ───────────────────────
    public class GetInventoryOverviewDto
    {
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        /// <summary>"أصناف الكتالوج المشترك".</summary>
        public int CatalogItemsCount { get; set; }
        /// <summary>"الأصناف الحرجة بالفرع النشط".</summary>
        public int LowStockItemsCount { get; set; }
        /// <summary>"أوامر الشراء قيد التوريد" at this clinic.</summary>
        public int PendingPurchaseOrdersCount { get; set; }
        /// <summary>"إجمالي مديونيات الموردين" for invoices of this clinic.</summary>
        public decimal SuppliersTotalDebt { get; set; }
        /// <summary>Banner text, null when nothing is below minimum.</summary>
        public string LowStockAlertText { get; set; }
        public List<StockItemDto> LowStockItems { get; set; }
    }

    // ── Stock balance (أرصدة المخزون بالفرع) ───────────────────────
    public class GetStockBalanceRequestDto
    {
        [Required] public int HealthEntityId { get; set; }
        /// <summary>1 below minimum, 2 sufficient, null all.</summary>
        public int? StockStatusId { get; set; }
        public int? CategoryId { get; set; }
        /// <summary>Name (Arabic or English), SKU or category.</summary>
        public string Search { get; set; }
    }

    public class GetStockBalanceDto
    {
        public int BelowThresholdCount { get; set; }
        public int SufficientCount { get; set; }
        public List<StockItemDto> Items { get; set; }
    }

    public class StockItemDto
    {
        public int InventoryItemId { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        /// <summary>e.g. "8 علبة".</summary>
        public string QuantityText { get; set; }
        public int? MinimumThreshold { get; set; }
        public string MinimumThresholdText { get; set; }
        public bool IsBelowThreshold { get; set; }
        /// <summary>حد الشراء.</summary>
        public int? ReorderLevel { get; set; }
        public decimal? ReorderQuantity { get; set; }
        /// <summary>At or below the reorder level (includes critical items).</summary>
        public bool NeedsReorder { get; set; }
        /// <summary>"حرج (أقل من الحد)" / "يحتاج طلب شراء" / "مستقر".</summary>
        public string StockLevelName { get; set; }
        /// <summary>"حرج (أقل من الحد)" / "مستقر".</summary>
        public string StockStatusName { get; set; }
        /// <summary>Null when the item was never stocked at this clinic.</summary>
        public DateTime? LastUpdated { get; set; }
    }

    // ── Stock adjustment (جرد / تعديل) ─────────────────────────────
    public class AdjustStockDto
    {
        [Required] public int HealthEntityId { get; set; }
        [Required] public int InventoryItemId { get; set; }
        [Required, Range(typeof(decimal), "0", "1000000")] public decimal NewQuantity { get; set; }
        [Required] public int ReasonId { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
    }

    public class AdjustStockResultDto
    {
        public int InventoryItemId { get; set; }
        public decimal PreviousQuantity { get; set; }
        public decimal NewQuantity { get; set; }
        public decimal Difference { get; set; }
        public bool IsBelowThreshold { get; set; }
        public bool LowStockAlertSent { get; set; }
    }

    // ── Dispense to patient (US-INV-5: صرف لحالة جديدة) ─────────────
    public class GetDispensableItemDto
    {
        public int InventoryItemId { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public decimal AvailableQuantity { get; set; }
        public int? MinimumThreshold { get; set; }
        public bool IsBelowThreshold { get; set; }
        /// <summary>e.g. "أوجمنتين 1 جم (المتوفر حالياً: 8 علبة)".</summary>
        public string DisplayName { get; set; }
    }

    public class DispenseToPatientDto
    {
        [Required] public int HealthEntityId { get; set; }
        [Required] public int InventoryItemId { get; set; }
        [Required, Range(typeof(decimal), "0.01", "1000000")] public decimal Quantity { get; set; }
        /// <summary>Registered patient (optional).</summary>
        public int? PatientId { get; set; }
        /// <summary>Free-text name when the patient has no account (optional).</summary>
        [MaxLength(200)] public string PatientName { get; set; }
        /// <summary>"رقم الروشتة" / ticket number (optional).</summary>
        [MaxLength(100)] public string PrescriptionNumber { get; set; }
        /// <summary>Procedure notes.</summary>
        [MaxLength(1000)] public string Notes { get; set; }
    }

    public class DispenseToPatientResultDto
    {
        public int StockMovementId { get; set; }
        public int InventoryItemId { get; set; }
        public string ItemName { get; set; }
        public string Unit { get; set; }
        public decimal DispensedQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
        public int? MinimumThreshold { get; set; }
        public bool IsBelowThreshold { get; set; }
        /// <summary>True when this dispense pushed the balance to/below the minimum and the owner was notified.</summary>
        public bool LowStockAlertSent { get; set; }
    }

    // ── Catalog (الكتالوج الموحد) ──────────────────────────────────
    public class GetCatalogRequestDto
    {
        public int? CategoryId { get; set; }
        public string Search { get; set; }
    }

    public class CatalogItemDto
    {
        public int Id { get; set; }
        /// <summary>Localized.</summary>
        public string Name { get; set; }
        public string Unit { get; set; }
        /// <summary>Raw values for the edit form.</summary>
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string UnitEn { get; set; }
        public string UnitAr { get; set; }
        public string Sku { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public int? MinimumThreshold { get; set; }
        public int? ReorderLevel { get; set; }
        public decimal? ReorderQuantity { get; set; }
        public decimal? PurchasePrice { get; set; }
        /// <summary>"إجمالي الرصيد بكل العيادات".</summary>
        public decimal TotalQuantity { get; set; }
        public string TotalQuantityText { get; set; }
        /// <summary>"توزيع الرصيد عبر العيادات" — one row per owned clinic.</summary>
        public List<CatalogClinicBalanceDto> Clinics { get; set; }
    }

    public class CatalogClinicBalanceDto
    {
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public decimal Quantity { get; set; }
        public string QuantityText { get; set; }
        public bool IsBelowThreshold { get; set; }
    }

    public class CreateInventoryItemDto
    {
        /// <summary>English name. Name or NameAr is required.</summary>
        [MaxLength(300)] public string Name { get; set; }
        [MaxLength(300)] public string NameAr { get; set; }
        [MaxLength(50)] public string Sku { get; set; }
        [Required] public int CategoryId { get; set; }
        [MaxLength(50)] public string Unit { get; set; }
        [MaxLength(50)] public string UnitAr { get; set; }
        [Required, Range(0, 1000000)] public int MinimumThreshold { get; set; }
        [Range(typeof(decimal), "0", "10000000")] public decimal? PurchasePrice { get; set; }
        /// <summary>حد الشراء — must be ≥ the minimum threshold.</summary>
        [Range(0, 1000000)] public int? ReorderLevel { get; set; }
        /// <summary>Suggested quantity for purchase requests.</summary>
        [Range(typeof(decimal), "0", "1000000")] public decimal? ReorderQuantity { get; set; }
    }

    public class UpdateInventoryItemDto : CreateInventoryItemDto
    {
        [Required] public int Id { get; set; }
    }

    // ── Suppliers (الموردون والمديونيات) ───────────────────────────
    public class SupplierDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ContactPersonName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string TaxRegistrationNumber { get; set; }
        public string CommercialRegistrationNumber { get; set; }
        public string Address { get; set; }
        /// <summary>"إجمالي الفواتير الصادرة" — scoped to the requested clinic, or all owned clinics.</summary>
        public decimal TotalInvoiced { get; set; }
        /// <summary>"إجمالي المسدد للمورد".</summary>
        public decimal TotalPaid { get; set; }
        /// <summary>"المديونية المتبقية".</summary>
        public decimal Balance { get; set; }
    }

    public class CreateSupplierDto
    {
        [Required, MaxLength(300)] public string Name { get; set; }
        [MaxLength(200)] public string ContactPersonName { get; set; }
        [Required, MaxLength(50)] public string Phone { get; set; }
        [MaxLength(200)] public string Email { get; set; }
        /// <summary>"السجل التجاري / البطاقة الضريبية".</summary>
        [MaxLength(100)] public string TaxRegistrationNumber { get; set; }
        [MaxLength(100)] public string CommercialRegistrationNumber { get; set; }
        [MaxLength(500)] public string Address { get; set; }
    }

    public class UpdateSupplierDto : CreateSupplierDto
    {
        [Required] public int Id { get; set; }
    }

    public class GetSupplierInvoicesRequestDto
    {
        [Required] public int SupplierId { get; set; }
        /// <summary>Null = all owned clinics.</summary>
        public int? HealthEntityId { get; set; }
        /// <summary>True = only unpaid / partially paid.</summary>
        public bool OpenOnly { get; set; }
    }

    public class SupplierInvoiceDto
    {
        public int Id { get; set; }
        /// <summary>e.g. "INV-2026-0007".</summary>
        public string InvoiceNumber { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public int? PurchaseOrderId { get; set; }
        public string PurchaseOrderNumber { get; set; }
        public int? HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        public List<SupplierPaymentDto> Payments { get; set; }
    }

    public class SupplierPaymentDto
    {
        public int Id { get; set; }
        /// <summary>إذن صرف النقدية, e.g. "PV-2026-0003".</summary>
        public string VoucherNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethodName { get; set; }
        public string ReferenceNumber { get; set; }
        public string Notes { get; set; }
    }

    /// <summary>"سداد دفعة جديدة لمورد (US-INV-8)" — applied to the clinic's oldest open invoices first.</summary>
    public class CreateSupplierPaymentDto
    {
        [Required] public int SupplierId { get; set; }
        [Required] public int HealthEntityId { get; set; }
        [Required, Range(typeof(decimal), "0.01", "100000000")] public decimal Amount { get; set; }
        [Required] public int PaymentMethodId { get; set; }
        /// <summary>"رقم الإيصال أو مرجع التحويل".</summary>
        [MaxLength(100)] public string ReferenceNumber { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
    }

    public class SupplierPaymentResultDto
    {
        public int SupplierId { get; set; }
        public decimal PaidAmount { get; set; }
        /// <summary>Supplier debt at this clinic after the payment.</summary>
        public decimal RemainingBalance { get; set; }
        public List<SupplierPaymentAllocationDto> Allocations { get; set; }
    }

    public class SupplierPaymentAllocationDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public int PaymentId { get; set; }
        public string VoucherNumber { get; set; }
        public decimal Amount { get; set; }
        public string StatusName { get; set; }
    }

    // ── Purchase orders (أوامر الشراء والتوريد) ─────────────────────
    public class GetPurchaseOrdersRequestDto
    {
        /// <summary>Null = all owned clinics ("كل العيادات").</summary>
        public int? HealthEntityId { get; set; }
        public int? StatusId { get; set; }
    }

    public class PurchaseOrderDto
    {
        public int Id { get; set; }
        /// <summary>e.g. "PO-2026-0002".</summary>
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierPhone { get; set; }
        public int StatusId { get; set; }
        public string StatusName { get; set; }
        /// <summary>e.g. "تمت إضافة الكمية لمخزون (…) وتم توليد الفاتورة".</summary>
        public string StatusMessage { get; set; }
        public string Notes { get; set; }
        public decimal TotalAmount { get; set; }
        public bool CanReceive { get; set; }
        public bool CanCancel { get; set; }
        public int? InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public int? PurchaseRequestId { get; set; }
        public string RequestNumber { get; set; }
        public int? SupplierQuotationId { get; set; }
        public decimal ReceivedAmount { get; set; }
        public int GoodsReceiptsCount { get; set; }
        public List<PurchaseOrderLineDto> Items { get; set; }
    }

    public class PurchaseOrderLineDto
    {
        public int PurchaseOrderItemId { get; set; }
        public int InventoryItemId { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public string QuantityText { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public decimal ReceivedQuantity { get; set; }
        public decimal RemainingQuantity { get; set; }
    }

    public class CreatePurchaseOrderDto
    {
        [Required] public int SupplierId { get; set; }
        [Required] public int HealthEntityId { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
        [Required, MinLength(1)] public List<CreatePurchaseOrderItemDto> Items { get; set; }
    }

    public class CreatePurchaseOrderItemDto
    {
        [Required] public int InventoryItemId { get; set; }
        [Required, Range(typeof(decimal), "0.01", "1000000")] public decimal Quantity { get; set; }
        /// <summary>Defaults to the item's purchase price when null.</summary>
        [Range(typeof(decimal), "0", "10000000")] public decimal? UnitPrice { get; set; }
    }

    public class CreatePurchaseOrderResultDto
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class PurchaseOrderActionDto
    {
        [Required] public int PurchaseOrderId { get; set; }
    }

    public class ReceivePurchaseOrderResultDto
    {
        public int PurchaseOrderId { get; set; }
        public int GoodsReceiptId { get; set; }
        /// <summary>e.g. "GRN-2026-0004".</summary>
        public string ReceiptNumber { get; set; }
        /// <summary>False when lines are still due (partial receipt).</summary>
        public bool IsFullyReceived { get; set; }
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal InvoiceTotal { get; set; }
        /// <summary>Received items whose balance is still at or below the minimum.</summary>
        public int ItemsStillBelowThreshold { get; set; }
    }

    // ── Goods receipts (إذن استلام) ─────────────────────────────────
    public class CreateGoodsReceiptDto
    {
        [Required] public int PurchaseOrderId { get; set; }
        /// <summary>Defaults to now.</summary>
        public DateTime? ReceiptDate { get; set; }
        /// <summary>رقم إذن تسليم / فاتورة المورد.</summary>
        [MaxLength(100)] public string SupplierDeliveryNumber { get; set; }
        [MaxLength(1000)] public string Notes { get; set; }
        /// <summary>Received quantities per order line; lines left out are not received now.</summary>
        [Required, MinLength(1)] public List<CreateGoodsReceiptItemDto> Items { get; set; }
    }

    public class CreateGoodsReceiptItemDto
    {
        [Required] public int InventoryItemId { get; set; }
        [Required, Range(typeof(decimal), "0", "1000000")] public decimal Quantity { get; set; }
        /// <summary>Defaults to the order price.</summary>
        [Range(typeof(decimal), "0", "10000000")] public decimal? UnitPrice { get; set; }
        [MaxLength(100)] public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class GetGoodsReceiptsRequestDto
    {
        /// <summary>Null = all owned clinics.</summary>
        public int? HealthEntityId { get; set; }
        public int? PurchaseOrderId { get; set; }
        public int? SupplierId { get; set; }
    }

    public class GoodsReceiptDto
    {
        public int Id { get; set; }
        /// <summary>e.g. "GRN-2026-0004".</summary>
        public string ReceiptNumber { get; set; }
        public DateTime ReceiptDate { get; set; }
        public int PurchaseOrderId { get; set; }
        public string OrderNumber { get; set; }
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierDeliveryNumber { get; set; }
        public string ReceivedByName { get; set; }
        public int? InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public string Notes { get; set; }
        public List<GoodsReceiptLineDto> Items { get; set; }
    }

    public class GoodsReceiptLineDto
    {
        public int InventoryItemId { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public string Unit { get; set; }
        public decimal Quantity { get; set; }
        public string QuantityText { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    // ── Item ledger (كارت الصنف: حركة الوارد والمنصرف) ────────────────
    public class GetItemMovementsRequestDto
    {
        [Required] public int HealthEntityId { get; set; }
        /// <summary>Null = every item (no running balance).</summary>
        public int? InventoryItemId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        /// <summary>1 In, 2 Out, 3 Adjustment.</summary>
        public int? MovementTypeId { get; set; }
    }

    public class ItemMovementsDto
    {
        public int HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public int? InventoryItemId { get; set; }
        public string ItemName { get; set; }
        public string Sku { get; set; }
        public string Unit { get; set; }
        /// <summary>Only for a single item: balance before FromDate.</summary>
        public decimal? OpeningBalance { get; set; }
        public decimal TotalIn { get; set; }
        public decimal TotalOut { get; set; }
        /// <summary>Only for a single item.</summary>
        public decimal? ClosingBalance { get; set; }
        public List<ItemMovementDto> Items { get; set; }
    }

    public class ItemMovementDto
    {
        public int Id { get; set; }
        public DateTime MovementDate { get; set; }
        public int InventoryItemId { get; set; }
        public string ItemName { get; set; }
        public string Sku { get; set; }
        public string Unit { get; set; }
        public int MovementTypeId { get; set; }
        /// <summary>"وارد - إذن استلام" / "منصرف - لمريض" / "تسوية جرد".</summary>
        public string MovementTypeName { get; set; }
        public decimal QuantityIn { get; set; }
        public decimal QuantityOut { get; set; }
        /// <summary>Running balance — only for a single item.</summary>
        public decimal? BalanceAfter { get; set; }
        /// <summary>GRN / PO number, prescription number…</summary>
        public string ReferenceNumber { get; set; }
        public string PatientName { get; set; }
        public string Notes { get; set; }
        public string CreatedByName { get; set; }
    }

    // ── Supplier statement (كشف حساب المورد) ─────────────────────────
    public class GetSupplierStatementRequestDto
    {
        [Required] public int SupplierId { get; set; }
        /// <summary>Null = all owned clinics.</summary>
        public int? HealthEntityId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class SupplierStatementDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string SupplierPhone { get; set; }
        public string TaxRegistrationNumber { get; set; }
        public int? HealthEntityId { get; set; }
        public string ClinicName { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        /// <summary>Balance due before FromDate.</summary>
        public decimal OpeningBalance { get; set; }
        /// <summary>Goods received (مدين).</summary>
        public decimal TotalDebit { get; set; }
        /// <summary>Payments (دائن).</summary>
        public decimal TotalCredit { get; set; }
        public decimal ClosingBalance { get; set; }
        public List<SupplierStatementLineDto> Lines { get; set; }
    }

    public class SupplierStatementLineDto
    {
        public DateTime Date { get; set; }
        /// <summary>1 Goods received (invoice), 2 Payment.</summary>
        public int EntryTypeId { get; set; }
        public string EntryTypeName { get; set; }
        /// <summary>GRN number for receipts, payment voucher number for payments.</summary>
        public string DocumentNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string OrderNumber { get; set; }
        public string ClinicName { get; set; }
        public string Description { get; set; }
        public List<GoodsReceiptLineDto> Goods { get; set; }
        public string PaymentMethodName { get; set; }
        public string ReferenceNumber { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public decimal Balance { get; set; }
    }

    // ── Reorder suggestions (حد الشراء) ──────────────────────────────
    public class ReorderSuggestionDto
    {
        public int InventoryItemId { get; set; }
        public string Name { get; set; }
        public string Sku { get; set; }
        public string Unit { get; set; }
        public decimal CurrentQuantity { get; set; }
        public int? MinimumThreshold { get; set; }
        public int? ReorderLevel { get; set; }
        public bool IsCritical { get; set; }
        /// <summary>ReorderQuantity, or enough to get back above the reorder level.</summary>
        public decimal SuggestedQuantity { get; set; }
        /// <summary>Quantity still due on open purchase orders for this clinic.</summary>
        public decimal OnOrderQuantity { get; set; }
        public decimal? LastPurchasePrice { get; set; }
    }
}
