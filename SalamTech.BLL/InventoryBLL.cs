using Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Inventory;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    /// <summary>
    /// ERP inventory & suppliers (المخزون والموردين).
    /// Catalog and suppliers belong to the doctor and are shared by all of the doctor's own clinics;
    /// stock balances, purchase orders and supplier debt are tracked per clinic.
    /// </summary>
    public class InventoryBLL : IInventoryBLL
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<Supplier> _supplierRepository;
        private readonly IRepository<InventoryItem> _inventoryItemRepository;
        private readonly IRepository<StockBalance> _stockBalanceRepository;
        private readonly IRepository<PurchaseOrder> _purchaseOrderRepository;
        private readonly IRepository<StockMovement> _stockMovementRepository;
        private readonly IRepository<SupplierInvoice> _supplierInvoiceRepository;
        private readonly IRepository<SupplierPayment> _supplierPaymentRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<Notifications> _notificationsRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<Patient> _patientRepository;
        private readonly IRepository<GoodsReceipt> _goodsReceiptRepository;
        private readonly IRepository<PurchaseRequest> _purchaseRequestRepository;
        private readonly IHealthEntityAccessService _accessService;
        private readonly ILogger<InventoryBLL> _logger;

        public InventoryBLL(IUnitOfWork unitOfWork,
            IRepository<Supplier> supplierRepository,
            IRepository<InventoryItem> inventoryItemRepository,
            IRepository<StockBalance> stockBalanceRepository,
            IRepository<PurchaseOrder> purchaseOrderRepository,
            IRepository<StockMovement> stockMovementRepository,
            IRepository<SupplierInvoice> supplierInvoiceRepository,
            IRepository<SupplierPayment> supplierPaymentRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<Notifications> notificationsRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<Patient> patientRepository,
            IRepository<GoodsReceipt> goodsReceiptRepository,
            IRepository<PurchaseRequest> purchaseRequestRepository,
            IHealthEntityAccessService accessService,
            ILogger<InventoryBLL> logger)
        {
            _unitOfWork = unitOfWork;
            _supplierRepository = supplierRepository;
            _inventoryItemRepository = inventoryItemRepository;
            _stockBalanceRepository = stockBalanceRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _stockMovementRepository = stockMovementRepository;
            _supplierInvoiceRepository = supplierInvoiceRepository;
            _supplierPaymentRepository = supplierPaymentRepository;
            _doctorRepository = doctorRepository;
            _notificationsRepository = notificationsRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _healthEntityRepository = healthEntityRepository;
            _patientRepository = patientRepository;
            _goodsReceiptRepository = goodsReceiptRepository;
            _purchaseRequestRepository = purchaseRequestRepository;
            _accessService = accessService;
            _logger = logger;
        }

        // ── Helpers ──────────────────────────────────────────────────
        private class ClinicRef
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        private class ItemRow
        {
            public int Id { get; set; }
            public int DoctorId { get; set; }
            public string Name { get; set; }
            public string NameAr { get; set; }
            public string Sku { get; set; }
            public int Category { get; set; }
            public string Unit { get; set; }
            public string UnitAr { get; set; }
            public int? MinimumThreshold { get; set; }
            public int? ReorderLevel { get; set; }
            public decimal? ReorderQuantity { get; set; }
            public decimal? PurchasePrice { get; set; }
        }

        private static string Localize(string lang, string en, string ar)
        {
            if (lang == "ar")
                return string.IsNullOrWhiteSpace(ar) ? en : ar;
            return string.IsNullOrWhiteSpace(en) ? ar : en;
        }

        private static string Clean(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static string QuantityText(decimal quantity, string unit)
        {
            return $"{quantity.ToString("0.##", CultureInfo.InvariantCulture)} {unit}".Trim();
        }

        private static string OrderNumber(DateTime orderDate, int id) => $"PO-{orderDate:yyyy}-{id:D4}";

        private static string InvoiceNumber(DateTime invoiceDate, int id) => $"INV-{invoiceDate:yyyy}-{id:D4}";

        private static string ReceiptNumber(DateTime receiptDate, int id) => $"GRN-{receiptDate:yyyy}-{id:D4}";

        private static string VoucherNumber(DateTime paymentDate, int id) => $"PV-{paymentDate:yyyy}-{id:D4}";

        private static string RequestNumber(DateTime requestDate, int id) => $"PR-{requestDate:yyyy}-{id:D4}";

        private static bool IsBelow(decimal quantity, int? threshold) => threshold != null && quantity <= threshold.Value;

        /// <summary>حد الشراء reached — the reorder level, or the critical minimum when no reorder level is set.</summary>
        private static bool NeedsReorder(decimal quantity, int? reorderLevel, int? minimumThreshold) =>
            IsBelow(quantity, reorderLevel) || IsBelow(quantity, minimumThreshold);

        /// <summary>Orders still waiting for (some of) their goods.</summary>
        private static bool IsOpenOrder(int status) =>
            status == (int)PurchaseOrderStatus.Pending || status == (int)PurchaseOrderStatus.PartiallyReceived;

        private static Response<T> Error<T>(int code, string message)
        {
            return new Response<T> { Success = false, MessageCode = code, Message = message };
        }

        private static Response<T> Forbidden<T>(string lang)
        {
            return Error<T>(403, Localize(lang, "Unauthorized: you don't have access to this clinic.", "غير مصرح: ليس لديك صلاحية على هذه العيادة."));
        }

        private Response<T> ServerError<T>(Exception ex)
        {
            _logger.LogError(ex, "ERP inventory request failed");
            return Error<T>(500, ErrorMessage.InternalServerError);
        }

        private Task<int?> GetDoctorIdAsync(int userId)
        {
            return _doctorRepository.Where(d => d.UserId == userId).Select(d => (int?)d.Id).FirstOrDefaultAsync();
        }

        /// <summary>The doctor's own clinics (not part of a polyclinic/hospital).</summary>
        private async Task<List<ClinicRef>> GetOwnedClinicsAsync(int doctorId, string lang)
        {
            var rows = await _healthEntityDoctorRepository
                .Where(h => h.DoctorId == doctorId && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                .Select(h => new { h.HealthEntityId, h.HealthEntity.Name, h.HealthEntity.NameAr })
                .ToListAsync();

            return rows
                .GroupBy(r => r.HealthEntityId)
                .OrderBy(g => g.Key)
                .Select(g => new ClinicRef { Id = g.Key, Name = Localize(lang, g.First().Name, g.First().NameAr) })
                .ToList();
        }

        private async Task<string> GetClinicNameAsync(int healthEntityId, string lang)
        {
            var clinic = await _healthEntityRepository
                .Where(h => h.Id == healthEntityId)
                .Select(h => new { h.Name, h.NameAr })
                .FirstOrDefaultAsync();
            return clinic == null ? null : Localize(lang, clinic.Name, clinic.NameAr);
        }

        /// <summary>Doctors who own this clinic — their catalog is the clinic's catalog.</summary>
        private IQueryable<int> OwnerDoctorIds(int healthEntityId)
        {
            return _healthEntityDoctorRepository
                .Where(h => h.HealthEntityId == healthEntityId
                    && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                .Select(h => h.DoctorId);
        }

        private static IQueryable<ItemRow> ToItemRows(IQueryable<InventoryItem> items)
        {
            return items.Select(i => new ItemRow
            {
                Id = i.Id,
                DoctorId = i.DoctorId,
                Name = i.Name,
                NameAr = i.NameAr,
                Sku = i.Sku,
                Category = i.Category,
                Unit = i.Unit,
                UnitAr = i.UnitAr,
                MinimumThreshold = i.MinimumThreshold,
                ReorderLevel = i.ReorderLevel,
                ReorderQuantity = i.ReorderQuantity,
                PurchasePrice = i.PurchasePrice
            });
        }

        private static bool MatchesSearch(ItemRow item, string search, string lang)
        {
            if (search == null)
                return true;
            return new[] { item.Name, item.NameAr, item.Sku, InventoryLookupNames.Category(item.Category, "ar"), InventoryLookupNames.Category(item.Category, "en") }
                .Any(text => text != null && text.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        private async Task NotifyLowStockAsync(InventoryItem item, string clinicName, decimal newQuantity)
        {
            var doctorUserId = await _doctorRepository.Where(d => d.Id == item.DoctorId).Select(d => (int?)d.UserId).FirstOrDefaultAsync();
            if (doctorUserId == null)
                return;

            var name = Localize("ar", item.Name, item.NameAr);
            var unit = Localize("ar", item.Unit, item.UnitAr);
            await _notificationsRepository.AddAsync(new Notifications
            {
                UserID = doctorUserId.Value,
                Title = "تنبيه مخزون منخفض",
                Message = $"الصنف \"{name}\" وصل إلى {QuantityText(newQuantity, unit)} في {clinicName} — الحد الأدنى {item.MinimumThreshold}.",
                SentDate = DateTime.Now,
                IsSeen = false
            });
        }

        private async Task<StockBalance> GetOrCreateStockBalanceAsync(int healthEntityId, int inventoryItemId)
        {
            var balance = await _stockBalanceRepository.GetAsync(b => b.HealthEntityId == healthEntityId && b.InventoryItemId == inventoryItemId);
            if (balance == null)
            {
                balance = new StockBalance
                {
                    HealthEntityId = healthEntityId,
                    InventoryItemId = inventoryItemId,
                    Quantity = 0,
                    LastUpdated = DateTime.Now
                };
                await _stockBalanceRepository.AddAsync(balance);
            }
            return balance;
        }

        /// <summary>Every active catalog item of the clinic's owner with its balance at the clinic (0 if never stocked).</summary>
        private async Task<List<(ItemRow Item, StockItemDto Dto)>> LoadClinicStockAsync(int healthEntityId, string lang)
        {
            var ownerDoctorIds = OwnerDoctorIds(healthEntityId);

            var items = await ToItemRows(_inventoryItemRepository.Where(i => i.IsActive && ownerDoctorIds.Contains(i.DoctorId)))
                .ToListAsync();

            var balances = await _stockBalanceRepository
                .Where(b => b.HealthEntityId == healthEntityId && ownerDoctorIds.Contains(b.InventoryItem.DoctorId))
                .Select(b => new { b.InventoryItemId, b.Quantity, b.LastUpdated })
                .ToListAsync();

            return items.Select(i =>
            {
                var balance = balances.FirstOrDefault(b => b.InventoryItemId == i.Id);
                var quantity = balance?.Quantity ?? 0;
                var unit = Localize(lang, i.Unit, i.UnitAr);
                var below = IsBelow(quantity, i.MinimumThreshold);

                return (i, new StockItemDto
                {
                    InventoryItemId = i.Id,
                    Name = Localize(lang, i.Name, i.NameAr),
                    Sku = i.Sku,
                    CategoryId = i.Category,
                    CategoryName = InventoryLookupNames.Category(i.Category, lang),
                    Unit = unit,
                    Quantity = quantity,
                    QuantityText = QuantityText(quantity, unit),
                    MinimumThreshold = i.MinimumThreshold,
                    MinimumThresholdText = i.MinimumThreshold == null ? null : QuantityText(i.MinimumThreshold.Value, unit),
                    IsBelowThreshold = below,
                    ReorderLevel = i.ReorderLevel,
                    ReorderQuantity = i.ReorderQuantity,
                    NeedsReorder = NeedsReorder(quantity, i.ReorderLevel, i.MinimumThreshold),
                    StockLevelName = InventoryLookupNames.StockLevel(below, NeedsReorder(quantity, i.ReorderLevel, i.MinimumThreshold), lang),
                    StockStatusName = InventoryLookupNames.StockStatus(below, lang),
                    LastUpdated = balance?.LastUpdated
                });
            })
            .OrderByDescending(x => x.Item2.IsBelowThreshold)
            .ThenBy(x => x.Item2.CategoryId)
            .ThenBy(x => x.Item2.Name)
            .ToList();
        }

        // ── Lookups & overview ───────────────────────────────────────
        public IResponse<GetInventoryLookupsDto> GetLookups(string lang)
        {
            List<InventoryLookupDto> Build<TEnum>(Func<int, string> name) where TEnum : Enum
            {
                return Enum.GetValues(typeof(TEnum)).Cast<TEnum>()
                    .Select(v => new InventoryLookupDto { Id = Convert.ToInt32(v), Name = name(Convert.ToInt32(v)) })
                    .ToList();
            }

            return new Response<GetInventoryLookupsDto>
            {
                Data = new GetInventoryLookupsDto
                {
                    Categories = Build<InventoryItemCategory>(v => InventoryLookupNames.Category(v, lang)),
                    PaymentMethods = Build<SupplierPaymentMethod>(v => InventoryLookupNames.PaymentMethod((SupplierPaymentMethod)v, lang)),
                    AdjustmentReasons = Build<StockAdjustmentReason>(v => InventoryLookupNames.AdjustmentReason(v, lang)),
                    PurchaseOrderStatuses = Build<PurchaseOrderStatus>(v => InventoryLookupNames.PurchaseOrderStatus(v, lang)),
                    StockStatuses = new List<InventoryLookupDto>
                    {
                        new InventoryLookupDto { Id = 1, Name = InventoryLookupNames.StockStatus(true, lang) },
                        new InventoryLookupDto { Id = 2, Name = InventoryLookupNames.StockStatus(false, lang) },
                        new InventoryLookupDto { Id = 3, Name = InventoryLookupNames.StockLevel(false, true, lang) }
                    },
                    PurchaseRequestStatuses = Build<PurchaseRequestStatus>(v => InventoryLookupNames.PurchaseRequestStatus(v, lang)),
                    QuotationStatuses = Build<SupplierQuotationStatus>(v => InventoryLookupNames.QuotationStatus(v, lang)),
                    MovementTypes = Build<StockMovementType>(v => InventoryLookupNames.MovementType(v, null, lang)),
                    ContractTypes = Build<EmployeeContractType>(v => InventoryLookupNames.ContractType(v, lang))
                }
            };
        }

        public async Task<IResponse<GetInventoryOverviewDto>> GetOverviewAsync(int healthEntityId, int userId, string lang)
        {
            var response = new Response<GetInventoryOverviewDto>();
            try
            {
                if (!await _accessService.CanOperateHealthEntityAsync(userId, healthEntityId))
                    return Forbidden<GetInventoryOverviewDto>(lang);

                var clinicName = await GetClinicNameAsync(healthEntityId, lang);
                var stock = await LoadClinicStockAsync(healthEntityId, lang);
                var lowStock = stock.Where(s => s.Dto.IsBelowThreshold).Select(s => s.Dto).ToList();

                var pendingOrders = await _purchaseOrderRepository
                    .Where(o => o.HealthEntityId == healthEntityId
                        && (o.Status == (int)PurchaseOrderStatus.Pending || o.Status == (int)PurchaseOrderStatus.PartiallyReceived))
                    .CountAsync();

                var invoices = await _supplierInvoiceRepository
                    .Where(i => i.PurchaseOrderId != null && i.PurchaseOrder.HealthEntityId == healthEntityId && i.Status != (int)SupplierInvoiceStatus.Paid)
                    .Select(i => new { i.TotalAmount, Paid = i.SupplierPayments.Sum(p => (decimal?)p.Amount) })
                    .ToListAsync();

                response.Data = new GetInventoryOverviewDto
                {
                    HealthEntityId = healthEntityId,
                    ClinicName = clinicName,
                    CatalogItemsCount = stock.Count,
                    LowStockItemsCount = lowStock.Count,
                    PendingPurchaseOrdersCount = pendingOrders,
                    SuppliersTotalDebt = invoices.Sum(i => i.TotalAmount - (i.Paid ?? 0)),
                    LowStockAlertText = lowStock.Count == 0 ? null : lowStock.Count == 1
                        ? Localize(lang,
                            $"Urgent: 1 item reached or dropped below the minimum level in ({clinicName})",
                            $"تنبيه عاجل: صنف واحد وصل أو انخفض عن حد الأمان الأدنى في ({clinicName})")
                        : Localize(lang,
                            $"Urgent: {lowStock.Count} items reached or dropped below the minimum level in ({clinicName})",
                            $"تنبيه عاجل: {lowStock.Count} أصناف وصلت أو انخفضت عن حد الأمان الأدنى في ({clinicName})"),
                    LowStockItems = lowStock
                };
            }
            catch (Exception ex)
            {
                return ServerError<GetInventoryOverviewDto>(ex);
            }
            return response;
        }

        // ── Stock ────────────────────────────────────────────────────
        public async Task<IResponse<GetStockBalanceDto>> GetStockBalanceAsync(GetStockBalanceRequestDto request, int userId, string lang)
        {
            var response = new Response<GetStockBalanceDto>();
            try
            {
                if (!await _accessService.CanOperateHealthEntityAsync(userId, request.HealthEntityId))
                    return Forbidden<GetStockBalanceDto>(lang);

                var search = Clean(request.Search);
                var rows = (await LoadClinicStockAsync(request.HealthEntityId, lang))
                    .Where(s => request.CategoryId == null || s.Item.Category == request.CategoryId)
                    .Where(s => MatchesSearch(s.Item, search, lang))
                    .Select(s => s.Dto)
                    .ToList();

                var items = rows;
                if (request.StockStatusId == 1)
                    items = rows.Where(r => r.IsBelowThreshold).ToList();
                else if (request.StockStatusId == 2)
                    items = rows.Where(r => !r.IsBelowThreshold).ToList();
                else if (request.StockStatusId == 3)
                    items = rows.Where(r => r.NeedsReorder).ToList();

                response.Data = new GetStockBalanceDto
                {
                    BelowThresholdCount = rows.Count(r => r.IsBelowThreshold),
                    SufficientCount = rows.Count(r => !r.IsBelowThreshold),
                    Items = items
                };
            }
            catch (Exception ex)
            {
                return ServerError<GetStockBalanceDto>(ex);
            }
            return response;
        }

        public async Task<IResponse<AdjustStockResultDto>> AdjustStockAsync(AdjustStockDto dto, int userId, string lang)
        {
            var response = new Response<AdjustStockResultDto>();
            try
            {
                if (!InventoryLookupNames.IsDefined<StockAdjustmentReason>(dto.ReasonId))
                    return Error<AdjustStockResultDto>(400, Localize(lang, "Invalid adjustment reason.", "سبب التعديل غير صحيح."));
                if (dto.NewQuantity < 0)
                    return Error<AdjustStockResultDto>(400, Localize(lang, "Quantity cannot be negative.", "الرصيد لا يمكن أن يكون بالسالب."));

                // Sensitive operation (US-INV-6): clinic owner only
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return Forbidden<AdjustStockResultDto>(lang);

                var ownerDoctorIds = OwnerDoctorIds(dto.HealthEntityId);
                var item = await _inventoryItemRepository
                    .Where(i => i.Id == dto.InventoryItemId && i.IsActive && ownerDoctorIds.Contains(i.DoctorId))
                    .FirstOrDefaultAsync();
                if (item == null)
                    return Error<AdjustStockResultDto>(404, Localize(lang, "Item not found in this clinic's catalog.", "الصنف غير موجود في كتالوج هذه العيادة."));

                var balance = await GetOrCreateStockBalanceAsync(dto.HealthEntityId, dto.InventoryItemId);
                var previous = balance.Quantity;
                balance.Quantity = dto.NewQuantity;
                balance.LastUpdated = DateTime.Now;
                if (balance.Id > 0)
                    _stockBalanceRepository.Update(balance);

                await _stockMovementRepository.AddAsync(new StockMovement
                {
                    HealthEntityId = dto.HealthEntityId,
                    InventoryItemId = dto.InventoryItemId,
                    MovementType = (int)StockMovementType.Adjustment,
                    Quantity = dto.NewQuantity - previous,
                    ReferenceType = "ManualAdjustment",
                    AdjustmentReason = dto.ReasonId,
                    MovementDate = DateTime.Now,
                    Notes = Clean(dto.Notes),
                    CreatedByUserId = userId
                });

                var alert = item.MinimumThreshold != null && previous > item.MinimumThreshold.Value && dto.NewQuantity <= item.MinimumThreshold.Value;
                if (alert)
                    await NotifyLowStockAsync(item, await GetClinicNameAsync(dto.HealthEntityId, "ar"), dto.NewQuantity);

                _unitOfWork.Commit();

                response.Data = new AdjustStockResultDto
                {
                    InventoryItemId = item.Id,
                    PreviousQuantity = previous,
                    NewQuantity = dto.NewQuantity,
                    Difference = dto.NewQuantity - previous,
                    IsBelowThreshold = IsBelow(dto.NewQuantity, item.MinimumThreshold),
                    LowStockAlertSent = alert
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<AdjustStockResultDto>(ex);
            }
            return response;
        }

        public async Task<IResponse<List<GetDispensableItemDto>>> GetDispensableItemsAsync(int healthEntityId, int userId, string lang)
        {
            var response = new Response<List<GetDispensableItemDto>>();
            try
            {
                if (!await _accessService.CanOperateHealthEntityAsync(userId, healthEntityId))
                    return Forbidden<List<GetDispensableItemDto>>(lang);

                var availableLabel = Localize(lang, "Available", "المتوفر حالياً");

                response.Data = (await LoadClinicStockAsync(healthEntityId, lang))
                    .Select(s => new GetDispensableItemDto
                    {
                        InventoryItemId = s.Dto.InventoryItemId,
                        Name = s.Dto.Name,
                        Unit = s.Dto.Unit,
                        AvailableQuantity = s.Dto.Quantity,
                        MinimumThreshold = s.Dto.MinimumThreshold,
                        IsBelowThreshold = s.Dto.IsBelowThreshold,
                        DisplayName = $"{s.Dto.Name} ({availableLabel}: {s.Dto.QuantityText})"
                    })
                    .OrderBy(i => i.AvailableQuantity <= 0).ThenBy(i => i.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<GetDispensableItemDto>>(ex);
            }
            return response;
        }

        public async Task<IResponse<DispenseToPatientResultDto>> DispenseToPatientAsync(DispenseToPatientDto dto, int userId, string lang)
        {
            var response = new Response<DispenseToPatientResultDto>();
            try
            {
                if (dto.Quantity <= 0)
                    return Error<DispenseToPatientResultDto>(400, Localize(lang, "Quantity must be greater than zero.", "الكمية المصروفة يجب أن تكون أكبر من صفر."));

                // Owner doctor or clinic employee (US-INV-5)
                if (!await _accessService.CanOperateHealthEntityAsync(userId, dto.HealthEntityId))
                    return Forbidden<DispenseToPatientResultDto>(lang);

                var ownerDoctorIds = OwnerDoctorIds(dto.HealthEntityId);
                var item = await _inventoryItemRepository
                    .Where(i => i.Id == dto.InventoryItemId && i.IsActive && ownerDoctorIds.Contains(i.DoctorId))
                    .FirstOrDefaultAsync();
                if (item == null)
                    return Error<DispenseToPatientResultDto>(404, Localize(lang, "Item not found in this clinic's catalog.", "الصنف غير موجود في كتالوج هذه العيادة."));

                if (dto.PatientId != null && !await _patientRepository.Where(p => p.Id == dto.PatientId).AnyAsync())
                    return Error<DispenseToPatientResultDto>(404, Localize(lang, "Patient not found.", "المريض غير موجود."));

                var balance = await _stockBalanceRepository
                    .Where(b => b.HealthEntityId == dto.HealthEntityId && b.InventoryItemId == dto.InventoryItemId)
                    .FirstOrDefaultAsync();

                var unit = Localize(lang, item.Unit, item.UnitAr);
                var available = balance?.Quantity ?? 0;
                if (dto.Quantity > available)
                    return Error<DispenseToPatientResultDto>(400, Localize(lang,
                        $"Requested quantity exceeds available stock ({QuantityText(available, unit)}).",
                        $"الكمية المطلوبة أكبر من الرصيد المتوفر بالعيادة ({QuantityText(available, unit)})."));

                var previous = balance.Quantity;
                balance.Quantity -= dto.Quantity;
                balance.LastUpdated = DateTime.Now;
                _stockBalanceRepository.Update(balance);

                var movement = new StockMovement
                {
                    HealthEntityId = dto.HealthEntityId,
                    InventoryItemId = dto.InventoryItemId,
                    MovementType = (int)StockMovementType.Out,
                    Quantity = dto.Quantity,
                    ReferenceType = "Consumption",
                    MovementDate = DateTime.Now,
                    Notes = Clean(dto.Notes),
                    PatientId = dto.PatientId,
                    PatientName = Clean(dto.PatientName),
                    PrescriptionNumber = Clean(dto.PrescriptionNumber),
                    CreatedByUserId = userId
                };
                await _stockMovementRepository.AddAsync(movement);

                // Alert only when this dispense crosses the minimum, not on every dispense below it
                var threshold = item.MinimumThreshold;
                var alert = threshold != null && previous > threshold.Value && balance.Quantity <= threshold.Value;
                if (alert)
                    await NotifyLowStockAsync(item, await GetClinicNameAsync(dto.HealthEntityId, "ar"), balance.Quantity);

                _unitOfWork.Commit();

                response.Data = new DispenseToPatientResultDto
                {
                    StockMovementId = movement.Id,
                    InventoryItemId = item.Id,
                    ItemName = Localize(lang, item.Name, item.NameAr),
                    Unit = unit,
                    DispensedQuantity = dto.Quantity,
                    RemainingQuantity = balance.Quantity,
                    MinimumThreshold = threshold,
                    IsBelowThreshold = IsBelow(balance.Quantity, threshold),
                    LowStockAlertSent = alert
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<DispenseToPatientResultDto>(ex);
            }
            return response;
        }

        // ── Catalog ──────────────────────────────────────────────────
        public async Task<IResponse<List<CatalogItemDto>>> GetCatalogAsync(GetCatalogRequestDto request, int userId, string lang)
        {
            var response = new Response<List<CatalogItemDto>>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<List<CatalogItemDto>>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinics = await GetOwnedClinicsAsync(doctorId.Value, lang);
                var clinicIds = clinics.Select(c => c.Id).ToList();

                var search = Clean(request.Search);
                var items = (await ToItemRows(_inventoryItemRepository.Where(i => i.DoctorId == doctorId && i.IsActive)).ToListAsync())
                    .Where(i => request.CategoryId == null || i.Category == request.CategoryId)
                    .Where(i => MatchesSearch(i, search, lang))
                    .ToList();

                var balances = await _stockBalanceRepository
                    .Where(b => b.InventoryItem.DoctorId == doctorId && clinicIds.Contains(b.HealthEntityId))
                    .Select(b => new { b.InventoryItemId, b.HealthEntityId, b.Quantity })
                    .ToListAsync();

                response.Data = items
                    .Select(i =>
                    {
                        var unit = Localize(lang, i.Unit, i.UnitAr);
                        var perClinic = clinics.Select(c =>
                        {
                            var quantity = balances.Where(b => b.InventoryItemId == i.Id && b.HealthEntityId == c.Id).Sum(b => b.Quantity);
                            return new CatalogClinicBalanceDto
                            {
                                HealthEntityId = c.Id,
                                ClinicName = c.Name,
                                Quantity = quantity,
                                QuantityText = QuantityText(quantity, unit),
                                IsBelowThreshold = IsBelow(quantity, i.MinimumThreshold)
                            };
                        }).ToList();
                        var total = perClinic.Sum(c => c.Quantity);

                        return new CatalogItemDto
                        {
                            Id = i.Id,
                            Name = Localize(lang, i.Name, i.NameAr),
                            Unit = unit,
                            NameEn = i.Name,
                            NameAr = i.NameAr,
                            UnitEn = i.Unit,
                            UnitAr = i.UnitAr,
                            Sku = i.Sku,
                            CategoryId = i.Category,
                            CategoryName = InventoryLookupNames.Category(i.Category, lang),
                            MinimumThreshold = i.MinimumThreshold,
                            ReorderLevel = i.ReorderLevel,
                            ReorderQuantity = i.ReorderQuantity,
                            PurchasePrice = i.PurchasePrice,
                            TotalQuantity = total,
                            TotalQuantityText = QuantityText(total, unit),
                            Clinics = perClinic
                        };
                    })
                    .OrderBy(i => i.CategoryId).ThenBy(i => i.Name)
                    .ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<CatalogItemDto>>(ex);
            }
            return response;
        }

        private async Task<string> ValidateItemAsync(CreateInventoryItemDto dto, int doctorId, int? existingId, string lang)
        {
            if (Clean(dto.Name) == null && Clean(dto.NameAr) == null)
                return Localize(lang, "Item name is required (Arabic or English).", "اسم الصنف مطلوب (بالعربي أو الإنجليزي).");
            if (!InventoryLookupNames.IsDefined<InventoryItemCategory>(dto.CategoryId))
                return Localize(lang, "Invalid category.", "التصنيف غير صحيح.");
            if (dto.MinimumThreshold < 0)
                return Localize(lang, "Minimum threshold cannot be negative.", "حد التنبيه لا يمكن أن يكون بالسالب.");
            if (dto.PurchasePrice < 0)
                return Localize(lang, "Purchase price cannot be negative.", "سعر الشراء لا يمكن أن يكون بالسالب.");
            if (dto.ReorderLevel < 0 || dto.ReorderQuantity < 0)
                return Localize(lang, "Reorder level and quantity cannot be negative.", "حد الشراء وكمية إعادة الطلب لا يمكن أن تكون بالسالب.");
            if (dto.ReorderLevel != null && dto.ReorderLevel < dto.MinimumThreshold)
                return Localize(lang,
                    "The purchase (reorder) level must be greater than or equal to the critical minimum.",
                    "حد الشراء يجب أن يكون أكبر من أو يساوي الحد الحرج.");

            var sku = Clean(dto.Sku);
            if (sku != null && await _inventoryItemRepository
                    .Where(i => i.DoctorId == doctorId && i.IsActive && i.Sku == sku && i.Id != (existingId ?? 0))
                    .AnyAsync())
                return Localize(lang, $"SKU \"{sku}\" is already used by another item.", $"كود الصنف \"{sku}\" مستخدم لصنف آخر.");

            return null;
        }

        private static void ApplyItem(InventoryItem item, CreateInventoryItemDto dto)
        {
            item.Name = Clean(dto.Name);
            item.NameAr = Clean(dto.NameAr);
            item.Sku = Clean(dto.Sku);
            item.Category = dto.CategoryId;
            item.Unit = Clean(dto.Unit);
            item.UnitAr = Clean(dto.UnitAr);
            item.MinimumThreshold = dto.MinimumThreshold;
            item.PurchasePrice = dto.PurchasePrice;
            item.ReorderLevel = dto.ReorderLevel;
            item.ReorderQuantity = dto.ReorderQuantity;
        }

        public async Task<IResponse<int>> CreateInventoryItemAsync(CreateInventoryItemDto dto, int userId, string lang)
        {
            var response = new Response<int>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<int>(404, ErrorMessage.CreateDoctorProfileFirst);

                var error = await ValidateItemAsync(dto, doctorId.Value, null, lang);
                if (error != null)
                    return Error<int>(400, error);

                var item = new InventoryItem { DoctorId = doctorId.Value, IsActive = true, CreatedDate = DateTime.Now };
                ApplyItem(item, dto);

                await _inventoryItemRepository.AddAsync(item);
                _unitOfWork.Commit();

                response.Data = item.Id;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<int>(ex);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> UpdateInventoryItemAsync(UpdateInventoryItemDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<OperationStatues>(404, ErrorMessage.CreateDoctorProfileFirst);

                var item = await _inventoryItemRepository.Where(i => i.Id == dto.Id && i.DoctorId == doctorId && i.IsActive).FirstOrDefaultAsync();
                if (item == null)
                    return Error<OperationStatues>(404, Localize(lang, "Item not found.", "الصنف غير موجود."));

                var error = await ValidateItemAsync(dto, doctorId.Value, dto.Id, lang);
                if (error != null)
                    return Error<OperationStatues>(400, error);

                ApplyItem(item, dto);
                _inventoryItemRepository.Update(item);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> DeleteInventoryItemAsync(InventoryIdDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<OperationStatues>(404, ErrorMessage.CreateDoctorProfileFirst);

                var item = await _inventoryItemRepository.Where(i => i.Id == dto.Id && i.DoctorId == doctorId && i.IsActive).FirstOrDefaultAsync();
                if (item == null)
                    return Error<OperationStatues>(404, Localize(lang, "Item not found.", "الصنف غير موجود."));

                var inPendingOrder = await _purchaseOrderRepository
                    .Where(o => (o.Status == (int)PurchaseOrderStatus.Pending || o.Status == (int)PurchaseOrderStatus.PartiallyReceived)
                        && o.PurchaseOrderItems.Any(l => l.InventoryItemId == dto.Id && l.ReceivedQuantity < l.Quantity))
                    .AnyAsync();
                if (inPendingOrder)
                    return Error<OperationStatues>(400, Localize(lang,
                        "The item is in a pending purchase order. Receive or cancel the order first.",
                        "الصنف موجود في أمر شراء قيد التوريد. استلم الأمر أو ألغه أولاً."));

                // Soft delete keeps stock history and past orders intact
                item.IsActive = false;
                _inventoryItemRepository.Update(item);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
            return response;
        }

        // ── Suppliers ────────────────────────────────────────────────
        public async Task<IResponse<List<SupplierDto>>> GetSuppliersAsync(int? healthEntityId, int userId, string lang)
        {
            var response = new Response<List<SupplierDto>>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<List<SupplierDto>>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinicIds = (await GetOwnedClinicsAsync(doctorId.Value, lang)).Select(c => c.Id).ToList();
                if (healthEntityId != null)
                {
                    if (!clinicIds.Contains(healthEntityId.Value))
                        return Forbidden<List<SupplierDto>>(lang);
                    clinicIds = new List<int> { healthEntityId.Value };
                }

                var suppliers = await _supplierRepository
                    .Where(s => s.DoctorId == doctorId && s.IsActive)
                    .OrderBy(s => s.Name)
                    .ToListAsync();

                var invoices = await _supplierInvoiceRepository
                    .Where(i => i.Supplier.DoctorId == doctorId && i.PurchaseOrderId != null && clinicIds.Contains(i.PurchaseOrder.HealthEntityId))
                    .Select(i => new { i.SupplierId, i.TotalAmount, Paid = i.SupplierPayments.Sum(p => (decimal?)p.Amount) })
                    .ToListAsync();

                response.Data = suppliers.Select(s =>
                {
                    var supplierInvoices = invoices.Where(i => i.SupplierId == s.Id).ToList();
                    var invoiced = supplierInvoices.Sum(i => i.TotalAmount);
                    var paid = supplierInvoices.Sum(i => i.Paid ?? 0);
                    return new SupplierDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        ContactPersonName = s.ContactPersonName,
                        Phone = s.Phone,
                        Email = s.Email,
                        TaxRegistrationNumber = s.TaxRegistrationNumber,
                        CommercialRegistrationNumber = s.CommercialRegistrationNumber,
                        Address = s.Address,
                        TotalInvoiced = invoiced,
                        TotalPaid = paid,
                        Balance = invoiced - paid
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<SupplierDto>>(ex);
            }
            return response;
        }

        private async Task<string> ValidateSupplierAsync(CreateSupplierDto dto, int doctorId, int? existingId, string lang)
        {
            var name = Clean(dto.Name);
            if (name == null)
                return Localize(lang, "Supplier name is required.", "اسم المورد مطلوب.");
            if (Clean(dto.Phone) == null)
                return Localize(lang, "Phone number is required.", "رقم الهاتف مطلوب.");

            var email = Clean(dto.Email);
            if (email != null)
            {
                try { _ = new System.Net.Mail.MailAddress(email); }
                catch (FormatException) { return Localize(lang, "Invalid email address.", "البريد الإلكتروني غير صحيح."); }
            }

            if (await _supplierRepository.Where(s => s.DoctorId == doctorId && s.IsActive && s.Name == name && s.Id != (existingId ?? 0)).AnyAsync())
                return Localize(lang, $"A supplier named \"{name}\" already exists.", $"يوجد مورد مسجل بنفس الاسم \"{name}\".");

            return null;
        }

        private static void ApplySupplier(Supplier supplier, CreateSupplierDto dto)
        {
            supplier.Name = Clean(dto.Name);
            supplier.ContactPersonName = Clean(dto.ContactPersonName);
            supplier.Phone = Clean(dto.Phone);
            supplier.Email = Clean(dto.Email);
            supplier.TaxRegistrationNumber = Clean(dto.TaxRegistrationNumber);
            supplier.CommercialRegistrationNumber = Clean(dto.CommercialRegistrationNumber);
            supplier.Address = Clean(dto.Address);
        }

        public async Task<IResponse<int>> CreateSupplierAsync(CreateSupplierDto dto, int userId, string lang)
        {
            var response = new Response<int>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<int>(404, ErrorMessage.CreateDoctorProfileFirst);

                var error = await ValidateSupplierAsync(dto, doctorId.Value, null, lang);
                if (error != null)
                    return Error<int>(400, error);

                // Registered under the doctor and shared by all of the doctor's clinics (US-INV-1)
                var supplier = new Supplier { DoctorId = doctorId.Value, IsActive = true, CreatedDate = DateTime.Now };
                ApplySupplier(supplier, dto);

                await _supplierRepository.AddAsync(supplier);
                _unitOfWork.Commit();

                response.Data = supplier.Id;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<int>(ex);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> UpdateSupplierAsync(UpdateSupplierDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<OperationStatues>(404, ErrorMessage.CreateDoctorProfileFirst);

                var supplier = await _supplierRepository.Where(s => s.Id == dto.Id && s.DoctorId == doctorId && s.IsActive).FirstOrDefaultAsync();
                if (supplier == null)
                    return Error<OperationStatues>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                var error = await ValidateSupplierAsync(dto, doctorId.Value, dto.Id, lang);
                if (error != null)
                    return Error<OperationStatues>(400, error);

                ApplySupplier(supplier, dto);
                _supplierRepository.Update(supplier);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> DeleteSupplierAsync(InventoryIdDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<OperationStatues>(404, ErrorMessage.CreateDoctorProfileFirst);

                var supplier = await _supplierRepository.Where(s => s.Id == dto.Id && s.DoctorId == doctorId && s.IsActive).FirstOrDefaultAsync();
                if (supplier == null)
                    return Error<OperationStatues>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                var hasPendingOrders = await _purchaseOrderRepository
                    .Where(o => o.SupplierId == dto.Id
                        && (o.Status == (int)PurchaseOrderStatus.Pending || o.Status == (int)PurchaseOrderStatus.PartiallyReceived))
                    .AnyAsync();
                var openInvoices = await _supplierInvoiceRepository
                    .Where(i => i.SupplierId == dto.Id && i.Status != (int)SupplierInvoiceStatus.Paid)
                    .AnyAsync();
                if (hasPendingOrders || openInvoices)
                    return Error<OperationStatues>(400, Localize(lang,
                        "The supplier has pending purchase orders or unpaid invoices.",
                        "المورد لديه أوامر شراء قيد التوريد أو فواتير غير مسددة."));

                supplier.IsActive = false;
                _supplierRepository.Update(supplier);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
            return response;
        }

        public async Task<IResponse<List<SupplierInvoiceDto>>> GetSupplierInvoicesAsync(GetSupplierInvoicesRequestDto request, int userId, string lang)
        {
            var response = new Response<List<SupplierInvoiceDto>>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<List<SupplierInvoiceDto>>(404, ErrorMessage.CreateDoctorProfileFirst);

                var supplier = await _supplierRepository
                    .Where(s => s.Id == request.SupplierId && s.DoctorId == doctorId)
                    .Select(s => new { s.Id, s.Name })
                    .FirstOrDefaultAsync();
                if (supplier == null)
                    return Error<List<SupplierInvoiceDto>>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                var clinics = await GetOwnedClinicsAsync(doctorId.Value, lang);
                var clinicIds = clinics.Select(c => c.Id).ToList();
                if (request.HealthEntityId != null)
                {
                    if (!clinicIds.Contains(request.HealthEntityId.Value))
                        return Forbidden<List<SupplierInvoiceDto>>(lang);
                    clinicIds = new List<int> { request.HealthEntityId.Value };
                }

                var query = _supplierInvoiceRepository
                    .Where(i => i.SupplierId == request.SupplierId && i.PurchaseOrderId != null && clinicIds.Contains(i.PurchaseOrder.HealthEntityId));
                if (request.OpenOnly)
                    query = query.Where(i => i.Status != (int)SupplierInvoiceStatus.Paid);

                var invoices = await query
                    .OrderByDescending(i => i.InvoiceDate)
                    .Select(i => new
                    {
                        i.Id,
                        i.InvoiceDate,
                        i.DueDate,
                        i.Status,
                        i.TotalAmount,
                        i.PurchaseOrderId,
                        OrderDate = i.PurchaseOrder.OrderDate,
                        i.PurchaseOrder.HealthEntityId,
                        Payments = i.SupplierPayments.Select(p => new { p.Id, p.Amount, p.PaymentDate, p.PaymentMethod, p.ReferenceNumber, p.Notes }).ToList()
                    })
                    .ToListAsync();

                response.Data = invoices.Select(i =>
                {
                    var paid = i.Payments.Sum(p => p.Amount);
                    return new SupplierInvoiceDto
                    {
                        Id = i.Id,
                        InvoiceNumber = InvoiceNumber(i.InvoiceDate, i.Id),
                        SupplierId = supplier.Id,
                        SupplierName = supplier.Name,
                        PurchaseOrderId = i.PurchaseOrderId,
                        PurchaseOrderNumber = i.PurchaseOrderId == null ? null : OrderNumber(i.OrderDate, i.PurchaseOrderId.Value),
                        HealthEntityId = i.HealthEntityId,
                        ClinicName = clinics.FirstOrDefault(c => c.Id == i.HealthEntityId)?.Name,
                        TotalAmount = i.TotalAmount,
                        PaidAmount = paid,
                        RemainingAmount = i.TotalAmount - paid,
                        InvoiceDate = i.InvoiceDate,
                        DueDate = i.DueDate,
                        StatusId = i.Status,
                        StatusName = InventoryLookupNames.InvoiceStatus(i.Status, lang),
                        Payments = i.Payments
                            .OrderBy(p => p.PaymentDate)
                            .Select(p => new SupplierPaymentDto
                            {
                                Id = p.Id,
                                VoucherNumber = VoucherNumber(p.PaymentDate, p.Id),
                                Amount = p.Amount,
                                PaymentDate = p.PaymentDate,
                                PaymentMethodName = InventoryLookupNames.PaymentMethod(p.PaymentMethod, lang),
                                ReferenceNumber = p.ReferenceNumber,
                                Notes = p.Notes
                            }).ToList()
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<SupplierInvoiceDto>>(ex);
            }
            return response;
        }

        public async Task<IResponse<SupplierPaymentResultDto>> CreateSupplierPaymentAsync(CreateSupplierPaymentDto dto, int userId, string lang)
        {
            var response = new Response<SupplierPaymentResultDto>();
            try
            {
                if (dto.Amount <= 0)
                    return Error<SupplierPaymentResultDto>(400, Localize(lang, "Amount must be greater than zero.", "مبلغ الدفعة يجب أن يكون أكبر من صفر."));
                if (!InventoryLookupNames.IsDefined<SupplierPaymentMethod>(dto.PaymentMethodId))
                    return Error<SupplierPaymentResultDto>(400, Localize(lang, "Invalid payment method.", "طريقة السداد غير صحيحة."));

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return Forbidden<SupplierPaymentResultDto>(lang);

                var doctorId = await GetDoctorIdAsync(userId);
                var supplierExists = await _supplierRepository.Where(s => s.Id == dto.SupplierId && s.DoctorId == doctorId).AnyAsync();
                if (!supplierExists)
                    return Error<SupplierPaymentResultDto>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                // US-INV-8: pay the clinic's oldest open invoices first
                var openInvoices = await _supplierInvoiceRepository
                    .Where(i => i.SupplierId == dto.SupplierId
                        && i.Status != (int)SupplierInvoiceStatus.Paid
                        && i.PurchaseOrderId != null
                        && i.PurchaseOrder.HealthEntityId == dto.HealthEntityId)
                    .Include(i => i.SupplierPayments)
                    .OrderBy(i => i.InvoiceDate).ThenBy(i => i.Id)
                    .ToListAsync();

                var debt = openInvoices.Sum(i => i.TotalAmount - i.SupplierPayments.Sum(p => p.Amount));
                if (debt <= 0)
                    return Error<SupplierPaymentResultDto>(400, Localize(lang,
                        "This supplier has no outstanding balance at this clinic.",
                        "لا توجد مديونية مستحقة لهذا المورد في هذه العيادة."));
                if (dto.Amount > debt)
                    return Error<SupplierPaymentResultDto>(400, Localize(lang,
                        $"Amount exceeds the outstanding balance ({debt.ToString("0.##", CultureInfo.InvariantCulture)} EGP).",
                        $"المبلغ أكبر من المديونية المستحقة ({debt.ToString("0.##", CultureInfo.InvariantCulture)} ج.م)."));

                var now = DateTime.Now;
                var remaining = dto.Amount;
                var allocations = new List<(SupplierPayment Payment, SupplierPaymentAllocationDto Dto)>();

                foreach (var invoice in openInvoices)
                {
                    if (remaining <= 0)
                        break;

                    var paidSoFar = invoice.SupplierPayments.Sum(p => p.Amount);
                    var open = invoice.TotalAmount - paidSoFar;
                    if (open <= 0)
                        continue;

                    var pay = Math.Min(open, remaining);
                    var payment = new SupplierPayment
                    {
                        SupplierInvoiceId = invoice.Id,
                        Amount = pay,
                        PaymentDate = now,
                        PaymentMethod = ((SupplierPaymentMethod)dto.PaymentMethodId).ToString(),
                        ReferenceNumber = Clean(dto.ReferenceNumber),
                        Notes = Clean(dto.Notes),
                        CreatedByUserId = userId
                    };
                    await _supplierPaymentRepository.AddAsync(payment);

                    invoice.Status = paidSoFar + pay >= invoice.TotalAmount
                        ? (int)SupplierInvoiceStatus.Paid
                        : (int)SupplierInvoiceStatus.PartiallyPaid;
                    _supplierInvoiceRepository.Update(invoice);

                    allocations.Add((payment, new SupplierPaymentAllocationDto
                    {
                        InvoiceId = invoice.Id,
                        InvoiceNumber = InvoiceNumber(invoice.InvoiceDate, invoice.Id),
                        Amount = pay,
                        StatusName = InventoryLookupNames.InvoiceStatus(invoice.Status, lang)
                    }));
                    remaining -= pay;
                }

                _unitOfWork.Commit();

                response.Data = new SupplierPaymentResultDto
                {
                    SupplierId = dto.SupplierId,
                    PaidAmount = dto.Amount,
                    RemainingBalance = debt - dto.Amount,
                    Allocations = allocations.Select(a =>
                    {
                        a.Dto.PaymentId = a.Payment.Id;
                        a.Dto.VoucherNumber = VoucherNumber(a.Payment.PaymentDate, a.Payment.Id);
                        return a.Dto;
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<SupplierPaymentResultDto>(ex);
            }
            return response;
        }

        // ── Purchase orders ──────────────────────────────────────────
        public async Task<IResponse<List<PurchaseOrderDto>>> GetPurchaseOrdersAsync(GetPurchaseOrdersRequestDto request, int userId, string lang)
        {
            var response = new Response<List<PurchaseOrderDto>>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<List<PurchaseOrderDto>>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinics = await GetOwnedClinicsAsync(doctorId.Value, lang);
                var clinicIds = clinics.Select(c => c.Id).ToList();
                if (request.HealthEntityId != null)
                {
                    if (!clinicIds.Contains(request.HealthEntityId.Value))
                        return Forbidden<List<PurchaseOrderDto>>(lang);
                    clinicIds = new List<int> { request.HealthEntityId.Value };
                }

                var query = _purchaseOrderRepository.Where(o => clinicIds.Contains(o.HealthEntityId));
                if (request.StatusId != null)
                    query = query.Where(o => o.Status == request.StatusId);

                var orders = await query
                    .OrderByDescending(o => o.OrderDate)
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderDate,
                        o.HealthEntityId,
                        o.SupplierId,
                        SupplierName = o.Supplier.Name,
                        SupplierPhone = o.Supplier.Phone,
                        o.Status,
                        o.Notes,
                        o.PurchaseRequestId,
                        o.SupplierQuotationId,
                        Lines = o.PurchaseOrderItems.Select(l => new
                        {
                            l.Id,
                            l.InventoryItemId,
                            l.InventoryItem.Name,
                            l.InventoryItem.NameAr,
                            l.InventoryItem.Sku,
                            l.InventoryItem.Unit,
                            l.InventoryItem.UnitAr,
                            l.Quantity,
                            l.UnitPrice,
                            l.ReceivedQuantity
                        }).ToList()
                    })
                    .ToListAsync();

                var orderIds = orders.Select(o => o.Id).ToList();
                var invoices = await _supplierInvoiceRepository
                    .Where(i => i.PurchaseOrderId != null && orderIds.Contains(i.PurchaseOrderId.Value))
                    .Select(i => new { i.Id, i.InvoiceDate, PurchaseOrderId = i.PurchaseOrderId.Value })
                    .ToListAsync();

                var receiptCounts = await _goodsReceiptRepository
                    .Where(r => orderIds.Contains(r.PurchaseOrderId))
                    .GroupBy(r => r.PurchaseOrderId)
                    .Select(g => new { PurchaseOrderId = g.Key, Count = g.Count() })
                    .ToListAsync();

                var requestIds = orders.Where(o => o.PurchaseRequestId != null).Select(o => o.PurchaseRequestId.Value).Distinct().ToList();
                var requests = await _purchaseRequestRepository
                    .Where(r => requestIds.Contains(r.Id))
                    .Select(r => new { r.Id, r.RequestDate })
                    .ToListAsync();

                response.Data = orders.Select(o =>
                {
                    var clinicName = clinics.FirstOrDefault(c => c.Id == o.HealthEntityId)?.Name;
                    var invoice = invoices.Where(i => i.PurchaseOrderId == o.Id).OrderByDescending(i => i.Id).FirstOrDefault();
                    var request = requests.FirstOrDefault(r => r.Id == o.PurchaseRequestId);

                    string statusMessage;
                    switch ((PurchaseOrderStatus)o.Status)
                    {
                        case PurchaseOrderStatus.Pending:
                            statusMessage = Localize(lang, $"Waiting for delivery from {o.SupplierName}", $"في انتظار استلام البضاعة من {o.SupplierName}");
                            break;
                        case PurchaseOrderStatus.PartiallyReceived:
                            statusMessage = Localize(lang,
                                $"Part of the goods was received into ({clinicName}); the rest is still due from {o.SupplierName}",
                                $"تم استلام جزء من البضاعة بمخزون ({clinicName}) والباقي في انتظار التوريد من {o.SupplierName}");
                            break;
                        case PurchaseOrderStatus.Received:
                            statusMessage = Localize(lang,
                                $"Quantities were added to the stock of ({clinicName}) and the invoice was generated",
                                $"تمت إضافة الكمية لمخزون ({clinicName}) وتم توليد الفاتورة");
                            break;
                        default:
                            statusMessage = Localize(lang, "The purchase order was cancelled", "تم إلغاء أمر الشراء");
                            break;
                    }

                    var lines = o.Lines.Select(l =>
                    {
                        var unit = Localize(lang, l.Unit, l.UnitAr);
                        return new PurchaseOrderLineDto
                        {
                            PurchaseOrderItemId = l.Id,
                            InventoryItemId = l.InventoryItemId,
                            Name = Localize(lang, l.Name, l.NameAr),
                            Sku = l.Sku,
                            Unit = unit,
                            Quantity = l.Quantity,
                            QuantityText = QuantityText(l.Quantity, unit),
                            UnitPrice = l.UnitPrice,
                            LineTotal = l.Quantity * l.UnitPrice,
                            ReceivedQuantity = l.ReceivedQuantity,
                            RemainingQuantity = Math.Max(l.Quantity - l.ReceivedQuantity, 0)
                        };
                    }).ToList();

                    return new PurchaseOrderDto
                    {
                        Id = o.Id,
                        OrderNumber = OrderNumber(o.OrderDate, o.Id),
                        OrderDate = o.OrderDate,
                        HealthEntityId = o.HealthEntityId,
                        ClinicName = clinicName,
                        SupplierId = o.SupplierId,
                        SupplierName = o.SupplierName,
                        SupplierPhone = o.SupplierPhone,
                        StatusId = o.Status,
                        StatusName = InventoryLookupNames.PurchaseOrderStatus(o.Status, lang),
                        StatusMessage = statusMessage,
                        Notes = o.Notes,
                        TotalAmount = lines.Sum(l => l.LineTotal),
                        CanReceive = IsOpenOrder(o.Status),
                        CanCancel = o.Status == (int)PurchaseOrderStatus.Pending,
                        InvoiceId = invoice?.Id,
                        InvoiceNumber = invoice == null ? null : InvoiceNumber(invoice.InvoiceDate, invoice.Id),
                        PurchaseRequestId = o.PurchaseRequestId,
                        RequestNumber = request == null ? null : RequestNumber(request.RequestDate, request.Id),
                        SupplierQuotationId = o.SupplierQuotationId,
                        ReceivedAmount = lines.Sum(l => l.ReceivedQuantity * l.UnitPrice),
                        GoodsReceiptsCount = receiptCounts.FirstOrDefault(r => r.PurchaseOrderId == o.Id)?.Count ?? 0,
                        Items = lines
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<PurchaseOrderDto>>(ex);
            }
            return response;
        }

        public async Task<IResponse<CreatePurchaseOrderResultDto>> CreatePurchaseOrderAsync(CreatePurchaseOrderDto dto, int userId, string lang)
        {
            var response = new Response<CreatePurchaseOrderResultDto>();
            try
            {
                if (dto.Items == null || dto.Items.Count == 0)
                    return Error<CreatePurchaseOrderResultDto>(400, Localize(lang, "Add at least one item to the order.", "أضف صنفاً واحداً على الأقل لأمر الشراء."));
                if (dto.Items.GroupBy(i => i.InventoryItemId).Any(g => g.Count() > 1))
                    return Error<CreatePurchaseOrderResultDto>(400, Localize(lang, "Each item can appear only once in the order.", "لا يمكن تكرار نفس الصنف في أمر الشراء."));
                if (dto.Items.Any(i => i.Quantity <= 0 || i.UnitPrice < 0))
                    return Error<CreatePurchaseOrderResultDto>(400, Localize(lang, "Quantities must be greater than zero and prices cannot be negative.", "الكميات يجب أن تكون أكبر من صفر والأسعار لا يمكن أن تكون بالسالب."));

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return Forbidden<CreatePurchaseOrderResultDto>(lang);

                var doctorId = await GetDoctorIdAsync(userId);
                var supplierExists = await _supplierRepository.Where(s => s.Id == dto.SupplierId && s.DoctorId == doctorId && s.IsActive).AnyAsync();
                if (!supplierExists)
                    return Error<CreatePurchaseOrderResultDto>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                var itemIds = dto.Items.Select(i => i.InventoryItemId).ToList();
                var catalog = await _inventoryItemRepository
                    .Where(i => itemIds.Contains(i.Id) && i.DoctorId == doctorId && i.IsActive)
                    .Select(i => new { i.Id, i.Name, i.NameAr, i.PurchasePrice })
                    .ToListAsync();
                if (catalog.Count != itemIds.Count)
                    return Error<CreatePurchaseOrderResultDto>(404, Localize(lang, "One or more items were not found in your catalog.", "صنف أو أكثر غير موجود في الكتالوج."));

                var order = new PurchaseOrder
                {
                    SupplierId = dto.SupplierId,
                    HealthEntityId = dto.HealthEntityId,
                    OrderDate = DateTime.Now,
                    Status = (int)PurchaseOrderStatus.Pending,
                    CreatedByUserId = userId,
                    Notes = Clean(dto.Notes),
                    CreatedDate = DateTime.Now
                };

                foreach (var line in dto.Items)
                {
                    var item = catalog.First(c => c.Id == line.InventoryItemId);
                    var unitPrice = line.UnitPrice ?? item.PurchasePrice;
                    if (unitPrice == null)
                        return Error<CreatePurchaseOrderResultDto>(400, Localize(lang,
                            $"Unit price is required for \"{Localize(lang, item.Name, item.NameAr)}\" (it has no purchase price).",
                            $"سعر الوحدة مطلوب للصنف \"{Localize(lang, item.Name, item.NameAr)}\" (لا يوجد له سعر شراء مسجل)."));

                    order.PurchaseOrderItems.Add(new PurchaseOrderItem
                    {
                        InventoryItemId = line.InventoryItemId,
                        Quantity = line.Quantity,
                        UnitPrice = unitPrice.Value
                    });
                }

                await _purchaseOrderRepository.AddAsync(order);
                _unitOfWork.Commit();

                response.Data = new CreatePurchaseOrderResultDto
                {
                    Id = order.Id,
                    OrderNumber = OrderNumber(order.OrderDate, order.Id),
                    TotalAmount = order.PurchaseOrderItems.Sum(l => l.Quantity * l.UnitPrice)
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<CreatePurchaseOrderResultDto>(ex);
            }
            return response;
        }

        /// <summary>تأكيد استلام البضاعة: receives everything still due on the order as one goods receipt.</summary>
        public async Task<IResponse<ReceivePurchaseOrderResultDto>> ReceivePurchaseOrderAsync(PurchaseOrderActionDto dto, int userId, string lang)
        {
            var lines = await _purchaseOrderRepository
                .Where(o => o.Id == dto.PurchaseOrderId)
                .SelectMany(o => o.PurchaseOrderItems)
                .Where(l => l.ReceivedQuantity < l.Quantity)
                .Select(l => new CreateGoodsReceiptItemDto { InventoryItemId = l.InventoryItemId, Quantity = l.Quantity - l.ReceivedQuantity })
                .ToListAsync();

            return await CreateGoodsReceiptAsync(new CreateGoodsReceiptDto
            {
                PurchaseOrderId = dto.PurchaseOrderId,
                Items = lines
            }, userId, lang);
        }

        // ── Goods receipts (إذن استلام) ──────────────────────────────
        /// <summary>
        /// Receives some or all of an order's remaining quantities: adds stock at the order's clinic, logs an "In"
        /// movement per line, updates the order status and generates the supplier invoice for the received value.
        /// </summary>
        public async Task<IResponse<ReceivePurchaseOrderResultDto>> CreateGoodsReceiptAsync(CreateGoodsReceiptDto dto, int userId, string lang)
        {
            var response = new Response<ReceivePurchaseOrderResultDto>();
            try
            {
                var order = await _purchaseOrderRepository
                    .Where(o => o.Id == dto.PurchaseOrderId)
                    .Include(o => o.PurchaseOrderItems).ThenInclude(l => l.InventoryItem)
                    .FirstOrDefaultAsync();
                if (order == null)
                    return Error<ReceivePurchaseOrderResultDto>(404, Localize(lang, "Purchase order not found.", "أمر الشراء غير موجود."));

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, order.HealthEntityId))
                    return Forbidden<ReceivePurchaseOrderResultDto>(lang);

                if (!IsOpenOrder(order.Status))
                    return Error<ReceivePurchaseOrderResultDto>(400, order.Status == (int)PurchaseOrderStatus.Received
                        ? Localize(lang, "This purchase order was already received.", "تم استلام أمر الشراء هذا من قبل.")
                        : Localize(lang, "A cancelled purchase order cannot be received.", "لا يمكن استلام أمر شراء ملغي."));

                var received = (dto.Items ?? new List<CreateGoodsReceiptItemDto>()).Where(i => i.Quantity > 0).ToList();
                if (received.Count == 0)
                    return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang, "Enter the received quantity of at least one item.", "أدخل الكمية المستلمة لصنف واحد على الأقل."));
                if (received.GroupBy(i => i.InventoryItemId).Any(g => g.Count() > 1))
                    return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang, "Each item can appear only once in the receipt.", "لا يمكن تكرار نفس الصنف في إذن الاستلام."));
                if (received.Any(i => i.UnitPrice < 0))
                    return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang, "Prices cannot be negative.", "الأسعار لا يمكن أن تكون بالسالب."));

                var now = DateTime.Now;
                var receiptDate = dto.ReceiptDate ?? now;
                if (receiptDate.Date < order.OrderDate.Date)
                    return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang, "The receipt date cannot be before the order date.", "تاريخ الاستلام لا يمكن أن يكون قبل تاريخ أمر الشراء."));
                if (receiptDate.Date > now.Date)
                    return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang, "The receipt date cannot be in the future.", "تاريخ الاستلام لا يمكن أن يكون في المستقبل."));

                // Validate every line before touching any tracked entity
                foreach (var line in received)
                {
                    var orderLine = order.PurchaseOrderItems.FirstOrDefault(l => l.InventoryItemId == line.InventoryItemId);
                    if (orderLine == null)
                        return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang, "An item is not on this purchase order.", "يوجد صنف غير موجود في أمر الشراء."));

                    var remaining = orderLine.Quantity - orderLine.ReceivedQuantity;
                    if (line.Quantity > remaining)
                    {
                        var name = Localize(lang, orderLine.InventoryItem?.Name, orderLine.InventoryItem?.NameAr);
                        var unit = Localize(lang, orderLine.InventoryItem?.Unit, orderLine.InventoryItem?.UnitAr);
                        return Error<ReceivePurchaseOrderResultDto>(400, Localize(lang,
                            $"Received quantity of \"{name}\" exceeds the remaining ordered quantity ({QuantityText(remaining, unit)}).",
                            $"الكمية المستلمة من \"{name}\" أكبر من المتبقي في أمر الشراء ({QuantityText(remaining, unit)})."));
                    }
                }

                var receipt = new GoodsReceipt
                {
                    PurchaseOrderId = order.Id,
                    HealthEntityId = order.HealthEntityId,
                    ReceiptDate = receiptDate,
                    SupplierDeliveryNumber = Clean(dto.SupplierDeliveryNumber),
                    ReceivedByUserId = userId,
                    Notes = Clean(dto.Notes),
                    CreatedDate = now
                };

                var stillBelow = 0;
                foreach (var line in received)
                {
                    var orderLine = order.PurchaseOrderItems.First(l => l.InventoryItemId == line.InventoryItemId);
                    var unitPrice = line.UnitPrice ?? orderLine.UnitPrice;

                    orderLine.ReceivedQuantity += line.Quantity;

                    receipt.GoodsReceiptItems.Add(new GoodsReceiptItem
                    {
                        PurchaseOrderItemId = orderLine.Id,
                        InventoryItemId = line.InventoryItemId,
                        Quantity = line.Quantity,
                        UnitPrice = unitPrice,
                        BatchNumber = Clean(line.BatchNumber),
                        ExpiryDate = line.ExpiryDate
                    });

                    var balance = await GetOrCreateStockBalanceAsync(order.HealthEntityId, line.InventoryItemId);
                    balance.Quantity += line.Quantity;
                    balance.LastUpdated = now;
                    if (balance.Id > 0)
                        _stockBalanceRepository.Update(balance);

                    await _stockMovementRepository.AddAsync(new StockMovement
                    {
                        HealthEntityId = order.HealthEntityId,
                        InventoryItemId = line.InventoryItemId,
                        MovementType = (int)StockMovementType.In,
                        Quantity = line.Quantity,
                        ReferenceType = "GoodsReceipt",
                        ReferenceId = order.Id,
                        GoodsReceipt = receipt,
                        MovementDate = receiptDate,
                        CreatedByUserId = userId
                    });

                    // Keep the catalog cost current with the latest purchase
                    if (orderLine.InventoryItem != null)
                    {
                        orderLine.InventoryItem.PurchasePrice = unitPrice;
                        _inventoryItemRepository.Update(orderLine.InventoryItem);
                        if (IsBelow(balance.Quantity, orderLine.InventoryItem.MinimumThreshold))
                            stillBelow++;
                    }
                }

                var fullyReceived = order.PurchaseOrderItems.All(l => l.ReceivedQuantity >= l.Quantity);
                order.Status = fullyReceived ? (int)PurchaseOrderStatus.Received : (int)PurchaseOrderStatus.PartiallyReceived;
                _purchaseOrderRepository.Update(order);

                await _goodsReceiptRepository.AddAsync(receipt);

                var invoice = new SupplierInvoice
                {
                    SupplierId = order.SupplierId,
                    PurchaseOrderId = order.Id,
                    GoodsReceipt = receipt,
                    TotalAmount = receipt.GoodsReceiptItems.Sum(l => l.Quantity * l.UnitPrice),
                    InvoiceDate = receiptDate,
                    Status = (int)SupplierInvoiceStatus.Unpaid,
                    CreatedDate = now
                };
                await _supplierInvoiceRepository.AddAsync(invoice);

                _unitOfWork.Commit();

                response.Data = new ReceivePurchaseOrderResultDto
                {
                    PurchaseOrderId = order.Id,
                    GoodsReceiptId = receipt.Id,
                    ReceiptNumber = ReceiptNumber(receipt.ReceiptDate, receipt.Id),
                    IsFullyReceived = fullyReceived,
                    InvoiceId = invoice.Id,
                    InvoiceNumber = InvoiceNumber(invoice.InvoiceDate, invoice.Id),
                    InvoiceTotal = invoice.TotalAmount,
                    ItemsStillBelowThreshold = stillBelow
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<ReceivePurchaseOrderResultDto>(ex);
            }
            return response;
        }

        public async Task<IResponse<List<GoodsReceiptDto>>> GetGoodsReceiptsAsync(GetGoodsReceiptsRequestDto request, int userId, string lang)
        {
            var response = new Response<List<GoodsReceiptDto>>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<List<GoodsReceiptDto>>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinics = await GetOwnedClinicsAsync(doctorId.Value, lang);
                var clinicIds = clinics.Select(c => c.Id).ToList();
                if (request.HealthEntityId != null)
                {
                    if (!clinicIds.Contains(request.HealthEntityId.Value))
                        return Forbidden<List<GoodsReceiptDto>>(lang);
                    clinicIds = new List<int> { request.HealthEntityId.Value };
                }

                var query = _goodsReceiptRepository.Where(r => clinicIds.Contains(r.HealthEntityId));
                if (request.PurchaseOrderId != null)
                    query = query.Where(r => r.PurchaseOrderId == request.PurchaseOrderId);
                if (request.SupplierId != null)
                    query = query.Where(r => r.PurchaseOrder.SupplierId == request.SupplierId);

                var rows = await query
                    .OrderByDescending(r => r.ReceiptDate).ThenByDescending(r => r.Id)
                    .Select(r => new
                    {
                        r.Id,
                        r.ReceiptDate,
                        r.PurchaseOrderId,
                        OrderDate = r.PurchaseOrder.OrderDate,
                        r.HealthEntityId,
                        r.PurchaseOrder.SupplierId,
                        SupplierName = r.PurchaseOrder.Supplier.Name,
                        r.SupplierDeliveryNumber,
                        ReceivedByName = r.ReceivedByUser.Name,
                        r.Notes,
                        Lines = r.GoodsReceiptItems.Select(l => new
                        {
                            l.InventoryItemId,
                            l.InventoryItem.Name,
                            l.InventoryItem.NameAr,
                            l.InventoryItem.Sku,
                            l.InventoryItem.Unit,
                            l.InventoryItem.UnitAr,
                            l.Quantity,
                            l.UnitPrice,
                            l.BatchNumber,
                            l.ExpiryDate
                        }).ToList()
                    })
                    .ToListAsync();

                var receiptIds = rows.Select(r => r.Id).ToList();
                var invoices = await _supplierInvoiceRepository
                    .Where(i => i.GoodsReceiptId != null && receiptIds.Contains(i.GoodsReceiptId.Value))
                    .Select(i => new { i.Id, i.InvoiceDate, GoodsReceiptId = i.GoodsReceiptId.Value })
                    .ToListAsync();

                response.Data = rows.Select(r =>
                {
                    var invoice = invoices.FirstOrDefault(i => i.GoodsReceiptId == r.Id);
                    var lines = r.Lines.Select(l =>
                    {
                        var unit = Localize(lang, l.Unit, l.UnitAr);
                        return new GoodsReceiptLineDto
                        {
                            InventoryItemId = l.InventoryItemId,
                            Name = Localize(lang, l.Name, l.NameAr),
                            Sku = l.Sku,
                            Unit = unit,
                            Quantity = l.Quantity,
                            QuantityText = QuantityText(l.Quantity, unit),
                            UnitPrice = l.UnitPrice,
                            LineTotal = l.Quantity * l.UnitPrice,
                            BatchNumber = l.BatchNumber,
                            ExpiryDate = l.ExpiryDate
                        };
                    }).ToList();

                    return new GoodsReceiptDto
                    {
                        Id = r.Id,
                        ReceiptNumber = ReceiptNumber(r.ReceiptDate, r.Id),
                        ReceiptDate = r.ReceiptDate,
                        PurchaseOrderId = r.PurchaseOrderId,
                        OrderNumber = OrderNumber(r.OrderDate, r.PurchaseOrderId),
                        HealthEntityId = r.HealthEntityId,
                        ClinicName = clinics.FirstOrDefault(c => c.Id == r.HealthEntityId)?.Name,
                        SupplierId = r.SupplierId,
                        SupplierName = r.SupplierName,
                        SupplierDeliveryNumber = r.SupplierDeliveryNumber,
                        ReceivedByName = r.ReceivedByName,
                        InvoiceId = invoice?.Id,
                        InvoiceNumber = invoice == null ? null : InvoiceNumber(invoice.InvoiceDate, invoice.Id),
                        TotalAmount = lines.Sum(l => l.LineTotal),
                        Notes = r.Notes,
                        Items = lines
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<GoodsReceiptDto>>(ex);
            }
            return response;
        }

        // ── Item ledger (كارت الصنف) ─────────────────────────────────
        public async Task<IResponse<ItemMovementsDto>> GetItemMovementsAsync(GetItemMovementsRequestDto request, int userId, string lang)
        {
            var response = new Response<ItemMovementsDto>();
            try
            {
                if (!await _accessService.CanOperateHealthEntityAsync(userId, request.HealthEntityId))
                    return Forbidden<ItemMovementsDto>(lang);

                var from = request.FromDate?.Date;
                var to = request.ToDate?.Date.AddDays(1);

                var query = _stockMovementRepository.Where(m => m.HealthEntityId == request.HealthEntityId);
                if (request.InventoryItemId != null)
                    query = query.Where(m => m.InventoryItemId == request.InventoryItemId);

                var periodQuery = query;
                if (from != null)
                    periodQuery = periodQuery.Where(m => m.MovementDate >= from);
                if (to != null)
                    periodQuery = periodQuery.Where(m => m.MovementDate < to);

                var rows = await periodQuery
                    .OrderBy(m => m.MovementDate).ThenBy(m => m.Id)
                    .Select(m => new
                    {
                        m.Id,
                        m.MovementDate,
                        m.InventoryItemId,
                        m.InventoryItem.Name,
                        m.InventoryItem.NameAr,
                        m.InventoryItem.Sku,
                        m.InventoryItem.Unit,
                        m.InventoryItem.UnitAr,
                        m.MovementType,
                        m.Quantity,
                        m.ReferenceType,
                        m.ReferenceId,
                        m.GoodsReceiptId,
                        ReceiptDate = (DateTime?)m.GoodsReceipt.ReceiptDate,
                        m.PatientName,
                        PatientFullName = m.Patient.FullName,
                        PatientFullNameAr = m.Patient.FullNameAr,
                        m.PrescriptionNumber,
                        m.AdjustmentReason,
                        m.Notes,
                        CreatedByName = m.CreatedByUser.Name
                    })
                    .ToListAsync();

                // Orders received before goods receipts existed reference the purchase order directly
                var orderIds = rows.Where(r => r.ReferenceType == "PurchaseOrder" && r.ReferenceId != null).Select(r => r.ReferenceId.Value).Distinct().ToList();
                var orderDates = await _purchaseOrderRepository
                    .Where(o => orderIds.Contains(o.Id))
                    .Select(o => new { o.Id, o.OrderDate })
                    .ToListAsync();

                decimal? opening = null;
                if (request.InventoryItemId != null)
                {
                    var current = await _stockBalanceRepository
                        .Where(b => b.HealthEntityId == request.HealthEntityId && b.InventoryItemId == request.InventoryItemId)
                        .Select(b => (decimal?)b.Quantity)
                        .FirstOrDefaultAsync() ?? 0;
                    // Opening = current balance minus everything that moved from FromDate on
                    var since = from == null ? query : query.Where(m => m.MovementDate >= from);
                    var movedSince = await since
                        .Select(m => m.MovementType == (int)StockMovementType.Out ? -m.Quantity : m.Quantity)
                        .SumAsync(q => (decimal?)q) ?? 0;
                    opening = current - movedSince;
                }

                var running = opening;
                var items = new List<ItemMovementDto>();
                foreach (var r in rows)
                {
                    var signed = r.MovementType == (int)StockMovementType.Out ? -r.Quantity : r.Quantity;
                    if (running != null)
                        running += signed;

                    string reference;
                    if (r.GoodsReceiptId != null)
                        reference = ReceiptNumber(r.ReceiptDate ?? r.MovementDate, r.GoodsReceiptId.Value);
                    else if (r.ReferenceType == "PurchaseOrder" && r.ReferenceId != null)
                    {
                        var order = orderDates.FirstOrDefault(o => o.Id == r.ReferenceId);
                        reference = order == null ? null : OrderNumber(order.OrderDate, order.Id);
                    }
                    else if (r.MovementType == (int)StockMovementType.Adjustment && r.AdjustmentReason != null)
                        reference = InventoryLookupNames.AdjustmentReason(r.AdjustmentReason.Value, lang);
                    else
                        reference = r.PrescriptionNumber;

                    if (request.MovementTypeId != null && r.MovementType != request.MovementTypeId)
                        continue;

                    items.Add(new ItemMovementDto
                    {
                        Id = r.Id,
                        MovementDate = r.MovementDate,
                        InventoryItemId = r.InventoryItemId,
                        ItemName = Localize(lang, r.Name, r.NameAr),
                        Sku = r.Sku,
                        Unit = Localize(lang, r.Unit, r.UnitAr),
                        MovementTypeId = r.MovementType,
                        MovementTypeName = InventoryLookupNames.MovementType(r.MovementType, r.ReferenceType, lang),
                        QuantityIn = signed > 0 ? signed : 0,
                        QuantityOut = signed < 0 ? -signed : 0,
                        BalanceAfter = running,
                        ReferenceNumber = reference,
                        PatientName = Localize(lang, r.PatientFullName, r.PatientFullNameAr) ?? r.PatientName,
                        Notes = r.Notes,
                        CreatedByName = r.CreatedByName
                    });
                }

                string itemName = null, sku = null, itemUnit = null;
                if (request.InventoryItemId != null)
                {
                    var item = await _inventoryItemRepository
                        .Where(i => i.Id == request.InventoryItemId)
                        .Select(i => new { i.Name, i.NameAr, i.Sku, i.Unit, i.UnitAr })
                        .FirstOrDefaultAsync();
                    if (item == null)
                        return Error<ItemMovementsDto>(404, Localize(lang, "Item not found.", "الصنف غير موجود."));
                    itemName = Localize(lang, item.Name, item.NameAr);
                    sku = item.Sku;
                    itemUnit = Localize(lang, item.Unit, item.UnitAr);
                }

                response.Data = new ItemMovementsDto
                {
                    HealthEntityId = request.HealthEntityId,
                    ClinicName = await GetClinicNameAsync(request.HealthEntityId, lang),
                    InventoryItemId = request.InventoryItemId,
                    ItemName = itemName,
                    Sku = sku,
                    Unit = itemUnit,
                    OpeningBalance = opening,
                    TotalIn = items.Sum(i => i.QuantityIn),
                    TotalOut = items.Sum(i => i.QuantityOut),
                    ClosingBalance = running,
                    Items = items.OrderByDescending(i => i.MovementDate).ThenByDescending(i => i.Id).ToList()
                };
            }
            catch (Exception ex)
            {
                return ServerError<ItemMovementsDto>(ex);
            }
            return response;
        }

        // ── Supplier statement (كشف حساب المورد) ─────────────────────
        public async Task<IResponse<SupplierStatementDto>> GetSupplierStatementAsync(GetSupplierStatementRequestDto request, int userId, string lang)
        {
            var response = new Response<SupplierStatementDto>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return Error<SupplierStatementDto>(404, ErrorMessage.CreateDoctorProfileFirst);

                var supplier = await _supplierRepository
                    .Where(s => s.Id == request.SupplierId && s.DoctorId == doctorId)
                    .Select(s => new { s.Id, s.Name, s.Phone, s.TaxRegistrationNumber })
                    .FirstOrDefaultAsync();
                if (supplier == null)
                    return Error<SupplierStatementDto>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                var clinics = await GetOwnedClinicsAsync(doctorId.Value, lang);
                var clinicIds = clinics.Select(c => c.Id).ToList();
                if (request.HealthEntityId != null)
                {
                    if (!clinicIds.Contains(request.HealthEntityId.Value))
                        return Forbidden<SupplierStatementDto>(lang);
                    clinicIds = new List<int> { request.HealthEntityId.Value };
                }

                var invoices = await _supplierInvoiceRepository
                    .Where(i => i.SupplierId == request.SupplierId && i.PurchaseOrderId != null && clinicIds.Contains(i.PurchaseOrder.HealthEntityId))
                    .Select(i => new
                    {
                        i.Id,
                        i.InvoiceDate,
                        i.TotalAmount,
                        i.PurchaseOrderId,
                        OrderDate = i.PurchaseOrder.OrderDate,
                        i.PurchaseOrder.HealthEntityId,
                        i.GoodsReceiptId,
                        ReceiptDate = (DateTime?)i.GoodsReceipt.ReceiptDate,
                        DeliveryNumber = i.GoodsReceipt.SupplierDeliveryNumber,
                        ReceiptLines = i.GoodsReceipt.GoodsReceiptItems.Select(l => new
                        {
                            l.InventoryItemId, l.InventoryItem.Name, l.InventoryItem.NameAr, l.InventoryItem.Sku,
                            l.InventoryItem.Unit, l.InventoryItem.UnitAr, l.Quantity, l.UnitPrice
                        }).ToList(),
                        // Invoices from before goods receipts: the whole order was received at once
                        OrderLines = i.PurchaseOrder.PurchaseOrderItems.Select(l => new
                        {
                            l.InventoryItemId, l.InventoryItem.Name, l.InventoryItem.NameAr, l.InventoryItem.Sku,
                            l.InventoryItem.Unit, l.InventoryItem.UnitAr, l.Quantity, l.UnitPrice
                        }).ToList(),
                        Payments = i.SupplierPayments.Select(p => new { p.Id, p.Amount, p.PaymentDate, p.PaymentMethod, p.ReferenceNumber, p.Notes }).ToList()
                    })
                    .ToListAsync();

                var lines = new List<SupplierStatementLineDto>();
                foreach (var i in invoices)
                {
                    var clinicName = clinics.FirstOrDefault(c => c.Id == i.HealthEntityId)?.Name;
                    var invoiceNumber = InvoiceNumber(i.InvoiceDate, i.Id);
                    var orderNumber = OrderNumber(i.OrderDate, i.PurchaseOrderId.Value);
                    var source = i.GoodsReceiptId != null ? i.ReceiptLines : i.OrderLines;
                    var goods = source.Select(l =>
                    {
                        var unit = Localize(lang, l.Unit, l.UnitAr);
                        return new GoodsReceiptLineDto
                        {
                            InventoryItemId = l.InventoryItemId,
                            Name = Localize(lang, l.Name, l.NameAr),
                            Sku = l.Sku,
                            Unit = unit,
                            Quantity = l.Quantity,
                            QuantityText = QuantityText(l.Quantity, unit),
                            UnitPrice = l.UnitPrice,
                            LineTotal = l.Quantity * l.UnitPrice
                        };
                    }).ToList();

                    lines.Add(new SupplierStatementLineDto
                    {
                        Date = i.ReceiptDate ?? i.InvoiceDate,
                        EntryTypeId = 1,
                        EntryTypeName = Localize(lang, "Goods received", "استلام بضاعة"),
                        DocumentNumber = i.GoodsReceiptId == null ? null : ReceiptNumber(i.ReceiptDate ?? i.InvoiceDate, i.GoodsReceiptId.Value),
                        InvoiceNumber = invoiceNumber,
                        OrderNumber = orderNumber,
                        ClinicName = clinicName,
                        Description = string.Join(lang == "ar" ? "، " : ", ", goods.Select(g => $"{g.Name} × {g.QuantityText}")),
                        Goods = goods,
                        ReferenceNumber = i.DeliveryNumber,
                        Debit = i.TotalAmount
                    });

                    lines.AddRange(i.Payments.Select(p => new SupplierStatementLineDto
                    {
                        Date = p.PaymentDate,
                        EntryTypeId = 2,
                        EntryTypeName = Localize(lang, "Payment", "سداد"),
                        DocumentNumber = VoucherNumber(p.PaymentDate, p.Id),
                        InvoiceNumber = invoiceNumber,
                        OrderNumber = orderNumber,
                        ClinicName = clinicName,
                        Description = p.Notes,
                        PaymentMethodName = InventoryLookupNames.PaymentMethod(p.PaymentMethod, lang),
                        ReferenceNumber = p.ReferenceNumber,
                        Credit = p.Amount
                    }));
                }

                var from = request.FromDate?.Date;
                var to = request.ToDate?.Date.AddDays(1);
                var ordered = lines.OrderBy(l => l.Date).ThenBy(l => l.EntryTypeId).ToList();
                var opening = ordered.Where(l => from != null && l.Date < from).Sum(l => l.Debit - l.Credit);
                var period = ordered.Where(l => (from == null || l.Date >= from) && (to == null || l.Date < to)).ToList();

                var balance = opening;
                foreach (var line in period)
                {
                    balance += line.Debit - line.Credit;
                    line.Balance = balance;
                }

                response.Data = new SupplierStatementDto
                {
                    SupplierId = supplier.Id,
                    SupplierName = supplier.Name,
                    SupplierPhone = supplier.Phone,
                    TaxRegistrationNumber = supplier.TaxRegistrationNumber,
                    HealthEntityId = request.HealthEntityId,
                    ClinicName = request.HealthEntityId == null ? null : clinics.FirstOrDefault(c => c.Id == request.HealthEntityId)?.Name,
                    FromDate = request.FromDate,
                    ToDate = request.ToDate,
                    OpeningBalance = opening,
                    TotalDebit = period.Sum(l => l.Debit),
                    TotalCredit = period.Sum(l => l.Credit),
                    ClosingBalance = balance,
                    Lines = period
                };
            }
            catch (Exception ex)
            {
                return ServerError<SupplierStatementDto>(ex);
            }
            return response;
        }

        // ── Reorder suggestions (حد الشراء) ──────────────────────────
        /// <summary>Items at or below their reorder level at the clinic, with the quantity to request.</summary>
        public async Task<IResponse<List<ReorderSuggestionDto>>> GetReorderSuggestionsAsync(int healthEntityId, int userId, string lang)
        {
            var response = new Response<List<ReorderSuggestionDto>>();
            try
            {
                if (!await _accessService.CanOperateHealthEntityAsync(userId, healthEntityId))
                    return Forbidden<List<ReorderSuggestionDto>>(lang);

                var stock = (await LoadClinicStockAsync(healthEntityId, lang)).Where(s => s.Dto.NeedsReorder).ToList();
                var itemIds = stock.Select(s => s.Item.Id).ToList();

                var onOrder = await _purchaseOrderRepository
                    .Where(o => o.HealthEntityId == healthEntityId
                        && (o.Status == (int)PurchaseOrderStatus.Pending || o.Status == (int)PurchaseOrderStatus.PartiallyReceived))
                    .SelectMany(o => o.PurchaseOrderItems)
                    .Where(l => itemIds.Contains(l.InventoryItemId))
                    .GroupBy(l => l.InventoryItemId)
                    .Select(g => new { InventoryItemId = g.Key, Quantity = g.Sum(l => l.Quantity - l.ReceivedQuantity) })
                    .ToListAsync();

                response.Data = stock.Select(s =>
                {
                    var target = s.Item.ReorderLevel ?? s.Item.MinimumThreshold ?? 0;
                    var suggested = s.Item.ReorderQuantity ?? Math.Max(target * 2 - s.Dto.Quantity, 1);
                    return new ReorderSuggestionDto
                    {
                        InventoryItemId = s.Item.Id,
                        Name = s.Dto.Name,
                        Sku = s.Item.Sku,
                        Unit = s.Dto.Unit,
                        CurrentQuantity = s.Dto.Quantity,
                        MinimumThreshold = s.Item.MinimumThreshold,
                        ReorderLevel = s.Item.ReorderLevel,
                        IsCritical = s.Dto.IsBelowThreshold,
                        SuggestedQuantity = suggested,
                        OnOrderQuantity = onOrder.FirstOrDefault(o => o.InventoryItemId == s.Item.Id)?.Quantity ?? 0,
                        LastPurchasePrice = s.Item.PurchasePrice
                    };
                })
                .OrderByDescending(s => s.IsCritical).ThenBy(s => s.Name)
                .ToList();
            }
            catch (Exception ex)
            {
                return ServerError<List<ReorderSuggestionDto>>(ex);
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> CancelPurchaseOrderAsync(PurchaseOrderActionDto dto, int userId, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var order = await _purchaseOrderRepository.Where(o => o.Id == dto.PurchaseOrderId).FirstOrDefaultAsync();
                if (order == null)
                    return Error<OperationStatues>(404, Localize(lang, "Purchase order not found.", "أمر الشراء غير موجود."));

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, order.HealthEntityId))
                    return Forbidden<OperationStatues>(lang);

                if (order.Status != (int)PurchaseOrderStatus.Pending)
                    return Error<OperationStatues>(400, order.Status != (int)PurchaseOrderStatus.Cancelled
                        ? Localize(lang, "A received purchase order cannot be cancelled.", "لا يمكن إلغاء أمر شراء تم استلامه.")
                        : Localize(lang, "This purchase order is already cancelled.", "أمر الشراء ملغي بالفعل."));

                order.Status = (int)PurchaseOrderStatus.Cancelled;
                _purchaseOrderRepository.Update(order);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
            return response;
        }
    }
}
