using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Enums;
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
using System.Threading.Tasks;

namespace SalamTech.BLL.Services
{
    public class ZohoChangeLogService : IZohoChangeLogService
    {
        private readonly ILogger<ZohoChangeLogService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;
        private readonly IRepository<ChangeLog> _changeLogRepository;
        private readonly IRepository<ChangeLog_Details> _changeLogDetailsRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IZohoTokenService _zohoTokenService;

        private const string ChangeLogModuleEndpoint = "CustomModule14";
        private const string UpsertAction = "/upsert";

        public ZohoChangeLogService(
            ILogger<ZohoChangeLogService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IRepository<ChangeLog> changeLogRepository,
            IRepository<ChangeLog_Details> changeLogDetailsRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IUnitOfWork unitOfWork,
            IZohoTokenService zohoTokenService)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _changeLogRepository = changeLogRepository;
            _changeLogDetailsRepository = changeLogDetailsRepository;
            _doctorRepository = doctorRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _unitOfWork = unitOfWork;
            _zohoTokenService = zohoTokenService;
        }

        public async Task<ZohoChangeLogPushResultDto> PushChangeLogByDoctorIdAsync(int doctorId, int statusId = 0)
        {
            var logs = await _changeLogRepository.GetAllAsNoTracking()
                .Where(c => c.ForignKeyMain == doctorId && c.ChangeStatus == statusId)
                .ToListAsync();

            return await PushLogsAsync(logs);
        }

        public async Task<bool> PushChangeLogByIdAsync(int changeLogId)
        {
            var log = await _changeLogRepository.GetAllAsNoTracking()
                .FirstOrDefaultAsync(c => c.id == changeLogId);

            if (log == null) return false;

            var result = await PushLogsAsync(new List<ChangeLog> { log });
            return result.Pushed > 0;
        }

