using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Syncs PatientAppointment records to Zoho CRM CustomModule12 (Patient Booking).
    /// Upsert key: Code = local AppointmentId.
    /// Status picklist: Upcoming | Complete | Cancel
    /// </summary>
    public class ZohoPatientBookingService : IZohoPatientBookingService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private const string BookingModule = "CustomModule12";
        private const string StatusUpcoming = "Upcoming";
        private const string StatusComplete = "Complete";
        private const string StatusCancel = "Cancel";

        private readonly ILogger<ZohoPatientBookingService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;

        private readonly IRepository<PatientAppointment> _appointmentRepository;
        private readonly IRepository<Patient> _patientRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<DoctorWorkingDayTime> _scheduleRepository;
        private readonly IUnitOfWork _unitOfWork;

        // Token cache
        private string _accessToken;
        private DateTime _tokenExpiryTime;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);

        public ZohoPatientBookingService(
            ILogger<ZohoPatientBookingService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IRepository<PatientAppointment> appointmentRepository,
            IRepository<Patient> patientRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<DoctorWorkingDayTime> scheduleRepository,
            IUnitOfWork unitOfWork
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _appointmentRepository = appointmentRepository;
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _healthEntityRepository = healthEntityRepository;
            _scheduleRepository = scheduleRepository;
            _unitOfWork = unitOfWork;
        }

        // ═══════════════════════════════════════════════════════════
        // Public API
        // ═══════════════════════════════════════════════════════════

        public Task<(int Synced, int Failed)> SyncUpcomingAppointmentsAsync(int skip, int take)
            => SyncAsync(StatusUpcoming, skip, take);

        public Task<(int Synced, int Failed)> SyncCompletedAppointmentsAsync(int skip, int take)
            => SyncAsync(StatusComplete, skip, take);

        public Task<(int Synced, int Failed)> SyncCancelledAppointmentsAsync(int skip, int take)
            => SyncAsync(StatusCancel, skip, take);

        public async Task<(int Synced, int Failed)> SyncAllAppointmentsAsync(int skip, int take)
        {
            var (s1, f1) = await SyncAsync(StatusUpcoming, skip, take);
            var (s2, f2) = await SyncAsync(StatusComplete, skip, take);
            var (s3, f3) = await SyncAsync(StatusCancel, skip, take);
            return (s1 + s2 + s3, f1 + f2 + f3);
        }

        // ═══════════════════════════════════════════════════════════
        // Core sync logic
        // ═══════════════════════════════════════════════════════════

        private async Task<(int Synced, int Failed)> SyncAsync(string status, int skip, int take)
        {
            int synced = 0, failed = 0;
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();

                var appointments = await QueryAppointmentsAsync(status, skip, take);
                _logger.LogInformation("SyncPatientBookings status={Status} count={Count}", status, appointments.Count);

                // Build lookup: Code (AppointmentId) → local entity (for writing ZohoId back)
                var appointmentById = appointments.ToDictionary(a => a.Id.ToString());

                const int batchSize = 100;
                for (int i = 0; i < appointments.Count; i += batchSize)
                {
                    var batch = appointments.Skip(i).Take(batchSize).ToList();
                    var dtos = batch.Select(a => MapToDto(a, status)).Where(d => d != null).ToList();
                    if (dtos.Count == 0) continue;

                    var results = await PushBatchAsync(client, dtos);
                    synced += results.Count(r => r.Success);
                    failed += results.Count(r => !r.Success);

                    // Persist ZohoId + Code back to DB for records that succeeded
                    foreach (var r in results.Where(r => r.Success && !string.IsNullOrWhiteSpace(r.ZohoId)))
                    {
                        if (!appointmentById.TryGetValue(r.Code, out var appt)) continue;
                        var local = await _appointmentRepository
                            .Where(x => x.Id == appt.Id)
                            .FirstOrDefaultAsync();
                        if (local == null) continue;

                        local.ZohoId = r.ZohoId;
                        local.Code   = r.Code;
                        _unitOfWork.Commit();
                        _logger.LogInformation("Saved ZohoId={ZohoId} for AppointmentId={Id}", r.ZohoId, appt.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in SyncAsync status={Status}", status);
                failed++;
            }
            return (synced, failed);
        }

        private async Task<List<PatientAppointment>> QueryAppointmentsAsync(string status, int skip, int take)
        {
            IQueryable<PatientAppointment> query = _appointmentRepository.GetAllAsNoTracking()
                .Include(a => a.Patient)       // Patient.ZohoId — Accounts lookup
                    .ThenInclude(p => p.User)
                .Include(a => a.Doctor)        // Doctor.ZohoId — CustomModule22 lookup
                .Include(a => a.DoctorWorkingDayTime)   // ZohoScheduleId — CustomModule7 lookup
                    .ThenInclude(t => t.DoctorWorkingDay)
                        .ThenInclude(d => d.HealthEntityDoctor)
                            .ThenInclude(he => he.HealthEntity);  // ZohoRecordId — CustomModule6 lookup

            query = status switch
            {
                StatusUpcoming => query.Where(a => !a.IsCancel && a.AppointmentDate > DateTime.Now),
                StatusComplete => query.Where(a => a.IsCompleted == true),
                StatusCancel   => query.Where(a => a.IsCancel),
                _              => query
            };

            return await query.OrderByDescending(a => a.AppointmentDate)
                .Skip(skip).Take(take)
                .ToListAsync();
        }

        private ZohoPatientBookingPushDto MapToDto(PatientAppointment a, string status)
        {
            try
            {
                // Doctor → CustomModule22 (stored in Doctor.ZohoId)
                var doctorZohoId = a.Doctor?.ZohoId;

                // Clinic → CustomModule6 (stored in HealthEntity.ZohoRecordId)
                var clinicZohoId = a.DoctorWorkingDayTime?
                    .DoctorWorkingDay?.HealthEntityDoctor?.HealthEntity?.ZohoRecordId;

                // Schedule → CustomModule7 (stored in DoctorWorkingDayTime.ZohoScheduleId)
                var scheduleZohoId = a.DoctorWorkingDayTime?.ZohoScheduleId;

                // Patient → Accounts (stored in Patient.ZohoId)
                var patientZohoId = a.Patient?.ZohoId;

                var appointmentCode = !string.IsNullOrWhiteSpace(a.Code) ? a.Code : a.Id.ToString();

                // Use schedule fees as fallback when appointment-level fees is 0
                var effectiveFees = (a.Fees > 0) ? a.Fees : (a.DoctorWorkingDayTime?.Fees ?? 0);

                var dto = new ZohoPatientBookingPushDto
                {
                    Code            = appointmentCode,
                    Name            = appointmentCode,
                    BookingStatus   = status,
                    AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                    Fees            = effectiveFees,
                    IsCompleted     = a.IsCompleted,
                    IsCancelled     = a.IsCancel,
                    CancelReason    = a.CancelReason,
                };

                // Doctor lookup → CustomModule22
                if (!string.IsNullOrWhiteSpace(doctorZohoId))
                    dto.Doctor = new { id = doctorZohoId };

                // Clinic lookup → CustomModule6
                if (!string.IsNullOrWhiteSpace(clinicZohoId))
                    dto.Clinic = new { id = clinicZohoId };

                // Schedule lookup → CustomModule7
                if (!string.IsNullOrWhiteSpace(scheduleZohoId))
                    dto.Schedule = new { id = scheduleZohoId };

                // Patient lookup → Accounts (use ZohoId if synced, otherwise Zoho will reject)
                if (!string.IsNullOrWhiteSpace(patientZohoId))
                    dto.Patient = new { id = patientZohoId };

                if (string.IsNullOrWhiteSpace(patientZohoId))
                    _logger.LogWarning("AppointmentId={Id}: Patient has no ZohoId — Patient won't be linked. Sync patients first.", a.Id);

                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MapToDto failed for AppointmentId={Id}", a.Id);
                return null;
            }
        }

        private record UpsertResult(string Code, string ZohoId, bool Success);

        private async Task<List<UpsertResult>> PushBatchAsync(
            HttpClient client, List<ZohoPatientBookingPushDto> dtos)
        {
            var fallback = dtos.Select(d => new UpsertResult(d.Code, null, false)).ToList();
            try
            {
                var payload = new
                {
                    data = dtos,
                    duplicate_check_fields = new[] { "Code" }
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = BuildApiUrl($"{BookingModule}/upsert");
                var response = await client.PostAsync(url, content);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Zoho upsert failed HTTP {Status}: {Body}", (int)response.StatusCode, body);
                    return fallback;
                }

                var results = new List<UpsertResult>();
                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("data", out var dataArr))
                    return dtos.Select(d => new UpsertResult(d.Code, null, true)).ToList();

                int idx = 0;
                foreach (var item in dataArr.EnumerateArray())
                {
                    var statusCode = item.TryGetProperty("code", out var sc) ? sc.GetString() : null;
                    var success = statusCode == "SUCCESS" || statusCode == "DUPLICATE";

                    string zohoId = null;
                    if (success && item.TryGetProperty("details", out var details))
                        details.TryGetProperty("id", out var idProp);  // read below
                    if (success && item.TryGetProperty("details", out var det) &&
                        det.TryGetProperty("id", out var idEl))
                        zohoId = idEl.GetString();

                    var code = idx < dtos.Count ? dtos[idx].Code : null;
                    results.Add(new UpsertResult(code, zohoId, success));

                    if (!success)
                        _logger.LogWarning("Zoho booking upsert item failed Code={Code}: {Item}", code, item.GetRawText());

                    idx++;
                }

                return results;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushBatchAsync error for {Count} records", dtos.Count);
                return fallback;
            }
        }

        // ═══════════════════════════════════════════════════════════
        // IMPORT  —  Zoho CustomModule12 → local DB
        // ═══════════════════════════════════════════════════════════

        public async Task<(int Created, int Updated, int Failed)> ImportAppointmentsFromZohoAsync(int skip, int take)
        {
            int created = 0, updated = 0, failed = 0;
            const string fields = "id,Code,Name,Booking_Status,Appointment_Date,Fees,Cancel_Reason," +
                                   "Is_Completed,Is_Cancelled,Patient,Doctor,Clinic,Schedule";

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };

                string pageToken = null;
                int fetched = 0;
                bool moreRecords = true;

                while (moreRecords && fetched < skip + take)
                {
                    var url = BuildApiUrl($"{BookingModule}?per_page=200&fields={fields}" +
                                         (pageToken != null ? $"&page_token={Uri.EscapeDataString(pageToken)}" : ""));

                    var response = await client.GetAsync(url);
                    var body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("ImportAppointments Zoho fetch failed {Status}: {Body}", (int)response.StatusCode, body);
                        break;
                    }

                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPatientBookingReadDto>>(body, options);
                    if (result?.Data == null || !result.Data.Any()) break;

                    // Fetch full record for each (since list endpoint returns limited fields for lookups)
                    foreach (var item in result.Data)
                    {
                        fetched++;
                        if (fetched <= skip) continue;
                        if (fetched > skip + take) break;

                        try
                        {
                            var full = await FetchBookingByZohoIdAsync(client, item.Id, fields, options);
                            if (full == null) { failed++; continue; }

                            var action = await UpsertOneAppointmentAsync(full);
                            if (action == "CREATED") created++;
                            else if (action == "UPDATED") updated++;
                        }
                        catch (Exception ex)
                        {
                            failed++;
                            _logger.LogError(ex, "ImportAppointments failed for ZohoId={ZohoId}", item.Id);
                        }
                    }

                    pageToken = result.Info?.NextPageToken;
                    moreRecords = result.Info?.MoreRecords ?? false;
                }

                _logger.LogInformation("ImportAppointments done — created={C}, updated={U}, failed={F}", created, updated, failed);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error in ImportAppointmentsFromZohoAsync");
                failed++;
            }

            return (created, updated, failed);
        }

        private async Task<ZohoPatientBookingReadDto> FetchBookingByZohoIdAsync(
            HttpClient client, string zohoId, string fields, JsonSerializerOptions options)
        {
            var url = BuildApiUrl($"{BookingModule}/{zohoId}?fields={fields}");
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            var body = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPatientBookingReadDto>>(body, options);
            return result?.Data?.FirstOrDefault();
        }

        private async Task<string> UpsertOneAppointmentAsync(ZohoPatientBookingReadDto crm)
        {
            // ── Resolve local IDs from Zoho lookup IDs ────────────────────────

            // Patient → Accounts ZohoId
            int? patientId = null;
            var patientZohoId = (crm.PatientLookupId);
            if (!string.IsNullOrWhiteSpace(patientZohoId))
                patientId = (await _patientRepository
                    .Where(p => p.ZohoId == patientZohoId)
                    .FirstOrDefaultAsync())?.Id;

            // Doctor → CustomModule22 ZohoId
            int? doctorId = null;
            var doctorZohoId = crm.DoctorLookupId;
            if (!string.IsNullOrWhiteSpace(doctorZohoId))
                doctorId = (await _doctorRepository
                    .Where(d => d.ZohoId == doctorZohoId)
                    .FirstOrDefaultAsync())?.Id;

            // Schedule → CustomModule7 ZohoScheduleId
            int? scheduleId = null;
            var scheduleZohoId = crm.ScheduleLookupId;
            if (!string.IsNullOrWhiteSpace(scheduleZohoId))
                scheduleId = (await _scheduleRepository
                    .Where(s => s.ZohoScheduleId == scheduleZohoId)
                    .FirstOrDefaultAsync())?.Id;

            // Parse date
            DateTime appointmentDate = default;
            if (!string.IsNullOrWhiteSpace(crm.AppointmentDate))
                DateTime.TryParse(crm.AppointmentDate, out appointmentDate);

            // Status → flags
            var isCancel    = crm.BookingStatus == StatusCancel;
            var isCompleted = crm.BookingStatus == StatusComplete;

            // ── Find existing appointment ─────────────────────────────────────
            PatientAppointment existing = null;

            if (!string.IsNullOrWhiteSpace(crm.Code))
                existing = await _appointmentRepository
                    .Where(a => a.Code == crm.Code)
                    .FirstOrDefaultAsync();

            if (existing == null && !string.IsNullOrWhiteSpace(crm.Id))
                existing = await _appointmentRepository
                    .Where(a => a.ZohoId == crm.Id)
                    .FirstOrDefaultAsync();

            if (existing == null)
            {
                // CREATE
                var appt = new PatientAppointment
                {
                    ZohoId                  = crm.Id,
                    Code                    = !string.IsNullOrWhiteSpace(crm.Code) ? crm.Code
                                              : "APPT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant(),
                    PatientId               = patientId ?? 0,
                    DoctorId                = doctorId,
                    DoctorWorkingDayTimeId  = scheduleId,
                    AppointmentDate         = appointmentDate != default ? appointmentDate : DateTime.Now,
                    Fees                    = crm.Fees ?? 0,
                    IsCancel                = isCancel,
                    IsCompleted             = isCompleted,
                    CancelReason            = crm.CancelReason,
                    AppointmentSlot         = crm.AppointmentSlot1,
                    CreatedDate             = DateTime.UtcNow.AddHours(3),
                };
                await _appointmentRepository.AddAsync(appt);
                _unitOfWork.Commit();
                _logger.LogInformation("ImportAppointments CREATED AppointmentId={Id} ZohoId={ZohoId}", appt.Id, crm.Id);
                return "CREATED";
            }
            else
            {
                // UPDATE — only overwrite fields that Zoho owns
                existing.ZohoId      = crm.Id;
                existing.IsCancel    = isCancel;
                existing.IsCompleted = isCompleted;
                existing.AppointmentDate      = appointmentDate != default ? appointmentDate : existing.AppointmentDate;
                existing.Fees                 = crm.Fees ?? existing.Fees;
                existing.CancelReason         = crm.CancelReason ?? existing.CancelReason;
                existing.AppointmentSlot      = crm.AppointmentSlot1 ?? existing.AppointmentSlot;
                if (doctorId.HasValue)  existing.DoctorId               = doctorId;
                if (scheduleId.HasValue) existing.DoctorWorkingDayTimeId = scheduleId;
                if (patientId.HasValue) existing.PatientId               = patientId.Value;
                _unitOfWork.Commit();
                _logger.LogInformation("ImportAppointments UPDATED AppointmentId={Id} ZohoId={ZohoId}", existing.Id, crm.Id);
                return "UPDATED";
            }
        }

        /// <inheritdoc />
        public async Task<bool> PushAppointmentByIdAsync(int appointmentId)
        {
            try
            {
                var appointment = await _appointmentRepository.GetAllAsNoTracking()
                    .Include(a => a.Patient).ThenInclude(p => p.User)
                    .Include(a => a.Doctor)
                    .Include(a => a.DoctorWorkingDayTime)
                        .ThenInclude(t => t.DoctorWorkingDay)
                            .ThenInclude(d => d.HealthEntityDoctor)
                                .ThenInclude(he => he.HealthEntity)
                    .FirstOrDefaultAsync(a => a.Id == appointmentId);

                if (appointment == null)
                {
                    _logger.LogWarning("PushAppointmentByIdAsync — appointment {Id} not found", appointmentId);
                    return false;
                }

                // Determine status
                string status;
                if (appointment.IsCancel)         status = StatusCancel;
                else if (appointment.IsCompleted == true) status = StatusComplete;
                else                               status = StatusUpcoming;

                var dto = MapToDto(appointment, status);
                using var client = await GetAuthenticatedHttpClientAsync();

                var results = await PushBatchAsync(client, new List<ZohoPatientBookingPushDto> { dto });
                var result  = results.FirstOrDefault();

                if (result?.Success == true && !string.IsNullOrWhiteSpace(result.ZohoId))
                {
                    var local = await _appointmentRepository.GetAll().FirstOrDefaultAsync(a => a.Id == appointmentId);
                    if (local != null && local.ZohoId != result.ZohoId)
                    {
                        local.ZohoId = result.ZohoId;
                        _unitOfWork.Commit();
                    }
                    _logger.LogInformation("PushAppointmentByIdAsync — pushed AppointmentId={Id} ZohoId={ZId}", appointmentId, result.ZohoId);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PushAppointmentByIdAsync failed for AppointmentId={Id}", appointmentId);
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<string> CreateAppointmentFromZohoAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return "SKIPPED";

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                const string fields = "id,Code,Name,Booking_Status,Appointment_Date,Fees,Cancel_Reason," +
                                      "Is_Completed,Is_Cancelled,Patient,Doctor,Clinic,Schedule,Appointment_Slot1";

                using var client = await GetAuthenticatedHttpClientAsync();
                var crm = await FetchBookingByZohoIdAsync(client, zohoId, fields, options);
                if (crm == null)
                {
                    _logger.LogInformation("CreateAppointmentFromZoho — no CRM record for ZohoId={ZohoId}", zohoId);
                    return "SKIPPED";
                }

                // Check if already exists
                PatientAppointment existing = null;
                if (!string.IsNullOrWhiteSpace(crm.Code))
                    existing = await _appointmentRepository.Where(a => a.Code == crm.Code).FirstOrDefaultAsync();
                if (existing == null && !string.IsNullOrWhiteSpace(crm.Id))
                    existing = await _appointmentRepository.Where(a => a.ZohoId == crm.Id).FirstOrDefaultAsync();

                if (existing != null)
                {
                    // UPDATE existing appointment
                    existing.ZohoId                = crm.Id;
                    existing.Code                  = !string.IsNullOrWhiteSpace(crm.Code) ? crm.Code : existing.Code;
                    existing.IsCancel              = crm.BookingStatus == StatusCancel;
                    existing.IsCompleted           = crm.BookingStatus == StatusComplete ? true : (bool?)null;
                    existing.CancelReason          = crm.CancelReason ?? existing.CancelReason;
                    existing.AppointmentSlot       = crm.AppointmentSlot1 ?? existing.AppointmentSlot;
                    if (crm.Fees.HasValue && crm.Fees > 0) existing.Fees = crm.Fees.Value;

                    // Resolve lookups for update too
                    if (!string.IsNullOrWhiteSpace(crm.PatientLookupId))
                    {
                        var patient = await _patientRepository.Where(p => p.ZohoId == crm.PatientLookupId).FirstOrDefaultAsync();
                        if (patient != null) existing.PatientId = patient.Id;
                    }
                    if (!string.IsNullOrWhiteSpace(crm.DoctorLookupId))
                    {
                        var doctor = await _doctorRepository.Where(d => d.ZohoId == crm.DoctorLookupId).FirstOrDefaultAsync();
                        if (doctor != null) existing.DoctorId = doctor.Id;
                    }
                    if (!string.IsNullOrWhiteSpace(crm.ScheduleLookupId))
                    {
                        var schedule = await _scheduleRepository.Where(s => s.ZohoScheduleId == crm.ScheduleLookupId).FirstOrDefaultAsync();
                        if (schedule != null) existing.DoctorWorkingDayTimeId = schedule.Id;
                    }

                    // Fetch Schedule DateFrom + Fees for update
                    if (!string.IsNullOrWhiteSpace(crm.ScheduleLookupId))
                    {
                        try
                        {
                            var schedUrl = BuildApiUrl($"CustomModule7/{crm.ScheduleLookupId}?fields=id,DateFrom,Fees");
                            var schedResp = await client.GetAsync(schedUrl);
                            if (schedResp.IsSuccessStatusCode)
                            {
                                var schedBody = await schedResp.Content.ReadAsStringAsync();
                                using var schedDoc = JsonDocument.Parse(schedBody);
                                if (schedDoc.RootElement.TryGetProperty("data", out var dataArrU))
                                {
                                    var first = dataArrU.EnumerateArray().FirstOrDefault();
                                    if (first.TryGetProperty("DateFrom", out var datePropU) &&
                                        DateTime.TryParse(datePropU.GetString(), out var datePart))
                                    {
                                        if (!string.IsNullOrWhiteSpace(crm.AppointmentSlot1) &&
                                            DateTime.TryParseExact(crm.AppointmentSlot1.Trim(),
                                                new[] { "hh:mm tt", "h:mm tt", "HH:mm", "H:mm" },
                                                System.Globalization.CultureInfo.InvariantCulture,
                                                System.Globalization.DateTimeStyles.None,
                                                out var timePart))
                                            existing.AppointmentDate = datePart.Date + timePart.TimeOfDay;
                                        else
                                            existing.AppointmentDate = datePart.Date;
                                    }
                                    if (first.TryGetProperty("Fees", out var feesPropU) &&
                                        feesPropU.ValueKind != JsonValueKind.Null &&
                                        decimal.TryParse(feesPropU.GetRawText(), out var schedFees) &&
                                        schedFees > 0)
                                        existing.Fees = schedFees;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning(ex, "Could not fetch Schedule for update ZohoId={ZohoId}", crm.ScheduleLookupId);
                        }
                    }

                    _unitOfWork.Commit();
                    _logger.LogInformation("CreateAppointmentFromZoho UPDATED AppointmentId={Id} ZohoId={ZohoId}", existing.Id, crm.Id);
                    return "UPDATED";
                }

                // ── Resolve lookups ───────────────────────────────────────────

                // Patient
                int patientId = 0;
                if (!string.IsNullOrWhiteSpace(crm.PatientLookupId))
                {
                    var patient = await _patientRepository
                        .Where(p => p.ZohoId == crm.PatientLookupId)
                        .FirstOrDefaultAsync();
                    if (patient != null) patientId = patient.Id;
                }

                // Doctor
                int? doctorId = null;
                if (!string.IsNullOrWhiteSpace(crm.DoctorLookupId))
                {
                    var doctor = await _doctorRepository
                        .Where(d => d.ZohoId == crm.DoctorLookupId)
                        .FirstOrDefaultAsync();
                    if (doctor != null) doctorId = doctor.Id;
                }

                // Schedule → DoctorWorkingDayTime
                int? scheduleId = null;
                if (!string.IsNullOrWhiteSpace(crm.ScheduleLookupId))
                {
                    var schedule = await _scheduleRepository
                        .Where(s => s.ZohoScheduleId == crm.ScheduleLookupId)
                        .FirstOrDefaultAsync();
                    if (schedule != null) scheduleId = schedule.Id;
                }

                // ── Parse AppointmentDate ─────────────────────────────────────
                // Use Schedule's DateFrom as the date part, Appointment_Slot1 as the time part
                DateTime appointmentDate = DateTime.Now;
                decimal scheduleFees_result = 0;

                // Try to get DateFrom from the Schedule record in Zoho
                if (!string.IsNullOrWhiteSpace(crm.ScheduleLookupId))
                {
                    try
                    {
                        var schedUrl = BuildApiUrl($"CustomModule7/{crm.ScheduleLookupId}?fields=id,DateFrom,Fees");
                        var schedResp = await client.GetAsync(schedUrl);
                        if (schedResp.IsSuccessStatusCode)
                        {
                            var schedBody = await schedResp.Content.ReadAsStringAsync();
                            using var schedDoc = JsonDocument.Parse(schedBody);
                            if (schedDoc.RootElement.TryGetProperty("data", out var dataArr))
                            {
                                var first = dataArr.EnumerateArray().FirstOrDefault();
                                if (first.TryGetProperty("DateFrom", out var dateProp) &&
                                    DateTime.TryParse(dateProp.GetString(), out var datePart))
                                {
                                    if (!string.IsNullOrWhiteSpace(crm.AppointmentSlot1) &&
                                        DateTime.TryParseExact(crm.AppointmentSlot1.Trim(),
                                            new[] { "hh:mm tt", "h:mm tt", "HH:mm", "H:mm" },
                                            System.Globalization.CultureInfo.InvariantCulture,
                                            System.Globalization.DateTimeStyles.None,
                                            out var timePart))
                                    {
                                        appointmentDate = datePart.Date + timePart.TimeOfDay;
                                    }
                                    else
                                    {
                                        appointmentDate = datePart.Date;
                                    }
                                }

                                // Get Fees from Schedule
                                if (first.TryGetProperty("Fees", out var feesProp) &&
                                    feesProp.ValueKind != JsonValueKind.Null &&
                                    decimal.TryParse(feesProp.GetRawText(), out var scheduleFees))
                                {
                                    scheduleFees_result = scheduleFees;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Could not fetch Schedule DateFrom for ZohoId={ZohoId}", crm.ScheduleLookupId);
                    }
                }

                // Fallback: try parsing existing Appointment_Date field from the booking
                if (appointmentDate == DateTime.Now && !string.IsNullOrWhiteSpace(crm.AppointmentDate))
                    DateTime.TryParse(crm.AppointmentDate, out appointmentDate);

                // ── Create new appointment ────────────────────────────────────
                var appt = new PatientAppointment
                {
                    ZohoId                 = crm.Id,
                    Code                   = !string.IsNullOrWhiteSpace(crm.Code) ? crm.Code
                                             : "APPT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant(),
                    PatientId              = patientId,
                    DoctorId               = doctorId,
                    DoctorWorkingDayTimeId = scheduleId,
                    AppointmentDate        = appointmentDate,
                    Fees                   = scheduleFees_result > 0 ? scheduleFees_result : (crm.Fees ?? 0),
                    IsCancel               = crm.BookingStatus == StatusCancel,
                    IsCompleted            = crm.BookingStatus == StatusComplete ? true : (bool?)null,
                    CancelReason           = crm.CancelReason,
                    AppointmentSlot        = crm.AppointmentSlot1,
                    CreatedDate            = DateTime.UtcNow.AddHours(3),
                };
                await _appointmentRepository.AddAsync(appt);
                _unitOfWork.Commit();
                _logger.LogInformation("CreateAppointmentFromZoho CREATED AppointmentId={Id} ZohoId={ZohoId} Code={Code}",
                    appt.Id, crm.Id, appt.Code);
                return "CREATED";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateAppointmentFromZohoAsync ZohoId={ZohoId}", zohoId);
                return "FAILED";
            }
        }

        /// <inheritdoc />
        public async Task<string> UpsertAppointmentFromZohoByIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return "SKIPPED";

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var fields  = "id,Code,Name,Booking_Status,Appointment_Date,Fees,Cancel_Reason,Is_Completed,Is_Cancelled,Patient,Doctor,Clinic,Schedule,Appointment_Slot1";

                using var client = await GetAuthenticatedHttpClientAsync();
                var crm = await FetchBookingByZohoIdAsync(client, zohoId, fields, options);
                if (crm == null)
                {
                    _logger.LogInformation("UpsertAppointmentFromZohoById — no CRM record for ZohoId={ZohoId}", zohoId);
                    return "SKIPPED";
                }

                return await UpsertOneAppointmentAsync(crm);
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                _logger.LogError(ex, "Error in UpsertAppointmentFromZohoByIdAsync ZohoId={ZohoId}", zohoId);
                return "FAILED";
            }
        }

        // ═══════════════════════════════════════════════════════════
        // HTTP / Token helpers  (same pattern as ZohoPatientService)
        // ═══════════════════════════════════════════════════════════

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromMinutes(3);
            var token = await GetAccessTokenAsync();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Zoho-oauthtoken", token);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            return client;
        }

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho:ApiBaseUrl is not configured");

            var baseUrl = _zohoSettings.ApiBaseUrl.Trim();
            if (!baseUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !baseUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                baseUrl = "https://" + baseUrl.TrimStart('/');

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseUri))
                throw new InvalidOperationException($"Invalid Zoho:ApiBaseUrl: '{_zohoSettings.ApiBaseUrl}'");

            if (Uri.TryCreate(endpoint, UriKind.Absolute, out var abs))
                return abs.ToString();

            if (!Uri.TryCreate(baseUri, endpoint.TrimStart('/'), out var full))
                throw new InvalidOperationException($"Cannot build URL for endpoint '{endpoint}'");

            return full.ToString();
        }

        private async Task<string> GetAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.GetAccessTokenAsync();

            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                return _accessToken;

            await _tokenLock.WaitAsync();
            try
            {
                if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                    return _accessToken;

                var authUrl = GetEffectiveAuthUrl();
                var hc = _httpClientFactory.CreateClient();
                hc.Timeout = TimeSpan.FromSeconds(30);

                var resp = await hc.PostAsync(authUrl, new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    { "grant_type",    "refresh_token" },
                    { "client_id",     _zohoSettings.ClientId },
                    { "client_secret", _zohoSettings.ClientSecret },
                    { "refresh_token", _zohoSettings.RefreshToken }
                }));

                var body = await resp.Content.ReadAsStringAsync();
                if (!resp.IsSuccessStatusCode)
                    throw new ApplicationException($"Zoho token refresh failed: {resp.StatusCode} — {body}");

                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("access_token", out var tokenProp))
                    throw new ApplicationException($"No access_token in Zoho response: {body}");

                _accessToken = tokenProp.GetString();
                var expiresIn = doc.RootElement.TryGetProperty("expires_in", out var ei)
                    ? ei.GetInt32() : 3600;
                _tokenExpiryTime = DateTime.UtcNow.AddSeconds(expiresIn - 60);

                return _accessToken;
            }
            finally
            {
                _tokenLock.Release();
            }
        }

        private string GetEffectiveAuthUrl()
        {
            if (!string.IsNullOrWhiteSpace(_zohoSettings?.AuthUrl))
                return _zohoSettings.AuthUrl.Trim();

            if (!string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl) &&
                Uri.TryCreate(_zohoSettings.ApiBaseUrl, UriKind.Absolute, out var apiUri))
            {
                var host = apiUri.Host;
                var authDomain = host.Replace("www.", "accounts.").Replace("crm.", "accounts.");
                return $"https://{authDomain}/oauth/v2/token";
            }

            return "https://accounts.zoho.com/oauth/v2/token";
        }

        // ─── Private Zoho response models ────────────────────────────────────

        private class ZohoApiResponse<T>
        {
            [JsonPropertyName("data")]
            public List<T> Data { get; set; }

            [JsonPropertyName("info")]
            public ZohoPageInfo Info { get; set; }
        }

        private class ZohoPageInfo
        {
            [JsonPropertyName("more_records")]
            public bool MoreRecords { get; set; }

            [JsonPropertyName("next_page_token")]
            public string NextPageToken { get; set; }
        }
    }
}
