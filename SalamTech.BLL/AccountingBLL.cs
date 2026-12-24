using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Accounting;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class AccountingBLL : BaseBLL, IAccountingBLL
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IRepository<ExpenseTransaction> _expenseRepository;
        private readonly IRepository<PatientAppointment> _patientAppointmentRepository;
        private readonly IRepository<SupplierInvoice> _supplierInvoiceRepository;
        private readonly IRepository<PayrollSlip> _payrollSlipRepository;
        private readonly IRepository<CashReceipt> _cashReceiptRepository;
        private readonly IHealthEntityAccessService _accessService;

        public AccountingBLL(IUnitOfWork unitOfWork, IMapper mapper,
            IRepository<ExpenseTransaction> expenseRepository,
            IRepository<PatientAppointment> patientAppointmentRepository,
            IRepository<SupplierInvoice> supplierInvoiceRepository,
            IRepository<PayrollSlip> payrollSlipRepository,
            IRepository<CashReceipt> cashReceiptRepository,
            IHealthEntityAccessService accessService) : base(mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _expenseRepository = expenseRepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _supplierInvoiceRepository = supplierInvoiceRepository;
            _payrollSlipRepository = payrollSlipRepository;
            _cashReceiptRepository = cashReceiptRepository;
            _accessService = accessService;
        }

        private static string Localize(string lang, string en, string ar) => lang == "ar" ? ar : en;

        private static string Clean(string value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static Response<T> Error<T>(int code, string message) =>
            new Response<T> { Success = false, MessageCode = code, Message = message };

        private static Response<T> Forbidden<T>(string lang) =>
            Error<T>(403, Localize(lang, "Unauthorized: you don't have access to this clinic.", "غير مصرح: ليس لديك صلاحية على هذه العيادة."));

        private static string CashReceiptNumber(DateTime date, int id) => $"CR-{date:yyyy}-{id:D4}";

        private static int? PaymentMethodId(string stored) =>
            Enum.TryParse(stored, out SupplierPaymentMethod method) ? (int?)method : null;

        public async Task<IResponse<OperationStatues>> CreateExpenseAsync(CreateExpenseDto dto, int userId, string lang = "ar")
        {
            var response = new Response<OperationStatues>();
            try
            {
                if (dto.Amount <= 0)
                    return Error<OperationStatues>(400, Localize(lang, "Amount must be greater than zero.", "المبلغ يجب أن يكون أكبر من صفر."));
                if (dto.PaymentMethodId != null && !InventoryLookupNames.IsDefined<SupplierPaymentMethod>(dto.PaymentMethodId.Value))
                    return Error<OperationStatues>(400, Localize(lang, "Invalid payment method.", "طريقة الدفع غير صحيحة."));

                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                {
                    response.Success = false;
                    response.MessageCode = 403;
                    response.Message = "Unauthorized: you don't have access to this clinic.";
                    return response;
                }

                var expense = new ExpenseTransaction
                {
                    HealthEntityId = dto.HealthEntityId,
                    Category = dto.Category,
                    Amount = dto.Amount,
                    ExpenseDate = dto.ExpenseDate ?? DateTime.Now,
                    Description = dto.Description,
                    ReceiptNumber = Clean(dto.ReceiptNumber),
                    PaymentMethod = dto.PaymentMethodId == null ? null : ((SupplierPaymentMethod)dto.PaymentMethodId.Value).ToString(),
                    CreatedByUserId = userId > 0 ? userId : (int?)null,
                    CreatedDate = DateTime.Now
                };

                await _expenseRepository.AddAsync(expense);
                _unitOfWork.Commit();

                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetExpenseDto>>> GetExpensesAsync(int healthEntityId, string lang = "ar")
        {
            var response = new Response<List<GetExpenseDto>>();
            try
            {
                var expenses = await _expenseRepository
                    .Where(e => e.HealthEntityId == healthEntityId)
                    .OrderByDescending(e => e.ExpenseDate)
                    .ToListAsync();

                response.Data = expenses.Select(e => new GetExpenseDto
                {
                    Id = e.Id,
                    HealthEntityId = e.HealthEntityId,
                    Category = e.Category,
                    Amount = e.Amount,
                    ExpenseDate = e.ExpenseDate,
                    Description = e.Description,
                    ReceiptNumber = e.ReceiptNumber,
                    PaymentMethodId = PaymentMethodId(e.PaymentMethod),
                    PaymentMethodName = e.PaymentMethod == null ? null : InventoryLookupNames.PaymentMethod(e.PaymentMethod, lang)
                }).ToList();
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetFinancialSummaryDto>> GetFinancialSummaryAsync(GetFinancialSummaryRequestDto request)
        {
            var response = new Response<GetFinancialSummaryDto>();
            try
            {
                var summaries = await CalculateFinancialSummariesAsync(new List<int> { request.HealthEntityId }, request.Month, request.Year);
                response.Data = summaries.First();
            }
            catch (Exception)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        /// <summary>Monthly revenue / expenses / net profit, one row per HealthEntity (all filtering done in SQL).</summary>
        public async Task<List<GetFinancialSummaryDto>> CalculateFinancialSummariesAsync(IList<int> healthEntityIds, int month, int year)
        {
            var ids = healthEntityIds.Distinct().ToList();
            var from = new DateTime(year, month, 1);
            var to = from.AddMonths(1);

            // Revenue — fees of appointments booked at this HealthEntity's doctors
            var revenue = await _patientAppointmentRepository
                .Where(a => !a.IsCancel && a.AppointmentDate >= from && a.AppointmentDate < to && a.DoctorWorkingDayTime != null)
                .Select(a => new { HealthEntityId = (int?)a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId, a.Fees })
                .Where(x => x.HealthEntityId != null && ids.Contains(x.HealthEntityId.Value))
                .GroupBy(x => x.HealthEntityId)
                .Select(g => new { HealthEntityId = g.Key, Total = g.Sum(x => x.Fees) })
                .ToListAsync();

            // Supplier expenses — invoices for purchase orders placed for this HealthEntity
            var supplier = await _supplierInvoiceRepository
                .Where(i => i.InvoiceDate >= from && i.InvoiceDate < to && i.PurchaseOrderId != null)
                .Select(i => new { i.PurchaseOrder.HealthEntityId, i.TotalAmount })
                .Where(x => ids.Contains(x.HealthEntityId))
                .GroupBy(x => x.HealthEntityId)
                .Select(g => new { HealthEntityId = g.Key, Total = g.Sum(x => x.TotalAmount) })
                .ToListAsync();

            // Payroll expenses — net salaries plus both social insurance shares (the clinic pays them to the authority)
            var payroll = await _payrollSlipRepository
                .Where(p => p.Month == month && p.Year == year)
                .Select(p => new { p.Employee.HealthEntityId, Cost = p.NetSalary + p.InsuranceEmployeeShare + p.InsuranceEmployerShare })
                .Where(x => ids.Contains(x.HealthEntityId))
                .GroupBy(x => x.HealthEntityId)
                .Select(g => new { HealthEntityId = g.Key, Total = g.Sum(x => x.Cost) })
                .ToListAsync();

            // Other revenue — cash receipts (أذون استلام النقدية)
            var cash = await _cashReceiptRepository
                .Where(c => ids.Contains(c.HealthEntityId) && c.ReceiptDate >= from && c.ReceiptDate < to)
                .GroupBy(c => c.HealthEntityId)
                .Select(g => new { HealthEntityId = g.Key, Total = g.Sum(c => c.Amount) })
                .ToListAsync();

            // Other operating expenses
            var other = await _expenseRepository
                .Where(e => ids.Contains(e.HealthEntityId) && e.ExpenseDate >= from && e.ExpenseDate < to)
                .GroupBy(e => e.HealthEntityId)
                .Select(g => new { HealthEntityId = g.Key, Total = g.Sum(e => e.Amount) })
                .ToListAsync();

            return ids.Select(id =>
            {
                var appointmentRevenue = revenue.Where(r => r.HealthEntityId == id).Sum(r => r.Total);
                var otherRevenue = cash.Where(r => r.HealthEntityId == id).Sum(r => r.Total);
                var totalRevenue = appointmentRevenue + otherRevenue;
                var supplierExpenses = supplier.Where(r => r.HealthEntityId == id).Sum(r => r.Total);
                var payrollExpenses = payroll.Where(r => r.HealthEntityId == id).Sum(r => r.Total);
                var otherExpenses = other.Where(r => r.HealthEntityId == id).Sum(r => r.Total);
                var totalExpenses = supplierExpenses + payrollExpenses + otherExpenses;

                return new GetFinancialSummaryDto
                {
                    HealthEntityId = id,
                    Month = month,
                    Year = year,
                    AppointmentRevenue = appointmentRevenue,
                    OtherRevenue = otherRevenue,
                    TotalRevenue = totalRevenue,
                    SupplierExpenses = supplierExpenses,
                    PayrollExpenses = payrollExpenses,
                    OtherExpenses = otherExpenses,
                    TotalExpenses = totalExpenses,
                    NetProfit = totalRevenue - totalExpenses
                };
            }).ToList();
        }

        // ── Cash receipts (إذن استلام نقدية) ──────────────────────────
        public async Task<IResponse<GetCashReceiptDto>> CreateCashReceiptAsync(CreateCashReceiptDto dto, int userId, string lang)
        {
            try
            {
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, dto.HealthEntityId))
                    return Forbidden<GetCashReceiptDto>(lang);
                if (dto.Amount <= 0)
                    return Error<GetCashReceiptDto>(400, Localize(lang, "Amount must be greater than zero.", "المبلغ يجب أن يكون أكبر من صفر."));
                if (Clean(dto.Category) == null)
                    return Error<GetCashReceiptDto>(400, Localize(lang, "The item (category) is required.", "البند مطلوب."));
                if (dto.PaymentMethodId != null && !InventoryLookupNames.IsDefined<SupplierPaymentMethod>(dto.PaymentMethodId.Value))
                    return Error<GetCashReceiptDto>(400, Localize(lang, "Invalid payment method.", "طريقة الدفع غير صحيحة."));
                if (dto.ReceiptDate != null && dto.ReceiptDate.Value.Date > DateTime.Today)
                    return Error<GetCashReceiptDto>(400, Localize(lang, "The receipt date cannot be in the future.", "تاريخ الإذن لا يمكن أن يكون في المستقبل."));

                var number = Clean(dto.ReceiptNumber);
                if (number != null && await _cashReceiptRepository.Where(c => c.HealthEntityId == dto.HealthEntityId && c.ReceiptNumber == number).AnyAsync())
                    return Error<GetCashReceiptDto>(400, Localize(lang, $"Receipt number \"{number}\" is already used.", $"رقم الإذن \"{number}\" مستخدم من قبل."));

                var receipt = new CashReceipt
                {
                    HealthEntityId = dto.HealthEntityId,
                    ReceiptNumber = number,
                    ReceiptDate = dto.ReceiptDate ?? DateTime.Now,
                    Category = Clean(dto.Category),
                    Amount = dto.Amount,
                    ReceivedFrom = Clean(dto.ReceivedFrom),
                    PaymentMethod = ((SupplierPaymentMethod)(dto.PaymentMethodId ?? (int)SupplierPaymentMethod.Cash)).ToString(),
                    Description = Clean(dto.Description),
                    CreatedByUserId = userId,
                    CreatedDate = DateTime.Now
                };
                await _cashReceiptRepository.AddAsync(receipt);
                _unitOfWork.Commit();

                return new Response<GetCashReceiptDto> { Data = ToCashReceiptDto(receipt, null, lang) };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                return Error<GetCashReceiptDto>(500, ErrorMessage.InternalServerError);
            }
        }

        public async Task<IResponse<List<GetCashReceiptDto>>> GetCashReceiptsAsync(GetCashReceiptsRequestDto request, int userId, string lang)
        {
            try
            {
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, request.HealthEntityId))
                    return Forbidden<List<GetCashReceiptDto>>(lang);

                var query = _cashReceiptRepository.Where(c => c.HealthEntityId == request.HealthEntityId);
                if (request.FromDate != null)
                    query = query.Where(c => c.ReceiptDate >= request.FromDate.Value.Date);
                if (request.ToDate != null)
                {
                    var to = request.ToDate.Value.Date.AddDays(1);
                    query = query.Where(c => c.ReceiptDate < to);
                }

                var rows = await query
                    .OrderByDescending(c => c.ReceiptDate).ThenByDescending(c => c.Id)
                    .Select(c => new { Receipt = c, CreatedByName = c.CreatedByUser.Name })
                    .ToListAsync();

                return new Response<List<GetCashReceiptDto>> { Data = rows.Select(r => ToCashReceiptDto(r.Receipt, r.CreatedByName, lang)).ToList() };
            }
            catch (Exception)
            {
                return Error<List<GetCashReceiptDto>>(500, ErrorMessage.InternalServerError);
            }
        }

        public async Task<IResponse<OperationStatues>> DeleteCashReceiptAsync(int id, int userId, string lang)
        {
            try
            {
                var receipt = await _cashReceiptRepository.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (receipt == null)
                    return Error<OperationStatues>(404, Localize(lang, "Receipt not found.", "الإذن غير موجود."));
                if (!await _accessService.IsOwnerOfHealthEntityAsync(userId, receipt.HealthEntityId))
                    return Forbidden<OperationStatues>(lang);

                _cashReceiptRepository.Delete(receipt);
                _unitOfWork.Commit();
                return new Response<OperationStatues> { Data = new OperationStatues { Statues = true } };
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                return Error<OperationStatues>(500, ErrorMessage.InternalServerError);
            }
        }

        private static GetCashReceiptDto ToCashReceiptDto(CashReceipt c, string createdByName, string lang) => new GetCashReceiptDto
        {
            Id = c.Id,
            HealthEntityId = c.HealthEntityId,
            ReceiptNumber = c.ReceiptNumber ?? CashReceiptNumber(c.ReceiptDate, c.Id),
            ReceiptDate = c.ReceiptDate,
            Category = c.Category,
            Amount = c.Amount,
            ReceivedFrom = c.ReceivedFrom,
            PaymentMethodId = PaymentMethodId(c.PaymentMethod),
            PaymentMethodName = c.PaymentMethod == null ? null : InventoryLookupNames.PaymentMethod(c.PaymentMethod, lang),
            Description = c.Description,
            CreatedByName = createdByName
        };
    }
}