        public async Task<ZohoChangeLogPushResultDto> PushPendingChangeLogsAsync(int skip = 0, int take = 50)
        {
            var logs = await _changeLogRepository.GetAllAsNoTracking()
                .Where(c => c.ChangeStatus == 0)
                .OrderBy(c => c.id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return await PushLogsAsync(logs);
        }

        public async Task<ZohoChangeLogPushResultDto> PushAllChangeLogsAsync(int skip = 0, int take = 50)
        {
            var logs = await _changeLogRepository.GetAllAsNoTracking()
                .OrderBy(c => c.id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return await PushLogsAsync(logs);
        }

        private async Task<ZohoChangeLogPushResultDto> PushLogsAsync(List<ChangeLog> logs)
        {
            var result = new ZohoChangeLogPushResultDto { Total = logs.Count };

            if (!logs.Any()) return result;

            // For Clinic/Gallery/Schedule entities: ForignKeyMain = DoctorId directly
            // For old records where ForignKeyMain is null and entity is Clinic: fallback via HealthEntityDoctor
            var clinicEntityTypes = new[]
            {
                (int)EnumChange.Clinic,
                (int)EnumChange.HealthEntityGallery,
                (int)EnumChange.Scheduele
            };

            // Build a map: ClinicId -> DoctorId for logs where ForignKeyMain is null and entity is Clinic-type
            var nullDoctorClinicLogs = logs
                .Where(l => l.ForignKeyMain == null && clinicEntityTypes.Contains(l.TableEnumID) && l.TablePK > 0)
                .Select(l => l.TablePK)
                .Distinct()
                .ToList();

            var clinicToDoctorMap = new Dictionary<int, int>();
            if (nullDoctorClinicLogs.Any())
            {
                var relations = await _healthEntityDoctorRepository.GetAllAsNoTracking()
                    .Where(h => nullDoctorClinicLogs.Contains(h.HealthEntityId))
                    .Select(h => new { h.HealthEntityId, h.DoctorId })
                    .ToListAsync();

                foreach (var r in relations)
                    if (!clinicToDoctorMap.ContainsKey(r.HealthEntityId))
                        clinicToDoctorMap[r.HealthEntityId] = r.DoctorId;
            }

            // Collect all doctor IDs: from ForignKeyMain directly + resolved from Clinic
            var doctorIds = logs
                .Select(l =>
                {
                    if (l.ForignKeyMain.HasValue) return l.ForignKeyMain;
                    if (clinicEntityTypes.Contains(l.TableEnumID) && l.TablePK > 0 && clinicToDoctorMap.TryGetValue(l.TablePK, out var did))
                        return (int?)did;
                    return null;
                })
                .Where(id => id.HasValue)
                .Select(id => id.Value)
                .Distinct()
                .ToList();

            var doctors = await _doctorRepository.GetAllAsNoTracking()
                .Where(d => doctorIds.Contains(d.Id))
                .Select(d => new { d.Id, d.ZohoId, d.FullName, d.Code })
                .ToListAsync();

            var doctorZohoMap = doctors
                .Where(d => !string.IsNullOrWhiteSpace(d.ZohoId))
                .ToDictionary(d => d.Id, d => d.ZohoId);

            var doctorNameMap = doctors
                .ToDictionary(d => d.Id, d => d.FullName ?? d.Code ?? $"Doctor#{d.Id}");

            var changeLogIds = logs.Select(l => l.id).ToList();
            var allDetails = await _changeLogDetailsRepository.GetAllAsNoTracking()
                .Where(d => changeLogIds.Contains(d.ChangeID))
                .ToListAsync();

            var detailsByChangeId = allDetails
                .GroupBy(d => d.ChangeID)
                .ToDictionary(g => g.Key, g => g.ToList());

            var records = new List<ZohoChangeLogPushDto>();

            foreach (var log in logs)
            {
                int? doctorId = log.ForignKeyMain;
                if (!doctorId.HasValue && clinicEntityTypes.Contains(log.TableEnumID) && log.TablePK > 0
                    && clinicToDoctorMap.TryGetValue(log.TablePK, out var resolvedId))
                    doctorId = resolvedId;

                object doctorLookup = null;
                string doctorLabel  = $"Log#{log.id}";

                if (doctorId.HasValue)
                {
                    doctorZohoMap.TryGetValue(doctorId.Value, out var doctorZohoId);
                    doctorNameMap.TryGetValue(doctorId.Value, out var doctorName);

                    // If no local ZohoId, search CustomModule22 by Doctor Code
                    if (string.IsNullOrWhiteSpace(doctorZohoId))
                    {
                        var doctorCode = doctors.FirstOrDefault(d => d.Id == doctorId.Value)?.Code;
                        if (!string.IsNullOrWhiteSpace(doctorCode))
                        {
                            doctorZohoId = await SearchDoctorZohoIdByCodeAsync(doctorCode);
                            if (!string.IsNullOrWhiteSpace(doctorZohoId))
                                doctorZohoMap[doctorId.Value] = doctorZohoId;
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(doctorZohoId))
                        doctorLookup = new { id = doctorZohoId };

                    if (!string.IsNullOrWhiteSpace(doctorName))
                        doctorLabel = doctorName;
                }

                detailsByChangeId.TryGetValue(log.id, out var details);
                var summary = BuildChangesSummary(details);

                var detailRows = BuildChangeDetailRows(details);

                records.Add(new ZohoChangeLogPushDto
                {
                    Name       = $"{doctorLabel.Replace("*", " ")} - {MapEntityType(log.TableEnumID)} - {log.ChangeDate:yyyy-MM-dd}",
                    Doctor     = doctorLookup,
                    ChangeDate = log.ChangeDate.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                    ChangeType = MapChangeType(log.ChangeTypeID),
                    EntityType = MapEntityType(log.TableEnumID),
                    ChangeStatus   = MapChangeStatus(log.ChangeStatus),
                    IsCritical     = log.IsCritical == 1,
                    IsSeen         = log.IsSeen == true,
                    ChangeLogId    = log.id,
                    ChangesSummary = summary,
                    ChangeDetails  = detailRows.Count > 0 ? detailRows : null
                });
            }

            if (!records.Any())
                return result;

            // Zoho API accepts max 100 records per request
            const int batchSize = 100;
            for (int i = 0; i < records.Count; i += batchSize)
            {
                var batch = records.Skip(i).Take(batchSize).ToList();
                try
                {
                    var pushed = await PushBatchToZohoAsync(batch);
                    result.Pushed += pushed;
                    result.Failed += batch.Count - pushed;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error pushing ChangeLog batch to Zoho (offset {Offset})", i);
                    result.Failed += batch.Count;
                    result.Errors.Add(ex.Message);
                }
            }

            return result;
        }

        private async Task<int> PushBatchToZohoAsync(List<ZohoChangeLogPushDto> records)
        {
            using var client = await GetAuthenticatedHttpClientAsync();

            var requestData = new Dictionary<string, object>
            {
                ["data"] = records,
                ["duplicate_check_fields"] = new[] { "Change_Log_ID" }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(requestData),
                Encoding.UTF8,
                "application/json");

            var url = BuildApiUrl(ChangeLogModuleEndpoint + UpsertAction);
            var response = await client.PostAsync(url, content);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to push ChangeLog batch to Zoho. Status: {StatusCode}, Error: {Error}",
                    response.StatusCode, responseContent);
                throw new ApplicationException($"Zoho Error: {responseContent}");
            }

            return CountSuccessfulUpserts(responseContent, records.Count);
        }

        private static int CountSuccessfulUpserts(string responseContent, int batchCount)
        {
            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                {
                    return dataArray.EnumerateArray()
                        .Count(item => item.TryGetProperty("status", out var s) &&
                                       s.GetString()?.Equals("success", StringComparison.OrdinalIgnoreCase) == true);
                }
            }
            catch { }
            return batchCount;
        }

