using Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Inventory;
using SalamTech.DTO.Procurement;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    /// <summary>
    /// ERP purchasing cycle (دورة المشتريات): a clinic raises a purchase request, the owner approves it (request confirmation),
    /// the approved request is sent to suppliers as an RFQ, their quotations are recorded and compared, and accepting
    /// one issues the purchase order. Receiving the order is handled by goods receipts in <see cref="InventoryBLL"/>.
    /// </summary>
    public class ProcurementBLL : IProcurementBLL
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<PurchaseRequest> _purchaseRequestRepository;
        private readonly IRepository<SupplierQuotation> _quotationRepository;
        private readonly IRepository<SupplierQuotationItem> _quotationItemRepository;
        private readonly IRepository<PurchaseOrder> _purchaseOrderRepository;
        private readonly IRepository<InventoryItem> _inventoryItemRepository;
        private readonly IRepository<StockBalance> _stockBalanceRepository;
        private readonly IRepository<Supplier> _supplierRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IHealthEntityAccessService _accessService;
        private readonly ILogger<ProcurementBLL> _logger;

        public ProcurementBLL(IUnitOfWork unitOfWork,
            IRepository<PurchaseRequest> purchaseRequestRepository,
            IRepository<SupplierQuotation> quotationRepository,
            IRepository<SupplierQuotationItem> quotationItemRepository,
            IRepository<PurchaseOrder> purchaseOrderRepository,
            IRepository<InventoryItem> inventoryItemRepository,
            IRepository<StockBalance> stockBalanceRepository,
            IRepository<Supplier> supplierRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<Employee> employeeRepository,
            IHealthEntityAccessService accessService,
            ILogger<ProcurementBLL> logger)
        {
            _unitOfWork = unitOfWork;
            _purchaseRequestRepository = purchaseRequestRepository;
            _quotationRepository = quotationRepository;
            _quotationItemRepository = quotationItemRepository;
            _purchaseOrderRepository = purchaseOrderRepository;
            _inventoryItemRepository = inventoryItemRepository;
            _stockBalanceRepository = stockBalanceRepository;
            _supplierRepository = supplierRepository;
            _doctorRepository = doctorRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _employeeRepository = employeeRepository;
            _accessService = accessService;
            _logger = logger;
        }

        // ── Helpers ──────────────────────────────────────────────────
        private static string Localize(string lang, string en, string ar)
        {
            if (lang == "ar")
                return string.IsNullOrWhiteSpace(ar) ? en : ar;
            return string.IsNullOrWhiteSpace(en) ? ar : en;
        }

        private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string QuantityText(decimal quantity, string unit) =>
            $"{quantity.ToString("0.##", CultureInfo.InvariantCulture)} {unit}".Trim();

        private static string RequestNumber(DateTime date, int id) => $"PR-{date:yyyy}-{id:D4}";
        private static string RfqNumber(DateTime date, int id) => $"RFQ-{date:yyyy}-{id:D4}";
        private static string QuotationNumber(DateTime date, int id) => $"QT-{date:yyyy}-{id:D4}";
        private static string OrderNumber(DateTime date, int id) => $"PO-{date:yyyy}-{id:D4}";

        private static Response<T> Error<T>(int code, string message) =>
            new Response<T> { Success = false, MessageCode = code, Message = message };

        private static Response<T> Forbidden<T>(string lang) =>
            Error<T>(403, Localize(lang, "Unauthorized: you don't have access to this clinic.", "غير مصرح: ليس لديك صلاحية على هذه العيادة."));

        private Response<T> ServerError<T>(Exception ex)
        {
            _logger.LogError(ex, "ERP procurement request failed");
            return Error<T>(500, ErrorMessage.InternalServerError);
        }

        private Task<int?> GetDoctorIdAsync(int userId) =>
            _doctorRepository.Where(d => d.UserId == userId).Select(d => (int?)d.Id).FirstOrDefaultAsync();

        /// <summary>Doctors who own the clinic — their catalog and suppliers are the clinic's.</summary>
        private IQueryable<int> OwnerDoctorIds(int healthEntityId) =>
            _healthEntityDoctorRepository
                .Where(h => h.HealthEntityId == healthEntityId
                    && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                .Select(h => h.DoctorId);

        /// <summary>Clinics the user can see requests of: the doctor's own clinics, or the clinics they work at.</summary>
        private async Task<List<int>> GetAccessibleClinicIdsAsync(int userId)
        {
            var doctorId = await GetDoctorIdAsync(userId);
            var owned = doctorId == null
                ? new List<int>()
                : await _healthEntityDoctorRepository
                    .Where(h => h.DoctorId == doctorId && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                    .Select(h => h.HealthEntityId)
                    .Distinct()
                    .ToListAsync();

            var employed = await _employeeRepository
                .Where(e => e.UserId == userId && e.IsActive)
                .Select(e => e.HealthEntityId)
                .Distinct()
                .ToListAsync();

            return owned.Union(employed).ToList();
        }

        // ── Purchase requests ────────────────────────────────────────
        public async Task<IResponse<List<PurchaseRequestDto>>> GetPurchaseRequestsAsync(GetPurchaseRequestsRequestDto request, int userId, string lang)
        {
            try
            {
                var clinicIds = await GetAccessibleClinicIdsAsync(userId);
                if (request.HealthEntityId != null)
                {
                    if (!clinicIds.Contains(request.HealthEntityId.Value))
                        return Forbidden<List<PurchaseRequestDto>>(lang);
                    clinicIds = new List<int> { request.HealthEntityId.Value };
                }

                var query = _purchaseRequestRepository.Where(r => clinicIds.Contains(r.HealthEntityId));
                if (request.StatusId != null)
                    query = query.Where(r => r.Status == request.StatusId);

                var ids = await query.OrderByDescending(r => r.RequestDate).ThenByDescending(r => r.Id).Select(r => r.Id).ToListAsync();
                return new Response<List<PurchaseRequestDto>> { Data = await BuildRequestsAsync(ids, userId, lang) };
            }
            catch (Exception ex)
            {
                return ServerError<List<PurchaseRequestDto>>(ex);
            }
        }

        public async Task<IResponse<PurchaseRequestDto>> GetPurchaseRequestAsync(int purchaseRequestId, int userId, string lang)
        {
            try
            {
                var clinicId = await _purchaseRequestRepository.Where(r => r.Id == purchaseRequestId).Select(r => (int?)r.HealthEntityId).FirstOrDefaultAsync();
                if (clinicId == null)
                    return Error<PurchaseRequestDto>(404, Localize(lang, "Purchase request not found.", "طلب الشراء غير موجود."));
                if (!await _accessService.CanOperateHealthEntityAsync(userId, clinicId.Value))
                    return Forbidden<PurchaseRequestDto>(lang);

                return new Response<PurchaseRequestDto> { Data = (await BuildRequestsAsync(new List<int> { purchaseRequestId }, userId, lang)).First() };
            }
            catch (Exception ex)
            {
                return ServerError<PurchaseRequestDto>(ex);
            }
        }

        private async Task<List<PurchaseRequestDto>> BuildRequestsAsync(List<int> ids, int userId, string lang)
        {
            if (ids.Count == 0)
                return new List<PurchaseRequestDto>();

            var rows = await _purchaseRequestRepository
                .Where(r => ids.Contains(r.Id))
                .Select(r => new
                {
                    r.Id,
                    r.RequestDate,
                    r.RequiredDate,
                    r.QuotationDueDate,
                    r.HealthEntityId,
                    ClinicName = r.HealthEntity.Name,
                    ClinicNameAr = r.HealthEntity.NameAr,
                    ClinicAddress = r.HealthEntity.Address ?? r.HealthEntity.Street,
                    ClinicPhone = r.HealthEntity.HealthEntityPhones.Select(p => p.Phone).FirstOrDefault(),
                    r.Status,
                    RequestedByName = r.RequestedByUser.Name,
                    ReviewedByName = r.ReviewedByUser.Name,
                    r.ReviewedDate,
                    r.ReviewNote,
                    r.Notes,
                    Lines = r.PurchaseRequestItems.Select(l => new
                    {
                        l.InventoryItemId,
                        l.InventoryItem.Name,
                        l.InventoryItem.NameAr,
                        l.InventoryItem.Sku,
                        l.InventoryItem.Unit,
                        l.InventoryItem.UnitAr,
                        l.InventoryItem.PurchasePrice,
                        l.Quantity,
                        l.Notes
                    }).ToList(),
                    Quotations = r.SupplierQuotations.Select(q => new
                    {
                        q.Id,
                        q.SupplierId,
                        SupplierName = q.Supplier.Name,
                        q.QuotationDate,
                        q.ValidUntil,
                        q.SupplierReference,
                        q.DeliveryDays,
                        q.Status,
                        q.Notes,
                        Lines = q.SupplierQuotationItems.Select(l => new
                        {
                            l.InventoryItemId,
                            l.InventoryItem.Name,
                            l.InventoryItem.NameAr,
                            l.InventoryItem.Sku,
                            l.InventoryItem.Unit,
                            l.InventoryItem.UnitAr,
                            l.Quantity,
                            l.UnitPrice
                        }).ToList()
                    }).ToList()
                })
                .ToListAsync();

            var clinicIds = rows.Select(r => r.HealthEntityId).Distinct().ToList();
            var itemIds = rows.SelectMany(r => r.Lines.Select(l => l.InventoryItemId)).Distinct().ToList();
            var balances = await _stockBalanceRepository
                .Where(b => clinicIds.Contains(b.HealthEntityId) && itemIds.Contains(b.InventoryItemId))
                .Select(b => new { b.HealthEntityId, b.InventoryItemId, b.Quantity })
                .ToListAsync();

            var orders = await _purchaseOrderRepository
                .Where(o => o.PurchaseRequestId != null && ids.Contains(o.PurchaseRequestId.Value))
                .Select(o => new { o.Id, o.OrderDate, PurchaseRequestId = o.PurchaseRequestId.Value })
                .ToListAsync();

            var ownerOf = new Dictionary<int, bool>();
            foreach (var clinicId in clinicIds)
                ownerOf[clinicId] = await _accessService.IsOwnerOfHealthEntityAsync(userId, clinicId);

            var today = DateTime.Today;

            return rows
                .OrderBy(r => ids.IndexOf(r.Id))
                .Select(r =>
                {
                    var isOwner = ownerOf[r.HealthEntityId];
                    var order = orders.FirstOrDefault(o => o.PurchaseRequestId == r.Id);
                    var open = r.Status == (int)PurchaseRequestStatus.Approved;

                    var quotations = r.Quotations.Select(q =>
                    {
                        var lines = q.Lines.Select(l =>
                        {
                            var unit = Localize(lang, l.Unit, l.UnitAr);
                            return new PurchaseOrderLineDto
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
                        var expired = q.ValidUntil != null && q.ValidUntil.Value.Date < today;

                        return new SupplierQuotationDto
                        {
                            Id = q.Id,
                            QuotationNumber = QuotationNumber(q.QuotationDate, q.Id),
                            PurchaseRequestId = r.Id,
                            SupplierId = q.SupplierId,
                            SupplierName = q.SupplierName,
                            QuotationDate = q.QuotationDate,
                            ValidUntil = q.ValidUntil,
                            IsExpired = expired,
                            SupplierReference = q.SupplierReference,
                            DeliveryDays = q.DeliveryDays,
                            StatusId = q.Status,
                            StatusName = InventoryLookupNames.QuotationStatus(q.Status, lang),
                            TotalAmount = lines.Sum(l => l.LineTotal),
                            CanAccept = isOwner && open && q.Status == (int)SupplierQuotationStatus.Submitted && !expired,
                            Notes = q.Notes,
                            Items = lines
                        };
                    }).OrderBy(q => q.TotalAmount).ToList();

                    var lowest = quotations.Where(q => q.StatusId != (int)SupplierQuotationStatus.Rejected && q.TotalAmount > 0).OrderBy(q => q.TotalAmount).FirstOrDefault();
                    if (lowest != null)
                        lowest.IsLowest = true;

                    var items = r.Lines.Select(l =>
                    {
                        var unit = Localize(lang, l.Unit, l.UnitAr);
                        return new PurchaseRequestLineDto
                        {
                            InventoryItemId = l.InventoryItemId,
                            Name = Localize(lang, l.Name, l.NameAr),
                            Sku = l.Sku,
                            Unit = unit,
                            Quantity = l.Quantity,
                            QuantityText = QuantityText(l.Quantity, unit),
                            CurrentStock = balances.Where(b => b.HealthEntityId == r.HealthEntityId && b.InventoryItemId == l.InventoryItemId).Sum(b => b.Quantity),
                            LastPurchasePrice = l.PurchasePrice,
                            Notes = l.Notes
                        };
                    }).ToList();

                    return new PurchaseRequestDto
                    {
                        Id = r.Id,
                        RequestNumber = RequestNumber(r.RequestDate, r.Id),
                        RfqNumber = RfqNumber(r.RequestDate, r.Id),
                        RequestDate = r.RequestDate,
                        RequiredDate = r.RequiredDate,
                        QuotationDueDate = r.QuotationDueDate,
                        HealthEntityId = r.HealthEntityId,
                        ClinicName = Localize(lang, r.ClinicName, r.ClinicNameAr),
                        ClinicAddress = r.ClinicAddress,
                        ClinicPhone = r.ClinicPhone,
                        StatusId = r.Status,
                        StatusName = InventoryLookupNames.PurchaseRequestStatus(r.Status, lang),
                        RequestedByName = r.RequestedByName,
                        ReviewedByName = r.ReviewedByName,
                        ReviewedDate = r.ReviewedDate,
                        ReviewNote = r.ReviewNote,
                        Notes = r.Notes,
                        PurchaseOrderId = order?.Id,
                        PurchaseOrderNumber = order == null ? null : OrderNumber(order.OrderDate, order.Id),
                        CanReview = isOwner && r.Status == (int)PurchaseRequestStatus.Pending,
                        CanCancel = r.Status == (int)PurchaseRequestStatus.Pending || (isOwner && open),
                        CanAddQuotation = isOwner && open,
                        EstimatedTotal = items.All(i => i.LastPurchasePrice != null)
                            ? items.Sum(i => i.Quantity * i.LastPurchasePrice.Value)
                            : (decimal?)null,
                        Items = items,
                        Quotations = quotations
                    };
                })
                .ToList();
        }

        public async Task<IResponse<PurchaseRequestDto>> CreatePurchaseRequestAsync(CreatePurchaseRequestDto dto, int userId, string lang)
        {
            try
            {
                if (dto.Items == null || dto.Items.Count == 0)
                    return Error<PurchaseRequestDto>(400, Localize(lang, "Add at least one item to the request.", "أضف صنفاً واحداً على الأقل لطلب الشراء."));
                if (dto.Items.GroupBy(i => i.InventoryItemId).Any(g => g.Count() > 1))
                    return Error<PurchaseRequestDto>(400, Localize(lang, "Each item can appear only once in the request.", "لا يمكن تكرار نفس الصنف في طلب الشراء."));
                if (dto.Items.Any(i => i.Quantity <= 0))
                    return Error<PurchaseRequestDto>(400, Localize(lang, "Quantities must be greater than zero.", "الكميات يجب أن تكون أكبر من صفر."));
                if (dto.RequiredDate != null && dto.RequiredDate.Value.Date < DateTime.Today)
                    return Error<PurchaseRequestDto>(400, Localize(lang, "The required date cannot be in the past.", "تاريخ الاحتياج لا يمكن أن يكون في الماضي."));

                // Clinic staff can raise requests; the owner approves them
                if (!await _accessService.CanOperateHealthEntityAsync(userId, dto.HealthEntityId))
                    return Forbidden<PurchaseRequestDto>(lang);

                var ownerDoctorIds = OwnerDoctorIds(dto.HealthEntityId);
                var itemIds = dto.Items.Select(i => i.InventoryItemId).ToList();
                var found = await _inventoryItemRepository
                    .Where(i => itemIds.Contains(i.Id) && i.IsActive && ownerDoctorIds.Contains(i.DoctorId))
                    .CountAsync();
                if (found != itemIds.Count)
                    return Error<PurchaseRequestDto>(404, Localize(lang, "One or more items were not found in the clinic's catalog.", "صنف أو أكثر غير موجود في كتالوج العيادة."));

                var now = DateTime.Now;
                var request = new PurchaseRequest
                {
                    HealthEntityId = dto.HealthEntityId,
                    RequestDate = now,
                    RequiredDate = dto.RequiredDate,
                    Status = (int)PurchaseRequestStatus.Pending,
                    RequestedByUserId = userId,
                    Notes = Clean(dto.Notes),
                    CreatedDate = now
                };
                foreach (var line in dto.Items)
                    request.PurchaseRequestItems.Add(new PurchaseRequestItem
                    {
                        InventoryItemId = line.InventoryItemId,
                        Quantity = line.Quantity,
                        Notes = Clean(line.Notes)
                    });

                await _purchaseRequestRepository.AddAsync(request);
                _unitOfWork.Commit();

                return new Response<PurchaseRequestDto> { Data = (await BuildRequestsAsync(new List<int> { request.Id }, userId, lang)).First() };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<PurchaseRequestDto>(ex);
            }
        }

        /// <summary>اعتماد / رفض طلب الشراء — owner only. Approving opens it for supplier quotations (RFQ).</summary>
        public async Task<IResponse<OperationStatues>> ReviewPurchaseRequestAsync(ReviewPurchaseRequestDto dto, int userId, string lang)
        {
            try
            {
                var request = await _purchaseRequestRepository.Where(r => r.Id == dto.PurchaseRequestId).FirstOrDefaultAsync();
                if (request == null)
                    return Error<OperationStatues>(404, Localize(lang, "Purchase request not found.", "طلب الشراء غير موجود."));
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, request.HealthEntityId))
                    return Forbidden<OperationStatues>(lang);
                if (request.Status != (int)PurchaseRequestStatus.Pending)
                    return Error<OperationStatues>(400, Localize(lang, "Only pending requests can be approved or rejected.", "يمكن اعتماد أو رفض الطلبات المعلقة فقط."));
                if (!dto.Approve && Clean(dto.ReviewNote) == null)
                    return Error<OperationStatues>(400, Localize(lang, "Write the reason for rejecting the request.", "اكتب سبب رفض الطلب."));
                if (dto.QuotationDueDate != null && dto.QuotationDueDate.Value.Date < DateTime.Today)
                    return Error<OperationStatues>(400, Localize(lang, "The quotation deadline cannot be in the past.", "آخر موعد لعروض الأسعار لا يمكن أن يكون في الماضي."));

                request.Status = dto.Approve ? (int)PurchaseRequestStatus.Approved : (int)PurchaseRequestStatus.Rejected;
                request.ReviewedByUserId = userId;
                request.ReviewedDate = DateTime.Now;
                request.ReviewNote = Clean(dto.ReviewNote);
                if (dto.Approve)
                    request.QuotationDueDate = dto.QuotationDueDate;
                _purchaseRequestRepository.Update(request);
                _unitOfWork.Commit();

                return new Response<OperationStatues> { Data = new OperationStatues { Statues = true } };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
        }

        public async Task<IResponse<OperationStatues>> CancelPurchaseRequestAsync(PurchaseRequestActionDto dto, int userId, string lang)
        {
            try
            {
                var request = await _purchaseRequestRepository.Where(r => r.Id == dto.PurchaseRequestId).FirstOrDefaultAsync();
                if (request == null)
                    return Error<OperationStatues>(404, Localize(lang, "Purchase request not found.", "طلب الشراء غير موجود."));

                var isOwner = await _accessService.IsOwnerOfHealthEntityAsync(userId, request.HealthEntityId);
                var isRequester = request.RequestedByUserId == userId && await _accessService.CanOperateHealthEntityAsync(userId, request.HealthEntityId);
                if (!isOwner && !isRequester)
                    return Forbidden<OperationStatues>(lang);

                var cancellable = request.Status == (int)PurchaseRequestStatus.Pending
                    || (isOwner && request.Status == (int)PurchaseRequestStatus.Approved);
                if (!cancellable)
                    return Error<OperationStatues>(400, Localize(lang,
                        "This request can no longer be cancelled.",
                        "لا يمكن إلغاء هذا الطلب في حالته الحالية."));

                request.Status = (int)PurchaseRequestStatus.Cancelled;
                _purchaseRequestRepository.Update(request);
                _unitOfWork.Commit();

                return new Response<OperationStatues> { Data = new OperationStatues { Statues = true } };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
        }

        // ── Supplier quotations ──────────────────────────────────────
        public async Task<IResponse<SupplierQuotationDto>> CreateSupplierQuotationAsync(CreateSupplierQuotationDto dto, int userId, string lang)
        {
            try
            {
                var request = await _purchaseRequestRepository
                    .Where(r => r.Id == dto.PurchaseRequestId)
                    .Include(r => r.PurchaseRequestItems)
                    .FirstOrDefaultAsync();
                if (request == null)
                    return Error<SupplierQuotationDto>(404, Localize(lang, "Purchase request not found.", "طلب الشراء غير موجود."));
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, request.HealthEntityId))
                    return Forbidden<SupplierQuotationDto>(lang);
                if (request.Status != (int)PurchaseRequestStatus.Approved)
                    return Error<SupplierQuotationDto>(400, Localize(lang,
                        "Quotations can be added only to an approved request that has no purchase order yet.",
                        "يمكن إضافة عروض الأسعار لطلب معتمد لم يصدر له أمر شراء بعد."));

                var ownerDoctorIds = OwnerDoctorIds(request.HealthEntityId);
                var supplierOk = await _supplierRepository.Where(s => s.Id == dto.SupplierId && s.IsActive && ownerDoctorIds.Contains(s.DoctorId)).AnyAsync();
                if (!supplierOk)
                    return Error<SupplierQuotationDto>(404, Localize(lang, "Supplier not found.", "المورد غير موجود."));

                if (await _quotationRepository.Where(q => q.PurchaseRequestId == request.Id && q.SupplierId == dto.SupplierId).AnyAsync())
                    return Error<SupplierQuotationDto>(400, Localize(lang,
                        "This supplier already has a quotation on the request. Delete it first to enter a new one.",
                        "يوجد عرض سعر من نفس المورد على هذا الطلب. احذفه أولاً لإدخال عرض جديد."));

                if (dto.Items == null || dto.Items.Count == 0)
                    return Error<SupplierQuotationDto>(400, Localize(lang, "Enter a price for at least one item.", "أدخل سعر صنف واحد على الأقل."));
                if (dto.Items.GroupBy(i => i.InventoryItemId).Any(g => g.Count() > 1))
                    return Error<SupplierQuotationDto>(400, Localize(lang, "Each item can appear only once in the quotation.", "لا يمكن تكرار نفس الصنف في عرض السعر."));
                if (dto.Items.Any(i => i.UnitPrice < 0 || i.Quantity <= 0))
                    return Error<SupplierQuotationDto>(400, Localize(lang, "Prices cannot be negative and quantities must be greater than zero.", "الأسعار لا يمكن أن تكون بالسالب والكميات يجب أن تكون أكبر من صفر."));
                if (dto.Items.Any(i => request.PurchaseRequestItems.All(l => l.InventoryItemId != i.InventoryItemId)))
                    return Error<SupplierQuotationDto>(400, Localize(lang, "An item is not on the purchase request.", "يوجد صنف غير موجود في طلب الشراء."));

                var now = DateTime.Now;
                var quotationDate = dto.QuotationDate ?? now;
                if (dto.ValidUntil != null && dto.ValidUntil.Value.Date < quotationDate.Date)
                    return Error<SupplierQuotationDto>(400, Localize(lang, "The validity date cannot be before the quotation date.", "تاريخ صلاحية العرض لا يمكن أن يكون قبل تاريخ العرض."));

                var quotation = new SupplierQuotation
                {
                    PurchaseRequestId = request.Id,
                    SupplierId = dto.SupplierId,
                    QuotationDate = quotationDate,
                    ValidUntil = dto.ValidUntil,
                    SupplierReference = Clean(dto.SupplierReference),
                    DeliveryDays = dto.DeliveryDays,
                    Status = (int)SupplierQuotationStatus.Submitted,
                    Notes = Clean(dto.Notes),
                    CreatedByUserId = userId,
                    CreatedDate = now
                };
                foreach (var line in dto.Items)
                    quotation.SupplierQuotationItems.Add(new SupplierQuotationItem
                    {
                        InventoryItemId = line.InventoryItemId,
                        Quantity = line.Quantity ?? request.PurchaseRequestItems.First(l => l.InventoryItemId == line.InventoryItemId).Quantity,
                        UnitPrice = line.UnitPrice
                    });

                await _quotationRepository.AddAsync(quotation);
                _unitOfWork.Commit();

                var built = (await BuildRequestsAsync(new List<int> { request.Id }, userId, lang)).First();
                return new Response<SupplierQuotationDto> { Data = built.Quotations.First(q => q.Id == quotation.Id) };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<SupplierQuotationDto>(ex);
            }
        }

        public async Task<IResponse<OperationStatues>> DeleteSupplierQuotationAsync(InventoryIdDto dto, int userId, string lang)
        {
            try
            {
                var quotation = await _quotationRepository
                    .Where(q => q.Id == dto.Id)
                    .Include(q => q.PurchaseRequest)
                    .Include(q => q.SupplierQuotationItems)
                    .FirstOrDefaultAsync();
                if (quotation == null)
                    return Error<OperationStatues>(404, Localize(lang, "Quotation not found.", "عرض السعر غير موجود."));
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, quotation.PurchaseRequest.HealthEntityId))
                    return Forbidden<OperationStatues>(lang);
                if (quotation.Status == (int)SupplierQuotationStatus.Accepted)
                    return Error<OperationStatues>(400, Localize(lang, "An accepted quotation cannot be deleted.", "لا يمكن حذف عرض سعر تم قبوله."));

                foreach (var item in quotation.SupplierQuotationItems.ToList())
                    _quotationItemRepository.Delete(item);
                _quotationRepository.Delete(quotation);
                _unitOfWork.Commit();

                return new Response<OperationStatues> { Data = new OperationStatues { Statues = true } };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<OperationStatues>(ex);
            }
        }

        /// <summary>Confirms the supplier: issues the purchase order at the quoted prices and closes the request.</summary>
        public async Task<IResponse<CreatePurchaseOrderResultDto>> AcceptQuotationAsync(AcceptQuotationDto dto, int userId, string lang)
        {
            try
            {
                var quotation = await _quotationRepository
                    .Where(q => q.Id == dto.SupplierQuotationId)
                    .Include(q => q.SupplierQuotationItems)
                    .Include(q => q.PurchaseRequest).ThenInclude(r => r.SupplierQuotations)
                    .FirstOrDefaultAsync();
                if (quotation == null)
                    return Error<CreatePurchaseOrderResultDto>(404, Localize(lang, "Quotation not found.", "عرض السعر غير موجود."));

                var request = quotation.PurchaseRequest;
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, request.HealthEntityId))
                    return Forbidden<CreatePurchaseOrderResultDto>(lang);
                if (request.Status != (int)PurchaseRequestStatus.Approved || quotation.Status != (int)SupplierQuotationStatus.Submitted)
                    return Error<CreatePurchaseOrderResultDto>(400, Localize(lang,
                        "This quotation can no longer be accepted.",
                        "لا يمكن قبول عرض السعر هذا في حالته الحالية."));
                if (quotation.ValidUntil != null && quotation.ValidUntil.Value.Date < DateTime.Today)
                    return Error<CreatePurchaseOrderResultDto>(400, Localize(lang, "The quotation has expired.", "انتهت صلاحية عرض السعر."));
                if (quotation.SupplierQuotationItems.Count == 0)
                    return Error<CreatePurchaseOrderResultDto>(400, Localize(lang, "The quotation has no items.", "عرض السعر لا يحتوي على أصناف."));

                var now = DateTime.Now;
                var order = new PurchaseOrder
                {
                    SupplierId = quotation.SupplierId,
                    HealthEntityId = request.HealthEntityId,
                    OrderDate = now,
                    Status = (int)PurchaseOrderStatus.Pending,
                    CreatedByUserId = userId,
                    Notes = Clean(dto.Notes) ?? request.Notes,
                    PurchaseRequestId = request.Id,
                    SupplierQuotationId = quotation.Id,
                    CreatedDate = now
                };
                foreach (var line in quotation.SupplierQuotationItems)
                    order.PurchaseOrderItems.Add(new PurchaseOrderItem
                    {
                        InventoryItemId = line.InventoryItemId,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice
                    });

                quotation.Status = (int)SupplierQuotationStatus.Accepted;
                foreach (var other in request.SupplierQuotations.Where(q => q.Id != quotation.Id && q.Status == (int)SupplierQuotationStatus.Submitted))
                    other.Status = (int)SupplierQuotationStatus.Rejected;
                request.Status = (int)PurchaseRequestStatus.Ordered;
                _purchaseRequestRepository.Update(request);

                await _purchaseOrderRepository.AddAsync(order);
                _unitOfWork.Commit();

                return new Response<CreatePurchaseOrderResultDto>
                {
                    Data = new CreatePurchaseOrderResultDto
                    {
                        Id = order.Id,
                        OrderNumber = OrderNumber(order.OrderDate, order.Id),
                        TotalAmount = order.PurchaseOrderItems.Sum(l => l.Quantity * l.UnitPrice)
                    }
                };
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                return ServerError<CreatePurchaseOrderResultDto>(ex);
            }
        }
    }
}
