using Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Extensions;
using SalamTech.Core.Entities;
using SalamTech.DTO.ErpDashboard;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class ErpDashboardBLL : IErpDashboardBLL
    {
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private readonly IRepository<PatientAppointment> _patientAppointmentRepository;
        private readonly IRepository<PaymentType> _paymentTypeRepository;
        private readonly IRepository<StockBalance> _stockBalanceRepository;
        private readonly IRepository<StockMovement> _stockMovementRepository;
        private readonly IRepository<Employee> _employeeRepository;
        private readonly IAccountingBLL _accountingBLL;
        private readonly ILogger<ErpDashboardBLL> _logger;

        public ErpDashboardBLL(
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IRepository<PatientAppointment> patientAppointmentRepository,
            IRepository<PaymentType> paymentTypeRepository,
            IRepository<StockBalance> stockBalanceRepository,
            IRepository<StockMovement> stockMovementRepository,
            IRepository<Employee> employeeRepository,
            IAccountingBLL accountingBLL,
            ILogger<ErpDashboardBLL> logger)
        {
            _logger = logger;
            _doctorRepository = doctorRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _paymentTypeRepository = paymentTypeRepository;
            _stockBalanceRepository = stockBalanceRepository;
            _stockMovementRepository = stockMovementRepository;
            _employeeRepository = employeeRepository;
            _accountingBLL = accountingBLL;
        }

        private static string Localize(string lang, string en, string ar)
        {
            if (lang == "ar")
                return string.IsNullOrWhiteSpace(ar) ? en : ar;
            return string.IsNullOrWhiteSpace(en) ? ar : en;
        }

        /// <summary>Doctor names are stored with "*" between name parts.</summary>
        private static string DoctorName(string name)
        {
            return name?.Replace("*", " ");
        }

        private static Response<T> ErrorResponse<T>(int code, string message)
        {
            return new Response<T> { Success = false, MessageCode = code, Message = message };
        }

        private static Response<T> ForbiddenResponse<T>()
        {
            return ErrorResponse<T>(403, "Unauthorized: you don't have access to this clinic.");
        }

        private Task<int?> GetDoctorIdAsync(int userId)
        {
            return _doctorRepository.Where(d => d.UserId == userId).Select(d => (int?)d.Id).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Clinics the doctor is linked to. ownedOnly = the doctor's own clinics (not part of a polyclinic/hospital),
        /// which are the only ones the ERP lets the doctor manage.
        /// </summary>
        private async Task<List<ErpDashboardClinicDto>> GetDoctorClinicsAsync(int doctorId, string lang, bool ownedOnly = true)
        {
            var query = _healthEntityDoctorRepository
                .Where(h => h.DoctorId == doctorId);

            if (ownedOnly)
                query = query.Where(h => h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null);

            var rows = await query
                .Select(h => new
                {
                    h.HealthEntityId,
                    h.HealthEntity.Name,
                    h.HealthEntity.NameAr,
                    h.HealthEntity.Logo,
                    h.HealthEntity.Address,
                    h.HealthEntity.Street,
                    h.HealthEntity.BlockNo,
                    h.HealthEntity.FloorNo,
                    h.HealthEntity.ApartmentNo,
                    AreaName = h.HealthEntity.Area.Name,
                    AreaNameAr = h.HealthEntity.Area.NameAr,
                    CityName = h.HealthEntity.City.Name,
                    CityNameAr = h.HealthEntity.City.NameAr,
                    IsOwned = h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null,
                    Phone = h.HealthEntity.HealthEntityPhones.Select(p => p.Phone).FirstOrDefault()
                })
                .ToListAsync();

            // A doctor may be linked to the same clinic more than once (e.g. per department)
            return rows
                .GroupBy(r => r.HealthEntityId)
                .Select(g => g.First())
                .OrderByDescending(r => r.IsOwned).ThenBy(r => r.HealthEntityId)
                .Select(r =>
                {
                    var address = string.IsNullOrWhiteSpace(r.Address) ? r.Street : r.Address;
                    var areaName = Localize(lang, r.AreaName, r.AreaNameAr);
                    var cityName = Localize(lang, r.CityName, r.CityNameAr);

                    return new ErpDashboardClinicDto
                    {
                        HealthEntityId = r.HealthEntityId,
                        Name = Localize(lang, r.Name, r.NameAr),
                        Logo = string.IsNullOrEmpty(r.Logo) ? null : ImagePathHelper.ToBlobImageUrl(r.Logo),
                        Address = address,
                        AreaName = areaName,
                        CityName = cityName,
                        FullAddress = BuildFullAddress(lang, address, r.BlockNo, r.FloorNo, r.ApartmentNo, areaName, cityName),
                        Phone = r.Phone,
                        IsOwned = r.IsOwned
                    };
                })
                .ToList();
        }

        /// <summary>"شارع عباس العقاد، مبنى 5، الدور 3، عيادة 12، مدينة نصر، القاهرة" / "Abbas El-Akkad St, Building 5, Floor 3, Clinic 12, Nasr City, Cairo".</summary>
        private static string BuildFullAddress(string lang, string address, string blockNo, int? floorNo, string apartmentNo, string areaName, string cityName)
        {
            var isAr = lang == "ar";
            var parts = new List<string>
            {
                address,
                string.IsNullOrWhiteSpace(blockNo) ? null : (isAr ? "مبنى " : "Building ") + blockNo,
                floorNo == null ? null : (isAr ? "الدور " : "Floor ") + floorNo,
                string.IsNullOrWhiteSpace(apartmentNo) ? null : (isAr ? "عيادة " : "Clinic ") + apartmentNo,
                areaName,
                cityName
            };

            return string.Join(isAr ? "، " : ", ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()));
        }

        // ── Branch switcher ──────────────────────────────────────────
        public async Task<IResponse<List<ErpBranchDto>>> GetBranchesAsync(int? healthEntityId, int userId, string lang)
        {
            var response = new Response<List<ErpBranchDto>>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return ErrorResponse<List<ErpBranchDto>>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinics = await GetDoctorClinicsAsync(doctorId.Value, lang, ownedOnly: false);

                // Only an owned clinic can be the active branch
                var selectedId = healthEntityId != null && clinics.Any(c => c.HealthEntityId == healthEntityId && c.IsOwned)
                    ? healthEntityId.Value
                    : clinics.Where(c => c.IsOwned).Select(c => c.HealthEntityId).FirstOrDefault();

                response.Data = clinics.Select(c => new ErpBranchDto
                {
                    HealthEntityId = c.HealthEntityId,
                    Name = c.Name,
                    Logo = c.Logo,
                    FullAddress = c.FullAddress,
                    IsOwned = c.IsOwned,
                    OwnershipText = c.IsOwned
                        ? Localize(lang, "Owned by you", "مملوكة لك")
                        : Localize(lang, "Not owned", "غير مملوكة"),
                    IsSelected = c.HealthEntityId == selectedId
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                return ErrorResponse<List<ErpBranchDto>>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }

        // ── Dashboard ────────────────────────────────────────────────
        public async Task<IResponse<GetErpDashboardDto>> GetDashboardAsync(int? healthEntityId, int userId, string lang)
        {
            var response = new Response<GetErpDashboardDto>();
            try
            {
                var doctor = await _doctorRepository
                    .Where(d => d.UserId == userId)
                    .Select(d => new
                    {
                        d.Id,
                        d.FullName,
                        d.FullNameAr,
                        d.NickName,
                        d.NickNameAr,
                        d.Image,
                        d.DoctorInfo,
                        d.DoctorInfoAr,
                        d.LicenseNumber,
                        d.SyndicateId,
                        SeniorityName = d.SeniorityLevel.Name,
                        SeniorityNameAr = d.SeniorityLevel.NameAr,
                        SpecialistName = d.Specialist.Name,
                        SpecialistNameAr = d.Specialist.NameAr
                    })
                    .FirstOrDefaultAsync();

                if (doctor == null)
                    return ErrorResponse<GetErpDashboardDto>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinics = await GetDoctorClinicsAsync(doctor.Id, lang);
                var clinicIds = clinics.Select(c => c.HealthEntityId).ToList();

                if (healthEntityId != null && !clinicIds.Contains(healthEntityId.Value))
                    return ForbiddenResponse<GetErpDashboardDto>();
                var selectedId = healthEntityId ?? clinicIds.FirstOrDefault();

                // Always the current month and today's cash drawer
                var now = DateTime.Now;
                var month = now.Month;
                var year = now.Year;

                var result = new GetErpDashboardDto
                {
                    Doctor = new ErpDoctorProfileDto
                    {
                        DoctorId = doctor.Id,
                        Name = DoctorName(Localize(lang, doctor.FullName, doctor.FullNameAr)),
                        NickName = DoctorName(Localize(lang, doctor.NickName, doctor.NickNameAr)),
                        Image = string.IsNullOrEmpty(doctor.Image) ? null : ImagePathHelper.ToBlobImageUrl(doctor.Image),
                        SeniorityLevel = Localize(lang, doctor.SeniorityName, doctor.SeniorityNameAr),
                        Specialist = Localize(lang, doctor.SpecialistName, doctor.SpecialistNameAr),
                        Bio = Localize(lang, doctor.DoctorInfo, doctor.DoctorInfoAr),
                        LicenseNumber = doctor.LicenseNumber,
                        SyndicateId = doctor.SyndicateId
                    },
                    SelectedHealthEntityId = selectedId,
                    Month = month,
                    Year = year,
                    Clinics = clinics,
                    Stats = new ErpDashboardStatsDto(),
                    Schedules = new List<ErpClinicScheduleDto>(),
                    ConsultationPrices = new List<ErpConsultationPriceDto>()
                };

                if (clinicIds.Count == 0)
                {
                    result.DailyCash = new ErpDailyCashDto { Date = now.Date, PaymentMethods = new List<ErpPaymentMethodTotalDto>() };
                    response.Data = result;
                    return response;
                }

                // Monthly financials per clinic
                var summaries = await _accountingBLL.CalculateFinancialSummariesAsync(clinicIds, month, year);
                foreach (var clinic in clinics)
                {
                    clinic.MonthRevenue = summaries.First(s => s.HealthEntityId == clinic.HealthEntityId).TotalRevenue;
                    clinic.IsSelected = clinic.HealthEntityId == selectedId;
                }

                result.Stats.SelectedClinicRevenue = summaries.First(s => s.HealthEntityId == selectedId).TotalRevenue;
                result.Stats.TotalRevenue = summaries.Sum(s => s.TotalRevenue);
                result.Stats.TotalExpenses = summaries.Sum(s => s.TotalExpenses);
                result.Stats.NetProfit = summaries.Sum(s => s.NetProfit);

                result.Stats.LowStockItemsCount = await _stockBalanceRepository
                    .Where(b => b.HealthEntityId == selectedId
                        && b.InventoryItem.IsActive
                        && b.InventoryItem.MinimumThreshold != null
                        && b.Quantity <= b.InventoryItem.MinimumThreshold)
                    .CountAsync();

                result.Stats.EmployeesCount = await _employeeRepository
                    .Where(e => e.HealthEntityId == selectedId && e.IsActive)
                    .CountAsync();

                result.DailyCash = await GetDailyCashAsync(selectedId, now.Date, lang);
                (result.Schedules, result.ConsultationPrices) = await BuildSchedulesAsync(doctor.Id, clinics, selectedId, lang);

                response.Data = result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                return ErrorResponse<GetErpDashboardDto>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }

        private async Task<ErpDailyCashDto> GetDailyCashAsync(int healthEntityId, DateTime date, string lang)
        {
            var nextDay = date.AddDays(1);

            var totals = await _patientAppointmentRepository
                .Where(a => !a.IsCancel
                    && a.AppointmentDate >= date && a.AppointmentDate < nextDay
                    && a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == healthEntityId)
                .GroupBy(a => a.PaymentMethodID)
                .Select(g => new { PaymentMethodId = g.Key, Count = g.Count(), Amount = g.Sum(a => a.Fees) })
                .ToListAsync();

            var methodIds = totals.Where(t => t.PaymentMethodId != null).Select(t => t.PaymentMethodId.Value).ToList();
            var paymentTypes = await _paymentTypeRepository
                .Where(p => methodIds.Contains(p.Id))
                .Select(p => new { p.Id, p.Name, p.NameAr })
                .ToListAsync();

            return new ErpDailyCashDto
            {
                Date = date,
                AppointmentsCount = totals.Sum(t => t.Count),
                TotalAmount = totals.Sum(t => t.Amount),
                PaymentMethods = totals
                    .OrderBy(t => t.PaymentMethodId ?? int.MaxValue)
                    .Select(t =>
                    {
                        var type = paymentTypes.FirstOrDefault(p => p.Id == t.PaymentMethodId);
                        return new ErpPaymentMethodTotalDto
                        {
                            PaymentMethodId = t.PaymentMethodId,
                            Name = type != null ? Localize(lang, type.Name, type.NameAr) : Localize(lang, "Unspecified", "غير محدد"),
                            Count = t.Count,
                            Amount = t.Amount
                        };
                    })
                    .ToList()
            };
        }

        // ── Schedules ────────────────────────────────────────────────
        /// <summary>12h clock with a localized suffix: "05:00 مساءً" / "05:00 PM".</summary>
        private static string FormatTime(TimeSpan time, string lang)
        {
            var hour = time.Hours % 12 == 0 ? 12 : time.Hours % 12;
            var isPm = time.Hours >= 12;
            var suffix = lang == "ar" ? (isPm ? "مساءً" : "صباحاً") : (isPm ? "PM" : "AM");
            return $"{hour:00}:{time.Minutes:00} {suffix}";
        }

        private static string FormatRange(TimeSpan from, TimeSpan to, string lang)
        {
            return $"{FormatTime(from, lang)} - {FormatTime(to, lang)}";
        }

        private static string DurationText(int? minutes, string lang)
        {
            if (minutes == null)
                return null;
            return lang == "ar" ? $"{minutes} دقيقة" : $"{minutes} min";
        }

        /// <summary>Weekly schedule cards for all clinics + consultation prices of the selected clinic (one query).</summary>
        private async Task<(List<ErpClinicScheduleDto> Schedules, List<ErpConsultationPriceDto> Prices)> BuildSchedulesAsync(
            int doctorId, List<ErpDashboardClinicDto> clinics, int selectedId, string lang)
        {
            var clinicIds = clinics.Select(c => c.HealthEntityId).ToList();

            // Weekly (recurring) schedule only — date-specific working days are excluded
            var slots = await _doctorWorkingDayTimeRepository
                .Where(t => !t.Inactive
                    && !t.DoctorWorkingDay.Inactive
                    && t.DoctorWorkingDay.DayId != null
                    && t.DoctorWorkingDay.WorkingDate == null
                    && t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == doctorId
                    && clinicIds.Contains(t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId))
                .Select(t => new
                {
                    t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId,
                    DayId = t.DoctorWorkingDay.DayId.Value,
                    DayName = t.DoctorWorkingDay.Day.Name,
                    DayNameAr = t.DoctorWorkingDay.Day.NameAr,
                    t.TimeFrom,
                    t.TimeTo,
                    t.MaxNoOfPatients,
                    t.Fees,
                    t.FollowUp_Fees,
                    Duration = (int?)t.DurationMedicalExamination.Duration,
                    ExamTypeId = (int?)t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId,
                    ExamName = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name,
                    ExamNameAr = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr,
                    ExamDescription = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.description,
                    ExamDescriptionAr = t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.descriptionAr
                })
                .ToListAsync();

            // لائحة أسعار الكشوفات — one row per consultation type and fee combination at the selected clinic
            var prices = slots
                .Where(s => s.HealthEntityId == selectedId && s.ExamTypeId != null)
                .GroupBy(s => new { s.ExamTypeId, s.Fees, s.FollowUp_Fees, s.Duration })
                .OrderBy(g => g.Key.ExamTypeId).ThenBy(g => g.Key.Fees)
                .Select(g => new ErpConsultationPriceDto
                {
                    ExaminationTypeId = g.Key.ExamTypeId.Value,
                    Name = Localize(lang, g.First().ExamName, g.First().ExamNameAr),
                    Description = Localize(lang, g.First().ExamDescription, g.First().ExamDescriptionAr),
                    DurationMinutes = g.Key.Duration,
                    DurationText = DurationText(g.Key.Duration, lang),
                    Price = g.Key.Fees,
                    FollowUpPrice = g.Key.FollowUp_Fees
                })
                .ToList();

            var separator = " • ";

            var schedules = clinics.Select(clinic =>
            {
                var clinicSlots = slots.Where(s => s.HealthEntityId == clinic.HealthEntityId).ToList();

                var days = clinicSlots
                    .GroupBy(s => s.DayId)
                    // Day table: 1 = Sunday … 7 = Saturday; the Egyptian week starts on Saturday
                    .OrderBy(g => g.Key % 7)
                    .Select(g => new ErpScheduleDayDto
                    {
                        DayId = g.Key,
                        DayName = Localize(lang, g.First().DayName, g.First().DayNameAr),
                        WorkingHoursText = FormatRange(g.Min(s => s.TimeFrom), g.Max(s => s.TimeTo), lang),
                        Capacity = g.Any(s => s.MaxNoOfPatients != null) ? g.Sum(s => s.MaxNoOfPatients ?? 0) : (int?)null,
                        Slots = g.OrderBy(s => s.TimeFrom).Select(s => new ErpScheduleSlotDto
                        {
                            TimeFrom = s.TimeFrom.ToString(@"hh\:mm"),
                            TimeTo = s.TimeTo.ToString(@"hh\:mm"),
                            TimeFromText = FormatTime(s.TimeFrom, lang),
                            TimeToText = FormatTime(s.TimeTo, lang),
                            MaxNoOfPatients = s.MaxNoOfPatients,
                            ExaminationType = Localize(lang, s.ExamName, s.ExamNameAr),
                            Fees = s.Fees,
                            FollowUpFees = s.FollowUp_Fees,
                            DurationMinutes = s.Duration
                        }).ToList()
                    })
                    .ToList();

                var capacities = days.Where(d => d.Capacity != null).Select(d => d.Capacity.Value).ToList();
                var workingDays = days.Select(d => d.DayName).ToList();
                var hasSlots = clinicSlots.Count > 0;

                return new ErpClinicScheduleDto
                {
                    HealthEntityId = clinic.HealthEntityId,
                    ClinicName = clinic.Name,
                    Phone = clinic.Phone,
                    IsSelected = clinic.HealthEntityId == selectedId,
                    DailyCapacity = capacities.Count > 0 ? capacities.Max() : (int?)null,
                    WorkingDays = workingDays,
                    WorkingDaysText = string.Join(separator, workingDays),
                    TimeFrom = hasSlots ? clinicSlots.Min(s => s.TimeFrom).ToString(@"hh\:mm") : null,
                    TimeTo = hasSlots ? clinicSlots.Max(s => s.TimeTo).ToString(@"hh\:mm") : null,
                    WorkingHoursText = hasSlots ? FormatRange(clinicSlots.Min(s => s.TimeFrom), clinicSlots.Max(s => s.TimeTo), lang) : null,
                    Days = days
                };
            }).ToList();

            return (schedules, prices);
        }

        // ── Consumption log ──────────────────────────────────────────
        public async Task<IResponse<GetErpConsumptionLogDto>> GetConsumptionLogAsync(GetErpConsumptionLogRequestDto request, int userId, string lang)
        {
            var response = new Response<GetErpConsumptionLogDto>();
            try
            {
                var doctorId = await GetDoctorIdAsync(userId);
                if (doctorId == null)
                    return ErrorResponse<GetErpConsumptionLogDto>(404, ErrorMessage.CreateDoctorProfileFirst);

                var clinicIds = await _healthEntityDoctorRepository
                    .Where(h => h.DoctorId == doctorId
                        && h.HealthEntity.Poly_infoID == null && h.HealthEntity.Hospital_InfoID == null)
                    .Select(h => h.HealthEntityId)
                    .Distinct()
                    .ToListAsync();

                if (request.HealthEntityId != null)
                {
                    if (!clinicIds.Contains(request.HealthEntityId.Value))
                        return ForbiddenResponse<GetErpConsumptionLogDto>();
                    clinicIds = new List<int> { request.HealthEntityId.Value };
                }

                var pageNumber = Math.Max(request.PageNumber, 1);
                var pageSize = Math.Clamp(request.PageSize, 1, 100);

                var query = _stockMovementRepository
                    .Where(m => m.MovementType == (int)StockMovementType.Out && clinicIds.Contains(m.HealthEntityId));

                var totalCount = await query.CountAsync();

                var rows = await query
                    .OrderByDescending(m => m.MovementDate).ThenByDescending(m => m.Id)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(m => new
                    {
                        m.Id,
                        m.MovementDate,
                        m.PatientId,
                        PatientName = m.Patient.FullName,
                        PatientNameAr = m.Patient.FullNameAr,
                        FreeTextPatientName = m.PatientName,
                        m.PrescriptionNumber,
                        m.InventoryItemId,
                        ItemName = m.InventoryItem.Name,
                        ItemNameAr = m.InventoryItem.NameAr,
                        m.InventoryItem.Unit,
                        UnitAr = m.InventoryItem.UnitAr,
                        m.Quantity,
                        m.HealthEntityId,
                        ClinicName = m.HealthEntity.Name,
                        ClinicNameAr = m.HealthEntity.NameAr,
                        m.CreatedByUserId,
                        UserName = m.CreatedByUser.Name,
                        m.Notes
                    })
                    .ToListAsync();

                // "القائم بالصرف": doctor or employee name in the request language, falling back to the account name
                var userIds = rows.Where(r => r.CreatedByUserId != null).Select(r => r.CreatedByUserId.Value).Distinct().ToList();
                var doctorNames = await _doctorRepository
                    .Where(d => userIds.Contains(d.UserId))
                    .Select(d => new { d.UserId, d.FullName, d.FullNameAr })
                    .ToListAsync();
                var employeeNames = await _employeeRepository
                    .Where(e => e.UserId != null && userIds.Contains(e.UserId.Value))
                    .Select(e => new { UserId = e.UserId.Value, e.FullName, e.FullNameAr })
                    .ToListAsync();

                string DispensedByName(int? createdByUserId, string userName)
                {
                    var doctorName = doctorNames.FirstOrDefault(d => d.UserId == createdByUserId);
                    if (doctorName != null)
                        return DoctorName(Localize(lang, doctorName.FullName, doctorName.FullNameAr));
                    var employeeName = employeeNames.FirstOrDefault(e => e.UserId == createdByUserId);
                    if (employeeName != null)
                        return Localize(lang, employeeName.FullName, employeeName.FullNameAr);
                    return userName;
                }

                response.Data = new GetErpConsumptionLogDto
                {
                    TotalCount = totalCount,
                    Items = rows.Select(r => new ErpConsumptionLogItemDto
                    {
                        Id = r.Id,
                        MovementDate = r.MovementDate,
                        PatientId = r.PatientId,
                        PatientName = r.PatientId != null ? Localize(lang, r.PatientName, r.PatientNameAr) : r.FreeTextPatientName,
                        InventoryItemId = r.InventoryItemId,
                        ItemName = Localize(lang, r.ItemName, r.ItemNameAr),
                        Unit = Localize(lang, r.Unit, r.UnitAr),
                        PrescriptionNumber = r.PrescriptionNumber,
                        Quantity = r.Quantity,
                        HealthEntityId = r.HealthEntityId,
                        ClinicName = Localize(lang, r.ClinicName, r.ClinicNameAr),
                        DispensedBy = DispensedByName(r.CreatedByUserId, r.UserName),
                        Notes = r.Notes
                    }).ToList()
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ERP request failed");
                return ErrorResponse<GetErpConsumptionLogDto>(500, ErrorMessage.InternalServerError);
            }
            return response;
        }
    }
}