        private async Task<string> SearchDoctorZohoIdByCodeAsync(string doctorCode)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var criteria = $"(Code:equals:{doctorCode})";
                var url = BuildApiUrl($"CustomModule22/search?criteria={Uri.EscapeDataString(criteria)}&fields=id");
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return null;

                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array)
                {
                    var first = data.EnumerateArray().FirstOrDefault();
                    if (first.ValueKind != JsonValueKind.Undefined && first.TryGetProperty("id", out var idProp))
                        return idProp.GetString();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to search Doctor in Zoho by Code={Code}", doctorCode);
            }
            return null;
        }

        private static List<ZohoChangeDetailRowDto> BuildChangeDetailRows(List<ChangeLog_Details> details)
        {
            if (details == null || details.Count == 0) return new List<ZohoChangeDetailRowDto>();

            return details.Select(d => new ZohoChangeDetailRowDto
            {
                FieldName = d.FieldName,
                OldValue  = d.OldValueName ?? d.OldValue,
                NewValue  = d.NewValueName ?? d.NewValue,
                Action    = MapDetailStatus(d.status)
            }).ToList();
        }

        private static string BuildChangesSummary(List<ChangeLog_Details> details)
        {
            if (details == null || !details.Any()) return null;

            var lines = details.Select(d =>
            {
                var oldVal = d.OldValueName ?? d.OldValue;
                var newVal = d.NewValueName ?? d.NewValue;
                return $"{d.FieldName}: {oldVal} → {newVal}";
            });

            return string.Join("\n", lines);
        }

        private static string MapChangeType(int changeTypeId) => changeTypeId switch
        {
            (int)ChangeType.Insert => "Insert",
            (int)ChangeType.Update => "Update",
            (int)ChangeType.Delete => "Delete",
            _ => changeTypeId.ToString()
        };

        private static string MapEntityType(int tableEnumId) => tableEnumId switch
        {
            (int)EnumChange.Doctor => "Doctor",
            (int)EnumChange.Clinic => "Clinic",
            (int)EnumChange.Scheduele => "Schedule",
            (int)EnumChange.DoctorSubSpecialist => "DoctorSubSpecialist",
            (int)EnumChange.HealthEntityPhone => "HealthEntityPhone",
            (int)EnumChange.DoctorCertificate => "DoctorCertificate",
            (int)EnumChange.HealthEntityGallery => "ClinicGallery",
            (int)EnumChange.DoctorDocuments => "DoctorDocuments",
            (int)EnumChange.CancelAppointment => "CancelAppointment",
            (int)EnumChange.Vacation => "Vacation",
            (int)EnumChange.User => "User",
            (int)EnumChange.ClinicVideo => "ClinicVideo",
            (int)EnumChange.DoctorVideo => "DoctorVideo",
            _ => tableEnumId.ToString()
        };

        private static string MapDetailStatus(int status) => status switch
        {
            0 => "Pending",
            1 => "Approved",
            2 => "Rejected",
            _ => "Pending"
        };

        private static string MapChangeStatus(int? status) => status switch
        {
            0 => "New",
            1 => "Approve",
            2 => "Reject",
            _ => "New"
        };

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var token = await _zohoTokenService.GetAccessTokenAsync();
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", token);
            return client;
        }

        public async Task<UpdateChangeLogActionsResultDto> UpdateActionsFromZohoAsync(UpdateChangeLogActionsDto dto)
        {
            var result = new UpdateChangeLogActionsResultDto();

            if (dto?.ChangeDetails == null || dto.ChangeDetails.Count == 0)
                return result;

            var details = await _changeLogDetailsRepository.GetAll()
                .Where(d => d.ChangeID == dto.ChangeLogId)
                .ToListAsync();

            foreach (var row in dto.ChangeDetails)
            {
                if (string.IsNullOrWhiteSpace(row.Action) || row.Action == "-None-") continue;

                var detail = details.FirstOrDefault(d =>
                    string.Equals(d.FieldName, row.FieldName, StringComparison.OrdinalIgnoreCase));

                if (detail == null)
                {
                    result.NotFound++;
                    result.Errors.Add($"Field '{row.FieldName}' not found in ChangeLog #{dto.ChangeLogId}");
                    continue;
                }

                detail.status = row.Action?.ToLower() switch
                {
                    "approve" => 1,
                    "reject"  => 2,
                    _         => detail.status
                };

                result.Updated++;
            }

            if (result.Updated > 0)
                _unitOfWork.Commit();

            return result;
        }

        public async Task<UpdateChangeLogActionsResultDto> UpdateActionsFromZohoByZohoIdAsync(string zohoId)
        {
            var result = new UpdateChangeLogActionsResultDto();

            if (string.IsNullOrWhiteSpace(zohoId))
            {
                result.Errors.Add("zohoId is required");
                return result;
                return result;
                return result;
                return result;
            }

            try
            {
                // Fetch the Notification record from Zoho CustomModule14
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"{ChangeLogModuleEndpoint}/{zohoId}");
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    result.Errors.Add($"Zoho returned {(int)response.StatusCode}: {body}");
                    return result;
                }

                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) ||
                    dataArray.ValueKind != JsonValueKind.Array ||
                    dataArray.GetArrayLength() == 0)
                {
                    result.Errors.Add($"No record found in Zoho for ZohoId={zohoId}");
                    return result;
                }

                var record = dataArray.EnumerateArray().First();

                // Read Change_Log_ID
                if (!record.TryGetProperty("Change_Log_ID", out var changeLogIdProp) ||
                    !changeLogIdProp.TryGetInt32(out var changeLogId) || changeLogId <= 0)
                {
                    result.Errors.Add("Change_Log_ID not found or invalid in Zoho record");
                    return result;
                }

                // Read Change_Details subform rows
                if (!record.TryGetProperty("Change_Details", out var detailsArray) ||
                    detailsArray.ValueKind != JsonValueKind.Array)
                {
                    result.Errors.Add("Change_Details subform not found in Zoho record");
                    return result;
                }

                var dto = new UpdateChangeLogActionsDto
                {
                    ChangeLogId = changeLogId,
                    ChangeDetails = detailsArray.EnumerateArray()
                        .Select(row => new UpdateChangeDetailActionDto
                        {
                            FieldName = row.TryGetProperty("Field_Name", out var fn) ? fn.GetString() : null,
                            Action    = row.TryGetProperty("Action",     out var ac) ? ac.GetString() : null
                        })
                        .Where(r => !string.IsNullOrWhiteSpace(r.FieldName) &&
                                    !string.IsNullOrWhiteSpace(r.Action) &&
                                    r.Action != "-None-")
                        .ToList()
                };

                return await UpdateActionsFromZohoAsync(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Notification from Zoho ZohoId={ZohoId}", zohoId);
                result.Errors.Add(ex.Message);
                return result;
            }
        }

        public async Task<string> RefreshAccessTokenAsync()
        {
            return await _zohoTokenService.ForceRefreshAsync();
        }

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrEmpty(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho API base URL is not configured");

            return $"{_zohoSettings.ApiBaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
        }

    }
}
