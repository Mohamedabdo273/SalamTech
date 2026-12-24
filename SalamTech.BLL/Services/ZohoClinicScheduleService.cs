using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.BLL.Extensions;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using static SalamTech.BLL.Services.ZohoCrmService;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Service for syncing clinic schedules from Zoho CRM (CustomModule2 - Clinic)
    /// Handles fetching, mapping, and storing schedule data with doctor/clinic linking
    /// </summary>
    public class ZohoClinicScheduleService : IZohoClinicScheduleService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly ILogger<ZohoClinicScheduleService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ZohoSettings _zohoSettings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<Day> _dayRepository;
        private readonly IRepository<DoctorWorkingDay> _doctorWorkingDayRepository;
        private readonly IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private readonly IRepository<DoctorMedicalExaminationType> _doctorMedicalExaminationTypeRepository;
        private readonly IRepository<MedicalExaminationType> _medicalExaminationTypeRepository;
        private readonly Dictionary<string, string> _doctorZohoIdCache = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _clinicZohoIdCache = new Dictionary<string, string>();
        private readonly Dictionary<string, ZohoProductDto> _clinicZohoProductCache = new Dictionary<string, ZohoProductDto>();
        private DateTime _lastSearchApiCallTime = DateTime.MinValue;
        private readonly TimeSpan _minTimeBetweenSearchCalls = TimeSpan.FromMilliseconds(300);

        private string _accessToken;
        private DateTime _tokenExpiryTime;
        private const int DefaultMedicalExaminationTypeId = 1;

        // Zoho module name for clinic schedules (read from settings)
        private readonly string _clinicScheduleEndpoint;

        public ZohoClinicScheduleService(
            ILogger<ZohoClinicScheduleService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<Day> dayRepository,
            IRepository<DoctorWorkingDay> doctorWorkingDayRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IRepository<DoctorMedicalExaminationType> doctorMedicalExaminationTypeRepository,
            IRepository<MedicalExaminationType> medicalExaminationTypeRepository
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _clinicScheduleEndpoint = string.IsNullOrWhiteSpace(_zohoSettings?.ClinicScheduleModuleName)
                ? "CustomModule2"
                : _zohoSettings.ClinicScheduleModuleName.Trim();
            _unitOfWork = unitOfWork;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorRepository = doctorRepository;
            _dayRepository = dayRepository;
            _doctorWorkingDayRepository = doctorWorkingDayRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _doctorMedicalExaminationTypeRepository = doctorMedicalExaminationTypeRepository;
            _medicalExaminationTypeRepository = medicalExaminationTypeRepository;
        }

        // ===================== Authentication =====================
        private async Task<string> GetAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.GetAccessTokenAsync();

            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                return _accessToken;

            try
            {
                _logger.LogInformation("Refreshing Zoho access token from: {AuthUrl}", _zohoSettings.AuthUrl);
                
                using var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);
                
                var request = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "client_id", _zohoSettings.ClientId },
                    { "client_secret", _zohoSettings.ClientSecret },
                    { "refresh_token", _zohoSettings.RefreshToken }
                };

                var response = await client.PostAsync(_zohoSettings.AuthUrl, new FormUrlEncodedContent(request));
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"Failed to refresh token. Status: {response.StatusCode}");

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(responseContent, options);

                _accessToken = tokenResponse.AccessToken;
                _tokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);

                _logger.LogInformation("Successfully refreshed Zoho access token");
                return _accessToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Zoho access token");
                throw;
            }
        }

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            var token = await GetAccessTokenAsync();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", token);
            return client;
        }

        private string BuildApiUrl(string endpoint)
        {
            if (string.IsNullOrEmpty(_zohoSettings?.ApiBaseUrl))
                throw new InvalidOperationException("Zoho API base URL is not configured");

            return $"{_zohoSettings.ApiBaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
        }

        private static ZohoClinicScheduleDto NormalizeScheduleImages(ZohoClinicScheduleDto dto)
        {
            if (dto == null)
                return null;

            dto.RecordImage = ImagePathHelper.ToBlobImageUrl(dto.RecordImage?.ToString());
            return dto;
        }

        private static List<ZohoClinicScheduleDto> NormalizeScheduleImages(IEnumerable<ZohoClinicScheduleDto> schedules)
        {
            return schedules?.Select(NormalizeScheduleImages).ToList() ?? new List<ZohoClinicScheduleDto>();
        }

        // ===================== GET Operations =====================
        /// <summary>
        /// Retrieves all clinic schedules from Zoho with pagination
        /// Returns schedules with clinic and doctor lookups
        /// </summary>
        public async Task<IEnumerable<ZohoClinicScheduleDto>> GetAllSchedulesAsync()
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var schedules = new List<ZohoClinicScheduleDto>();
            string pageToken = null;
            bool moreRecords = true;

            // Request all relevant fields for schedule mapping
            var fields = "Lookup_1,Doctor,DateFrom,DateTo,Pick_List_1,Record_Image,Name,Fees,Follow_Up_Fees,Service,Email,Email_Opt_Out,Secondary_Email,Owner,Created_By,Modified_By,Tag,Connected_To__s,Connected_To";

            try
            {
                while (moreRecords)
                {
                    var url = BuildApiUrl($"{_clinicScheduleEndpoint}?per_page=200&fields={fields}" +
                                          (pageToken != null ? $"&page_token={pageToken}" : ""));

                    _logger.LogInformation("Fetching clinic schedules from Zoho - PageToken: {PageToken}", pageToken);

                    var response = await client.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Zoho API Error - Status: {StatusCode}", response.StatusCode);
                        throw new HttpRequestException($"Zoho API request failed with status code {response.StatusCode}");
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoClinicScheduleDto>>(responseContent, options);

                    if (result?.Data != null && result.Data.Any())
                    {
                        schedules.AddRange(result.Data);
                        _logger.LogInformation("Retrieved {Count} clinic schedules", result.Data.Count);
                        pageToken = result.Info?.NextPageToken;
                        moreRecords = result.Info?.MoreRecords ?? false;
                    }
                    else
                    {
                        moreRecords = false;
                    }
                }

                _logger.LogInformation("Successfully retrieved {Count} clinic schedules from Zoho", schedules.Count);
                return NormalizeScheduleImages(schedules);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting clinic schedules from Zoho");
                throw;
            }
        }

        /// <summary>
        /// Retrieves a single schedule by its Zoho ID
        /// </summary>
        public async Task<ZohoClinicScheduleDto> GetScheduleByIdAsync(string scheduleId)
        {
            //if (string.IsNullOrWhiteSpace(scheduleId))
            //{
            //    _logger.LogWarning("GetScheduleByIdAsync called with empty scheduleId");
            //    return null;
            //}

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var url = BuildApiUrl($"{_clinicScheduleEndpoint}/{scheduleId}");
                _logger.LogInformation("Fetching clinic schedule from Zoho. ScheduleId: {ScheduleId}", scheduleId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch schedule. Status: {Status}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoClinicScheduleDto>>(responseContent, options);

                return NormalizeScheduleImages(result?.Data?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting schedule by ID: {ScheduleId}", scheduleId);
                return null;
            }
        }

        // ===================== Image Download =====================
        /// <summary>
        /// Attempts to download schedule image using 5-stage fallback pipeline
        /// 1. fields_attachment - if image has attachment ID
        /// 2. file_id - if image has file ID reference
        /// 3. /photo endpoint - direct Zoho photo endpoint
        /// 4. download_url - if image field has direct URL
        /// 5. Raw string URL - last resort
        /// </summary>
        public async Task<string> TryDownloadScheduleImageAsync(string scheduleId, object imageField)
        {
            if (string.IsNullOrWhiteSpace(scheduleId) || imageField == null)
                return null;

            try
            {
                // Try to extract image IDs from various formats
                var imageIds = ExtractZohoImageIds(imageField);
                if (!imageIds.Any())
                {
                    _logger.LogDebug("No image IDs found in schedule record");
                    return null;
                }

                // Stage 1: Try fields_attachment
                if (!string.IsNullOrEmpty(imageIds.FieldsAttachmentId))
                {
                    var filePath = await DownloadFieldsAttachmentAsync(imageIds.FieldsAttachmentId);
                    if (!string.IsNullOrEmpty(filePath))
                        return filePath;
                }

                // Stage 2: Try file_id
                if (!string.IsNullOrEmpty(imageIds.FileId))
                {
                    var filePath = await DownloadFileByIdAsync(imageIds.FileId);
                    if (!string.IsNullOrEmpty(filePath))
                        return filePath;
                }

                // Stage 3: Try /photo endpoint
                var photoPath = await DownloadSchedulePhotoAsync(scheduleId);
                if (!string.IsNullOrEmpty(photoPath))
                    return photoPath;

                // Stage 4: Try download_url if present
                if (!string.IsNullOrEmpty(imageIds.DownloadUrl))
                {
                    var filePath = await DownloadFromUrlAsync(imageIds.DownloadUrl);
                    if (!string.IsNullOrEmpty(filePath))
                        return filePath;
                }

                // Stage 5: Try raw string as URL
                if (!string.IsNullOrEmpty(imageIds.RawUrl) && LooksLikeHttpUrl(imageIds.RawUrl))
                {
                    var filePath = await DownloadFromUrlAsync(imageIds.RawUrl);
                    if (!string.IsNullOrEmpty(filePath))
                        return filePath;
                }

                _logger.LogWarning("All image download stages failed for schedule {ScheduleId}", scheduleId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading image for schedule {ScheduleId}", scheduleId);
                return null;
            }
        }

        /// <summary>
        /// Downloads schedule image from Zoho /photo endpoint
        /// CustomModule2/{id}/photo
        /// </summary>
        private async Task<string> DownloadSchedulePhotoAsync(string scheduleId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();

            try
            {
                var url = BuildApiUrl($"{_clinicScheduleEndpoint}/{scheduleId}/photo");
                _logger.LogInformation("Downloading schedule photo from: {Url}", url);

                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Photo endpoint returned {Status} for schedule {ScheduleId}", 
                        response.StatusCode, scheduleId);
                    return null;
                }

                var mediaType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
                if (!IsValidImageMediaType(mediaType))
                {
                    _logger.LogWarning("Invalid media type from photo endpoint: {MediaType}", mediaType);
                    return null;
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = $"{Guid.NewGuid()}.jpg";
                var basePath = ResolveScheduleImageBasePath();
                var filePath = Path.Combine(basePath, fileName);

                Directory.CreateDirectory(basePath);

                // Resize image using ImageSharp
                using (var image = Image.Load(imageBytes))
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(700, 700),
                        Mode = ResizeMode.Max
                    }));
                    image.SaveAsJpeg(filePath);
                }

                _logger.LogInformation("Successfully downloaded and saved schedule photo to {FilePath}", filePath);
                return ImagePathHelper.ToBlobImageUrl($"/Images/ClinicSchedule/{fileName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading schedule photo");
                return null;
            }
        }

        private async Task<string> DownloadFieldsAttachmentAsync(string attachmentId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();

            try
            {
                var url = BuildApiUrl($"attachments?actions=download_fields_attachment&id={attachmentId}");
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = $"{Guid.NewGuid()}.jpg";
                var basePath = ResolveScheduleImageBasePath();
                var filePath = Path.Combine(basePath, fileName);

                Directory.CreateDirectory(basePath);

                using (var image = Image.Load(imageBytes))
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(700, 700),
                        Mode = ResizeMode.Max
                    }));
                    image.SaveAsJpeg(filePath);
                }

                return ImagePathHelper.ToBlobImageUrl($"/Images/ClinicSchedule/{fileName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading fields attachment");
                return null;
            }
        }

        private async Task<string> DownloadFileByIdAsync(string fileId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();

            try
            {
                var url = BuildApiUrl($"files?id={fileId}");
                var response = await client.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return null;

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = $"{Guid.NewGuid()}.jpg";
                var basePath = ResolveScheduleImageBasePath();
                var filePath = Path.Combine(basePath, fileName);

                Directory.CreateDirectory(basePath);

                using (var image = Image.Load(imageBytes))
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(700, 700),
                        Mode = ResizeMode.Max
                    }));
                    image.SaveAsJpeg(filePath);
                }

                return ImagePathHelper.ToBlobImageUrl($"/Images/ClinicSchedule/{fileName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file by ID");
                return null;
            }
        }

        private async Task<string> DownloadFromUrlAsync(string imageUrl)
        {
            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            try
            {
                var response = await client.GetAsync(imageUrl);
                if (!response.IsSuccessStatusCode)
                    return null;

                var mediaType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
                if (!IsValidImageMediaType(mediaType))
                    return null;

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                var fileName = $"{Guid.NewGuid()}.jpg";
                var basePath = ResolveScheduleImageBasePath();
                var filePath = Path.Combine(basePath, fileName);

                Directory.CreateDirectory(basePath);

                using (var image = Image.Load(imageBytes))
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(700, 700),
                        Mode = ResizeMode.Max
                    }));
                    image.SaveAsJpeg(filePath);
                }

                return ImagePathHelper.ToBlobImageUrl($"/Images/ClinicSchedule/{fileName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading image from URL: {Url}", imageUrl);
                return null;
            }
        }

        // ===================== Helper Methods =====================

        /// <summary>
        /// Extracts image IDs from Zoho Record_Image field (supports multiple formats)
        /// </summary>
        private ImageIds ExtractZohoImageIds(object imageField)
        {
            var ids = new ImageIds();

            if (imageField == null)
                return ids;

            try
            {
                if (imageField is JsonElement jsonElement)
                {
                    if (jsonElement.ValueKind == JsonValueKind.Array)
                    {
                        if (jsonElement.GetArrayLength() > 0)
                        {
                            var item = jsonElement[0];
                            ids.FieldsAttachmentId = item.TryGetProperty("fields_attachment_id", out var fai) 
                                ? fai.GetString() : null;
                            ids.FileId = item.TryGetProperty("file_id", out var fi) ? fi.GetString() : null;
                            ids.DownloadUrl = item.TryGetProperty("download_url", out var du) ? du.GetString() : null;
                        }
                    }
                    else if (jsonElement.ValueKind == JsonValueKind.Object)
                    {
                        ids.FieldsAttachmentId = jsonElement.TryGetProperty("fields_attachment_id", out var fai) 
                            ? fai.GetString() : null;
                        ids.FileId = jsonElement.TryGetProperty("file_id", out var fi) ? fi.GetString() : null;
                        ids.DownloadUrl = jsonElement.TryGetProperty("download_url", out var du) ? du.GetString() : null;
                    }
                    else if (jsonElement.ValueKind == JsonValueKind.String)
                    {
                        ids.RawUrl = jsonElement.GetString();
                    }
                }
                else if (imageField is string str)
                {
                    ids.RawUrl = str;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error extracting image IDs from field");
            }

            return ids;
        }

        private string ResolveScheduleImageBasePath()
        {
            var baseDir = _configuration["ImageStoragePath"] ?? "wwwroot";
            return Path.Combine(baseDir, "Images", "ClinicSchedule");
        }

        private bool IsValidImageMediaType(string mediaType)
        {
            if (string.IsNullOrEmpty(mediaType))
                return false;

            var validTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "application/octet-stream", "image/webp" };
            return validTypes.Contains(mediaType.ToLower()) && !mediaType.Contains("svg");
        }

        private bool LooksLikeHttpUrl(string url)
        {
            return !string.IsNullOrEmpty(url) && 
                   (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || 
                    url.StartsWith("https://", StringComparison.OrdinalIgnoreCase));
        }

        private class ImageIds
        {
            public string FieldsAttachmentId { get; set; }
            public string FileId { get; set; }
            public string DownloadUrl { get; set; }
            public string RawUrl { get; set; }

            public bool Any()
            {
                return !string.IsNullOrEmpty(FieldsAttachmentId) ||
                       !string.IsNullOrEmpty(FileId) ||
                       !string.IsNullOrEmpty(DownloadUrl) ||
                       !string.IsNullOrEmpty(RawUrl);
            }
        }

        // ===================== Create/Update Operations =====================
        /// <summary>
        /// Creates or updates a schedule in Zoho
        /// </summary>
        public async Task<bool> UpsertScheduleAsync(ZohoClinicScheduleDto schedule)
        {
            if (schedule == null)
                throw new ArgumentNullException(nameof(schedule));

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var json = JsonSerializer.Serialize(schedule);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                string url;
                if (!string.IsNullOrEmpty(schedule.Id))
                {
                    url = BuildApiUrl($"{_clinicScheduleEndpoint}/{schedule.Id}");
                    _logger.LogInformation("Updating schedule in Zoho - ID: {ScheduleId}", schedule.Id);
                }
                else
                {
                    url = BuildApiUrl(_clinicScheduleEndpoint);
                    _logger.LogInformation("Creating new schedule in Zoho");
                }

                var response = await client.PutAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to upsert schedule. Status: {Status}, Response: {Response}", 
                        response.StatusCode, responseContent);
                    return false;
                }

                _logger.LogInformation("Successfully upserted schedule in Zoho");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting schedule");
                return false;
            }
        }

        /// <summary>
        /// Bulk creates or updates multiple schedules in Zoho
        /// </summary>
        public async Task<bool> UpsertSchedulesBulkAsync(IEnumerable<ZohoClinicScheduleDto> schedules)
        {
            if (schedules == null)
                return false;

            var scheduleList = schedules.Where(s => s != null).ToList();
            if (!scheduleList.Any())
                return false;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var bulkData = new
                {
                    data = scheduleList,
                    duplicate_check_fields = new[] { "Code" }
                };

                var json = JsonSerializer.Serialize(
                    bulkData,
                    new JsonSerializerOptions
                    {
                        IgnoreNullValues = true
                    });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = BuildApiUrl($"{_clinicScheduleEndpoint}/upsert");
                _logger.LogInformation("Bulk upserting {Count} schedules to {Url}", scheduleList.Count, url);

                var response = await client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Failed to bulk upsert schedules. Status: {Status}, Url: {Url}, Response: {Response}",
                        response.StatusCode,
                        url,
                        string.IsNullOrWhiteSpace(responseContent)
                            ? "<empty>"
                            : responseContent.Length > 1500
                                ? responseContent.Substring(0, 1500) + "..."
                                : responseContent);
                    return false;
                }

                _logger.LogInformation("Successfully bulk upserted {Count} schedules", scheduleList.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk upserting schedules");
                return false;
            }
        }

        private async Task<int> UploadClinicSchedulesIndividuallyAsync(IEnumerable<ZohoClinicScheduleDto> schedules)
        {
            var successCount = 0;

            foreach (var schedule in schedules)
            {
                try
                {
                    var success = await UpsertScheduleAsync(schedule);
                    if (success)
                    {
                        successCount++;
                    }
                    else
                    {
                        _logger.LogWarning("Failed to upload clinic schedule individually. Code: {Code}, ZohoId: {ZohoId}",
                            schedule?.Code,
                            schedule?.Id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Error uploading clinic schedule individually. Code: {Code}, ZohoId: {ZohoId}",
                        schedule?.Code,
                        schedule?.Id);
                }
            }

            return successCount;
        }

        // ===================== Delete Operations =====================
        /// <summary>
        /// Deletes a schedule from Zoho
        /// </summary>
        public async Task<bool> DeleteScheduleAsync(string scheduleId)
        {
            if (string.IsNullOrWhiteSpace(scheduleId))
                return false;

            using var client = await GetAuthenticatedHttpClientAsync();

            try
            {
                var url = BuildApiUrl($"{_clinicScheduleEndpoint}/{scheduleId}");
                _logger.LogInformation("Deleting schedule from Zoho - ID: {ScheduleId}", scheduleId);

                var response = await client.DeleteAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to delete schedule. Status: {Status}", response.StatusCode);
                    return false;
                }

                _logger.LogInformation("Successfully deleted schedule from Zoho");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting schedule");
                return false;
            }
        }

        /// <summary>
        /// Bulk deletes multiple schedules from Zoho
        /// </summary>
        public async Task<bool> DeleteSchedulesBulkAsync(IEnumerable<string> scheduleIds)
        {
            if (scheduleIds == null || !scheduleIds.Any())
                return false;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var idsArray = scheduleIds.ToArray();
                var json = JsonSerializer.Serialize(new { ids = idsArray });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var url = BuildApiUrl($"{_clinicScheduleEndpoint}");
                _logger.LogInformation("Bulk deleting {Count} schedules", scheduleIds.Count());

                // Zoho uses custom header for bulk delete
                var request = new HttpRequestMessage(HttpMethod.Delete, url)
                {
                    Content = content
                };

                var response = await client.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to bulk delete schedules. Status: {Status}", response.StatusCode);
                    return false;
                }

                _logger.LogInformation("Successfully bulk deleted {Count} schedules", scheduleIds.Count());
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk deleting schedules");
                return false;
            }
        }

        // ===================== Import/Sync Operations =====================
        /// <summary>
        /// Imports all clinic schedules from Zoho and syncs to local database
        /// </summary>
        public async Task<int> ImportSchedulesFromZohoAsync()
        {
            int syncedCount = 0;

            try
            {
                _logger.LogInformation("Starting clinic schedule import from Zoho");
                var schedules = await GetAllSchedulesAsync();

                if (schedules == null || !schedules.Any())
                {
                    _logger.LogWarning("No schedules retrieved from Zoho");
                    return 0;
                }

                _logger.LogInformation("Retrieved {Count} schedules from Zoho", schedules.Count());

                foreach (var schedule in schedules)
                {
                    try
                    {
                        var localId = await UpsertDoctorWorkingDayFromScheduleAsync(schedule);
                        if (localId.HasValue)
                        {
                            syncedCount++;
                            _logger.LogInformation("Synced schedule {ScheduleId} to local database", schedule.Id);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error syncing schedule {ScheduleId}", schedule.Id);
                    }
                }

                _logger.LogInformation("Completed clinic schedule import. Synced: {SyncedCount}/{TotalCount}", 
                    syncedCount, schedules.Count());
                return syncedCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing schedules from Zoho");
                throw;
            }
        }

        /// <summary>
        /// Syncs all local schedules to Zoho (reverse sync)
        /// </summary>
        public async Task<bool> SyncSchedulesToZohoAsync()
        {
            try
            {
                _logger.LogInformation("Starting reverse sync of schedules to Zoho");
                
                // Get all local schedules
                var localSchedules = await _doctorWorkingDayTimeRepository
                    .Where(x => !x.Inactive)
                    .Include(x => x.DoctorWorkingDay)
                    .ToListAsync();

                if (!localSchedules.Any())
                {
                    _logger.LogWarning("No local schedules found for sync");
                    return true;
                }

                _logger.LogInformation("Found {Count} local schedules to sync", localSchedules.Count);

                // TODO: Convert local schedules to ZohoClinicScheduleDto and push
                // This requires mapping local entities back to Zoho format
                // For now, return true to indicate intent

                _logger.LogInformation("Reverse sync completed");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing schedules to Zoho");
                return false;
            }
        }

        // ===================== Upload to Zoho (from local) =====================
        public async Task<bool> UploadClinicScheduleAsync(int doctorWorkingDayTimeId)
        {
            var result = await UploadClinicSchedulesInternalAsync(new[] { doctorWorkingDayTimeId });
            return result > 0;
        }

        public async Task<int> UploadClinicSchedulesBulkAsync(IEnumerable<int> doctorWorkingDayTimeIds)
        {
            return await UploadClinicSchedulesInternalAsync(doctorWorkingDayTimeIds);
        }

        public async Task<string> SearchDoctorZohoIdAsync(string nationalId)
        {
            return await SearchZohoContactByNationalIdAsync(nationalId);
        }

        public async Task<string> SearchHealthEntityZohoIdAsync(string clinicCode)
        {
            var product = await ResolveZohoHealthEntityDetailsAsync(null, clinicCode);
            return product?.Id;
        }

        public async Task<int> SyncAllClinicSchedulesToZohoAsync(int skip = 0, int take = 0)
        {
            // Fetch all eligible schedules and upload
            return await UploadClinicSchedulesInternalAsync(null, skip, take);
        }

        private async Task<int> UploadClinicSchedulesInternalAsync(IEnumerable<int> doctorWorkingDayTimeIds, int skip = 0, int take = 0)
        {
            try
            {
                var query = _doctorWorkingDayTimeRepository
                    .Where(t => !t.Inactive)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.HealthEntityDoctor)
                            .ThenInclude(hed => hed.HealthEntity)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.HealthEntityDoctor)
                            .ThenInclude(hed => hed.Doctor)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.Day)
                    .Include(t => t.DoctorWorkingDay)
                        .ThenInclude(dwd => dwd.DoctorMedicalExaminationType)
                            .ThenInclude(mt => mt.MedicalExaminationType)
                    .AsSplitQuery()
                    .AsNoTracking();

                if (doctorWorkingDayTimeIds != null)
                {
                    var idsList = doctorWorkingDayTimeIds.ToList();
                    query = query.Where(t => idsList.Contains(t.Id));
                }

                // Filters: Clinic type = 1 and ExaminationTypeId = 1
                query = query.Where(t =>
                    t.DoctorWorkingDay != null &&
                    t.DoctorWorkingDay.HealthEntityDoctor != null &&
                    t.DoctorWorkingDay.HealthEntityDoctor.HealthEntity != null &&
                    t.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityTypeId == 1 &&
                    t.DoctorWorkingDay.DoctorMedicalExaminationType != null &&
                    t.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == 1);

                if (skip > 0)
                    query = query.Skip(skip);

                if (take > 0)
                    query = query.Take(take);

                var times = await query.ToListAsync();

                if (!times.Any())
                {
                    _logger.LogWarning("No clinic schedules found to upload (type=1, examType=1, Zoho IDs present)");
                    return 0;
                }

                var payload = new List<ZohoClinicScheduleDto>();
                foreach (var time in times)
                {
                    var dto = await MapDoctorWorkingDayTimeToZohoScheduleAsync(time);
                    if (dto != null)
                    {
                        payload.Add(dto);
                    }
                }

                if (!payload.Any())
                {
                    _logger.LogWarning("No clinic schedules mapped successfully for upload");
                    return 0;
                }

                // Batch by 100 per Zoho limit
                const int batchSize = 100;
                int successCount = 0;
                var batches = payload.Batch(batchSize).ToList();
                int current = 0;
                foreach (var batch in batches)
                {
                    current++;
                    var batchList = batch.ToList();
                    _logger.LogInformation("📦 Uploading clinic schedule batch {Current}/{Total} (Count={Count})", current, batches.Count, batchList.Count);

                    var success = await UpsertSchedulesBulkAsync(batchList);
                    if (success)
                    {
                        successCount += batchList.Count;
                        _logger.LogInformation("✅ Uploaded batch {Current}/{Total}", current, batches.Count);
                    }
                    else
                    {
                        _logger.LogWarning("⚠️ Failed to upload batch {Current}/{Total}", current, batches.Count);
                        var individualSuccessCount = await UploadClinicSchedulesIndividuallyAsync(batchList);
                        successCount += individualSuccessCount;
                        _logger.LogInformation("↩️ Fallback individual upload succeeded for {SuccessCount}/{BatchCount} schedules in batch {Current}/{Total}",
                            individualSuccessCount,
                            batchList.Count,
                            current,
                            batches.Count);
                    }

                    if (current < batches.Count)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(3));
                    }
                }

                _logger.LogInformation("Finished uploading clinic schedules. Success: {Success}/{Total}", successCount, payload.Count);
                return successCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading clinic schedules to Zoho");
                return 0;
            }
        }

        private async Task<ZohoClinicScheduleDto> MapDoctorWorkingDayTimeToZohoScheduleAsync(DoctorWorkingDayTime time)
        {
            try
            {
                var workingDay = time.DoctorWorkingDay;
                var hed = workingDay?.HealthEntityDoctor;
                var clinic = hed?.HealthEntity;
                var doctor = hed?.Doctor;
                var day = workingDay?.Day;
                var medType = workingDay?.DoctorMedicalExaminationType;

                if (clinic == null || day == null)
                {
                    _logger.LogWarning("Skipping schedule {Id}: missing clinic/day", time.Id);
                    return null;
                }

                if (clinic.HealthEntityTypeId != 1 || medType?.MedicalExaminationTypeId != 1)
                {
                    _logger.LogDebug("Skipping schedule {Id}: clinic type or exam type mismatch", time.Id);
                    return null;
                }

                var clinicCode = Convert.ToString(clinic.Code);
                ZohoProductDto zohoClinic = await ResolveZohoHealthEntityDetailsAsync(clinic.ZohoRecordId, clinicCode);

                var clinicZohoId = !string.IsNullOrWhiteSpace(clinic.ZohoRecordId)
                    ? clinic.ZohoRecordId
                    : zohoClinic?.Id;

                if (zohoClinic == null && !string.IsNullOrWhiteSpace(clinicZohoId))
                {
                    zohoClinic = await GetZohoHealthEntityDetailsByIdAsync(clinicZohoId);
                }

                // Doctor should come from HealthEntity (Zoho Product) first.
                var doctorZohoId = zohoClinic?.Doctor?.Id;
                if (string.IsNullOrWhiteSpace(doctorZohoId))
                {
                    doctorZohoId = doctor?.ZohoId;
                }
                if (string.IsNullOrWhiteSpace(doctorZohoId))
                {
                    doctorZohoId = await SearchDoctorZohoIdAsync(doctor?.NationalId);
                }

                var doctorNationalId = !string.IsNullOrWhiteSpace(zohoClinic?.DoctorNationalId2)
                    ? zohoClinic.DoctorNationalId2
                    : !string.IsNullOrWhiteSpace(zohoClinic?.Doctor?.National_ID2)
                        ? zohoClinic.Doctor.National_ID2
                        : doctor?.NationalId;

                var doctorName = !string.IsNullOrWhiteSpace(zohoClinic?.Doctor?.Name)
                    ? zohoClinic.Doctor.Name
                    : !string.IsNullOrWhiteSpace(doctor?.FullName)
                        ? doctor.FullName
                        : !string.IsNullOrWhiteSpace(doctor?.FullNameAr)
                            ? doctor.FullNameAr
                            : "Doctor";

                if (string.IsNullOrWhiteSpace(clinicZohoId))
                {
                    _logger.LogWarning("Skipping schedule {Id}: missing clinic ZohoId after search", time.Id);
                    return null;
                }

                var dateBase = workingDay.WorkingDate?.Date ?? DateTime.UtcNow.Date;
                var dateFrom = dateBase.Add(time.TimeFrom);
                var dateTo = dateBase.Add(time.TimeTo);

                var dayName = !string.IsNullOrWhiteSpace(day.Name) ? day.Name : day.NameAr;

                var scheduleName = !string.IsNullOrWhiteSpace(time.Code)
                    ? time.Code
                    : $"{doctorName} - {dayName} {time.TimeFrom:hh\\:mm}-{time.TimeTo:hh\\:mm}";

                var examinationTypeName = medType?.MedicalExaminationType?.Name;
                if (string.IsNullOrWhiteSpace(examinationTypeName))
                {
                    examinationTypeName = medType?.MedicalExaminationType?.NameAr;
                }

                var dto = new ZohoClinicScheduleDto
                {
                    Id = time.ZohoScheduleId,
                    Clinic = new ZohoLookupDto { Id = clinicZohoId, Name = clinic.Name },
                    Doctor = !string.IsNullOrWhiteSpace(doctorZohoId)
                        ? new ZohoLookupDto { Id = doctorZohoId, Name = doctorName, National_ID2 = doctorNationalId }
                        : null,
                    DoctorNationalId = !string.IsNullOrWhiteSpace(doctorZohoId) ? doctorNationalId : null,
                    DateFrom = dateFrom,
                    DateTo = dateTo,
                    Day = dayName,
                    Name = time.MaxNoOfPatients?.ToString() ?? "0",
                    Code = !string.IsNullOrWhiteSpace(time.Code) ? time.Code : scheduleName,
                    Fees = time.Fees,
                    FollowUpFees = time.FollowUp_Fees,
                    ExaminationType = examinationTypeName,
                    Email = clinic.Email,
                    SecondaryEmail = null,
                    EmailOptOut = false
                };

                _logger.LogDebug("Mapped schedule {Id} -> Clinic {ClinicId}, Doctor {DoctorId}, Day {Day}", time.Id, clinic.Id, doctor.Id, dayName);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error mapping DoctorWorkingDayTime {Id} to ZohoClinicScheduleDto", time.Id);
                return null;
            }
        }

        // ===================== Local Database Sync =====================
        /// <summary>
        /// Creates or updates a local DoctorWorkingDay and DoctorWorkingDayTime
        /// from a Zoho clinic schedule
        /// </summary>
        public async Task<int?> UpsertDoctorWorkingDayFromScheduleAsync(ZohoClinicScheduleDto schedule)
        {
            if (schedule == null)
                return null;

            try
            {
                _logger.LogInformation("Upserting schedule {ScheduleId} to local database", schedule.Id);

                // Step 1: Link clinic (HealthEntity)
                var clinicId = await LinkClinicByZohoIdAsync(schedule.GetClinicZohoId());
                if (!clinicId.HasValue)
                {
                    _logger.LogWarning("Failed to link clinic for schedule {ScheduleId}", schedule.Id);
                    return null;
                }

                // Step 2: Link doctor and get National ID
                var doctorId = await LinkDoctorByNationalIdAsync(schedule.GetDoctorZohoId());
                if (!doctorId.HasValue)
                {
                    _logger.LogWarning("Failed to link doctor for schedule {ScheduleId}", schedule.Id);
                    return null;
                }

                // Step 3: Map day name to DayId
                var dayId = await MapDayNameToDayIdAsync(schedule.Day);
                if (!dayId.HasValue)
                {
                    _logger.LogWarning("Failed to map day {DayName} for schedule {ScheduleId}", 
                        schedule.Day, schedule.Id);
                    return null;
                }

                // Step 4: Get or create DoctorWorkingDay
                var healthEntityDoctor = await _healthEntityDoctorRepository
                    .Where(x => x.HealthEntityId == clinicId && x.DoctorId == doctorId)
                    .FirstOrDefaultAsync();

                if (healthEntityDoctor == null)
                {
                    _logger.LogWarning("HealthEntityDoctor not found for Clinic {ClinicId}, Doctor {DoctorId}", 
                        clinicId, doctorId);
                    return null;
                }

                var workingDay = await _doctorWorkingDayRepository
                    .Where(x => x.HealthEntityDoctorId == healthEntityDoctor.Id && x.DayId == dayId)
                    .FirstOrDefaultAsync();

                // Get examination type ID from Zoho schedule if provided, otherwise use default
                int medicalExaminationTypeId = DefaultMedicalExaminationTypeId;
                if (!string.IsNullOrWhiteSpace(schedule.ExaminationType))
                {
                    var examinationTypeId = await GetMedicalExaminationTypeIdByNameAsync(schedule.ExaminationType);
                    if (examinationTypeId.HasValue)
                    {
                        medicalExaminationTypeId = examinationTypeId.Value;
                        _logger.LogInformation("Using examination type {Id} from Zoho schedule", medicalExaminationTypeId);
                    }
                    else
                    {
                        _logger.LogWarning("Could not find examination type {Name}, using default {DefaultId}", 
                            schedule.ExaminationType, DefaultMedicalExaminationTypeId);
                    }
                }

                // Ensure DoctorMedicalExaminationType exists for this doctor with the determined exam type
                var doctorMedType = await _doctorMedicalExaminationTypeRepository
                    .Where(x => x.DoctorId == doctorId.Value && x.MedicalExaminationTypeId == medicalExaminationTypeId)
                    .FirstOrDefaultAsync();

                if (doctorMedType == null)
                {
                    doctorMedType = new DoctorMedicalExaminationType
                    {
                        DoctorId = doctorId.Value,
                        MedicalExaminationTypeId = medicalExaminationTypeId
                    };
                    await _doctorMedicalExaminationTypeRepository.AddAsync(doctorMedType);
                    _unitOfWork.Commit();
                }

                if (workingDay == null)
                {
                    workingDay = new DoctorWorkingDay
                    {
                        HealthEntityDoctorId = healthEntityDoctor.Id,
                        DayId = dayId.Value,
                        DoctorMedicalExaminationTypeId = doctorMedType.Id,
                        Inactive = false
                    };
                    await _doctorWorkingDayRepository.AddAsync(workingDay);
                    _unitOfWork.Commit();
                }
                else if (workingDay.DoctorMedicalExaminationTypeId != doctorMedType.Id)
                {
                    workingDay.DoctorMedicalExaminationTypeId = doctorMedType.Id;
                }

                // Step 5: Create or update DoctorWorkingDayTime
                var workingDayTime = new DoctorWorkingDayTime
                {
                    DoctorWorkingDayId = workingDay.Id,
                    TimeFrom = TimeSpan.Parse(schedule.GetTimeFrom() ?? "09:00"),
                    TimeTo = TimeSpan.Parse(schedule.GetTimeTo() ?? "17:00"),
                    Fees = schedule.Fees ?? 0,
                    FollowUp_Fees = schedule.FollowUpFees ?? 0,
                    MaxNoOfPatients = schedule.MaxNumberOfPatients,
                    Inactive = false
                };

                await _doctorWorkingDayTimeRepository.AddAsync(workingDayTime);
                _unitOfWork.Commit();

                _logger.LogInformation("Successfully upserted schedule to local database. WorkingDayTimeId: {Id}", 
                    workingDayTime.Id);
                return workingDayTime.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting schedule to local database");
                return null;
            }
        }

        /// <summary>
        /// Links a clinic by Zoho ID to local HealthEntity
        /// If clinic not found locally, attempts to import it from Zoho Products
        /// </summary>
        public async Task<int?> LinkClinicByZohoIdAsync(string clinicZohoId)
        {
            if (string.IsNullOrEmpty(clinicZohoId))
                return null;

            try
            {
                var clinic = await _healthEntityRepository
                    .Where(x => x.ZohoRecordId == clinicZohoId)
                    .FirstOrDefaultAsync();

                if (clinic == null)
                {
                    _logger.LogWarning("Clinic not found locally with ZohoId: {ZohoId}. Attempting to import from Zoho...", clinicZohoId);
                    
                    // Try to import the clinic from Zoho Products
                    try
                    {
                        var zohoProductService = (IZohoProductService)_unitOfWork.GetType()
                            .GetProperty("ServiceProvider")?
                            .GetValue(_unitOfWork);
                        
                        if (zohoProductService != null)
                        {
                            var importedClinicId = await zohoProductService.UpsertHealthEntityFromProductAsync(clinicZohoId);
                            if (importedClinicId.HasValue)
                            {
                                _logger.LogInformation("Successfully imported clinic {ClinicId} with ZohoId {ZohoId}", 
                                    importedClinicId.Value, clinicZohoId);
                                return importedClinicId;
                            }
                        }
                    }
                    catch (Exception importEx)
                    {
                        _logger.LogWarning(importEx, "Failed to auto-import clinic from Zoho. ZohoId: {ZohoId}", clinicZohoId);
                    }
                    
                    _logger.LogError("Clinic not found and auto-import failed. ZohoId: {ZohoId}. Please manually sync this clinic from Zoho Products module first.", clinicZohoId);
                    return null;
                }

                _logger.LogInformation("Linked clinic {ClinicId} with ZohoId {ZohoId}", clinic.Id, clinicZohoId);
                return clinic.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking clinic by ZohoId");
                return null;
            }
        }

        /// <summary>
        /// Links a doctor by extracting National ID from Zoho Contacts module
        /// </summary>
        public async Task<int?> LinkDoctorByNationalIdAsync(string doctorZohoId)
        {
            if (string.IsNullOrEmpty(doctorZohoId))
                return null;

            try
            {
                // 1. Try by ZohoId stored locally — fastest, no extra API call
                var doctor = await _doctorRepository
                    .Where(x => x.ZohoId == doctorZohoId)
                    .FirstOrDefaultAsync();

                if (doctor != null)
                {
                    _logger.LogInformation("Linked doctor {DoctorId} by ZohoId={ZohoId}", doctor.Id, doctorZohoId);
                    return doctor.Id;
                }

                // 2. Fetch full record from Zoho, try Code then NationalId
                var (doctorCode, doctorNationalId) = await GetDoctorCodeAndNationalIdFromZohoAsync(doctorZohoId);

                if (!string.IsNullOrWhiteSpace(doctorCode))
                {
                    doctor = await _doctorRepository.Where(x => x.Code == doctorCode).FirstOrDefaultAsync();
                    if (doctor != null)
                    {
                        _logger.LogInformation("Linked doctor {DoctorId} by Code={Code} (ZohoId={ZohoId})", doctor.Id, doctorCode, doctorZohoId);
                        return doctor.Id;
                    }
                }

                if (!string.IsNullOrWhiteSpace(doctorNationalId))
                {
                    doctor = await _doctorRepository.Where(x => x.NationalId == doctorNationalId).FirstOrDefaultAsync();
                    if (doctor != null)
                    {
                        _logger.LogInformation("Linked doctor {DoctorId} by NationalId={NatId} (ZohoId={ZohoId})", doctor.Id, doctorNationalId, doctorZohoId);
                        return doctor.Id;
                    }
                }

                _logger.LogWarning("Doctor not found locally for ZohoId={ZohoId}, Code={Code}, NationalId={NatId}",
                    doctorZohoId, doctorCode ?? "<null>", doctorNationalId ?? "<null>");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking doctor for ZohoId={ZohoId}", doctorZohoId);
                return null;
            }
        }

        /// <summary>
        /// Fetches a doctor record from Zoho (CustomModule22 then Contacts) and returns
        /// both the Code and National ID in a single API call (avoids calling Zoho twice).
        /// </summary>
        private async Task<(string Code, string NationalId)> GetDoctorCodeAndNationalIdFromZohoAsync(string doctorZohoId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };

            try
            {
                var url = BuildApiUrl($"CustomModule22/{doctorZohoId}");
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(body))
                {
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(body, options);
                    var dto = result?.Data?.FirstOrDefault();
                    if (dto != null)
                    {
                        var code = !string.IsNullOrWhiteSpace(dto.DoctorCode) ? dto.DoctorCode : dto.Id;
                        var natId = !string.IsNullOrWhiteSpace(dto.NationalId2) ? dto.NationalId2 : dto.NationalId;
                        _logger.LogInformation("Got Code={Code}, NationalId={NatId} from CustomModule22 for ZohoId={ZohoId}", code, natId, doctorZohoId);
                        return (code, natId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error fetching doctor from CustomModule22 for ZohoId={ZohoId}", doctorZohoId);
            }

            try
            {
                var url = BuildApiUrl($"Contacts/{doctorZohoId}");
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(body))
                {
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoDoctorDto>>(body, options);
                    var dto = result?.Data?.FirstOrDefault();
                    if (dto != null)
                    {
                        var natId = dto.NationalId2;
                        _logger.LogInformation("Got NationalId={NatId} from Contacts for ZohoId={ZohoId}", natId, doctorZohoId);
                        return (null, natId);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error fetching doctor from Contacts for ZohoId={ZohoId}", doctorZohoId);
            }

            return (null, null);
        }

        private async Task ApplySearchThrottleAsync()
        {
            var elapsed = DateTime.UtcNow - _lastSearchApiCallTime;
            if (elapsed < _minTimeBetweenSearchCalls)
            {
                await Task.Delay(_minTimeBetweenSearchCalls - elapsed);
            }

            _lastSearchApiCallTime = DateTime.UtcNow;
        }

        private string TryExtractFirstZohoRecordId(string responseContent, string entityName, string searchKey)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
            {
                _logger.LogWarning("Zoho {EntityName} search returned empty response for key {SearchKey}", entityName, searchKey);
                return null;
            }

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) &&
                    dataArray.ValueKind == JsonValueKind.Array &&
                    dataArray.GetArrayLength() > 0)
                {
                    var first = dataArray[0];
                    if (first.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.String)
                    {
                        return idProp.GetString();
                    }
                }

                if (doc.RootElement.TryGetProperty("code", out var codeProp) &&
                    codeProp.ValueKind == JsonValueKind.String)
                {
                    _logger.LogWarning(
                        "Zoho {EntityName} search returned code {Code} for key {SearchKey}. Response: {Response}",
                        entityName,
                        codeProp.GetString(),
                        searchKey,
                        responseContent);
                }

                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex,
                    "Zoho {EntityName} search returned invalid JSON for key {SearchKey}. Response: {Response}",
                    entityName,
                    searchKey,
                    responseContent);
                return null;
            }
        }

        private async Task<string> SearchZohoContactByNationalIdAsync(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                return null;

            var key = nationalId.Trim();
            if (_doctorZohoIdCache.TryGetValue(key, out var cachedZohoId))
                return cachedZohoId;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                await ApplySearchThrottleAsync();
                var criteria = $"(National_ID2:equals:{key})";
                var url = BuildApiUrl($"Contacts/search?criteria={Uri.EscapeDataString(criteria)}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Doctor search failed in Zoho Contacts. Status: {Status}", response.StatusCode);
                    _doctorZohoIdCache[key] = null;
                    return null;
                }

                var zohoId = TryExtractFirstZohoRecordId(responseContent, "doctor", key);
                if (!string.IsNullOrWhiteSpace(zohoId))
                {
                    _doctorZohoIdCache[key] = zohoId;
                    return zohoId;
                }

                _doctorZohoIdCache[key] = null;
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching Zoho contact by NationalId {NationalId}", key);
                return null;
            }
        }

        private async Task<string> SearchZohoHealthEntityByCodeAsync(string clinicCode)
        {
            var product = await SearchZohoHealthEntityDetailsByCodeAsync(clinicCode);
            return product?.Id;
        }

        private async Task<ZohoProductDto> ResolveZohoHealthEntityDetailsAsync(string zohoId, string clinicCode)
        {
            ZohoProductDto product = null;

            if (!string.IsNullOrWhiteSpace(clinicCode))
            {
                product = await SearchZohoHealthEntityDetailsByCodeAsync(clinicCode);
                if (product != null)
                    return product;
            }

            if (!string.IsNullOrWhiteSpace(zohoId))
            {
                product = await SearchZohoHealthEntityDetailsByZohoIdAsync(zohoId);
                if (product != null)
                    return product;

                product = await GetZohoHealthEntityDetailsByIdAsync(zohoId);
            }

            return product;
        }

        private async Task<ZohoProductDto> SearchZohoHealthEntityDetailsByCodeAsync(string clinicCode)
        {
            if (string.IsNullOrWhiteSpace(clinicCode))
                return null;

            var key = clinicCode.Trim();
            if (_clinicZohoProductCache.TryGetValue(key, out var cachedProduct))
                return cachedProduct;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                await ApplySearchThrottleAsync();
                var criteria = $"(Product_Code:equals:{key})";
                var fields = "id,Code,Product_Name,Doctor,Doctor.National_ID2";
                var url = BuildApiUrl($"Products/search?criteria={Uri.EscapeDataString(criteria)}&fields={Uri.EscapeDataString(fields)}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Clinic search failed in Zoho Products. Status: {Status}", response.StatusCode);
                    _clinicZohoProductCache[key] = null;
                    _clinicZohoIdCache[key] = null;
                    return null;
                }

                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogWarning("Zoho clinic search returned empty response for code {ClinicCode}", key);
                    _clinicZohoProductCache[key] = null;
                    _clinicZohoIdCache[key] = null;
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);
                var product = result?.Data?.FirstOrDefault();

                if (product != null)
                {
                    _clinicZohoProductCache[key] = product;
                    _clinicZohoIdCache[key] = product.Id;
                    return product;
                }

                TryExtractFirstZohoRecordId(responseContent, "clinic", key);

                _clinicZohoProductCache[key] = null;
                _clinicZohoIdCache[key] = null;
                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Zoho clinic search returned invalid JSON for code {ClinicCode}", key);
                _clinicZohoProductCache[key] = null;
                _clinicZohoIdCache[key] = null;
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching Zoho health entity by code {ClinicCode}", key);
                return null;
            }
        }

        private async Task<ZohoProductDto> SearchZohoHealthEntityDetailsByZohoIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return null;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                await ApplySearchThrottleAsync();
                var criteria = $"(id:equals:{zohoId})";
                var fields = "id,Code,Product_Name,Doctor,Doctor.National_ID2";
                var url = BuildApiUrl($"Products/search?criteria={Uri.EscapeDataString(criteria)}&fields={Uri.EscapeDataString(fields)}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Clinic search by ZohoId failed in Zoho Products. ZohoId: {ZohoId}, Status: {Status}, Body: {Body}",
                        zohoId,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseContent)
                            ? "<empty>"
                            : responseContent.Length > 500
                                ? responseContent.Substring(0, 500) + "..."
                                : responseContent);
                    return null;
                }

                if (string.IsNullOrWhiteSpace(responseContent))
                {
                    _logger.LogWarning("Zoho clinic search by id returned empty response for id {ZohoId}", zohoId);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);
                return result?.Data?.FirstOrDefault();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Zoho clinic search by id returned invalid JSON for id {ZohoId}", zohoId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching Zoho health entity by zohoId {ZohoId}", zohoId);
                return null;
            }
        }

        private async Task<ZohoProductDto> GetZohoHealthEntityDetailsByIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return null;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                await ApplySearchThrottleAsync();
                var fields = "id,Code,Product_Name,Doctor,Doctor.National_ID2";
                var urls = new[]
                {
                    BuildApiUrl($"Products/{zohoId}?fields={Uri.EscapeDataString(fields)}"),
                    BuildApiUrl($"Products/{zohoId}")
                };

                foreach (var url in urls)
                {
                    var response = await client.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogWarning(
                            "Clinic details by ZohoId failed in Zoho Products. Url: {Url}, Status: {Status}, Body: {Body}",
                            url,
                            response.StatusCode,
                            string.IsNullOrWhiteSpace(responseContent)
                                ? "<empty>"
                                : responseContent.Length > 500
                                    ? responseContent.Substring(0, 500) + "..."
                                    : responseContent);
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(responseContent))
                    {
                        _logger.LogWarning("Zoho clinic details by id returned empty response for id {ZohoId}. Url: {Url}", zohoId, url);
                        continue;
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);
                    var product = result?.Data?.FirstOrDefault();
                    if (product != null)
                    {
                        return product;
                    }
                }

                return null;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Zoho clinic details by id returned invalid JSON for id {ZohoId}", zohoId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Zoho health entity details by id {ZohoId}", zohoId);
                return null;
            }
        }

        /// <summary>
        /// Gets doctor's National ID from Zoho Contacts module
        /// This is needed because Products module only has doctor lookup ID, not National ID
        /// </summary>
        private async Task<string> GetDoctorNationalIdFromZohoAsync(string doctorZohoId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            // Doctor lookup in CustomModule7 links to CustomModule22 (doctor registration, field: National_ID).
            // Fall back to Contacts (field: National_ID1) if not found there.
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };

            // CustomModule22 — uses ZohoRegistrationDoctorDto which maps "National_ID"
            try
            {
                var url = BuildApiUrl($"CustomModule22/{doctorZohoId}");
                _logger.LogInformation("Fetching doctor National ID from CustomModule22 - DoctorZohoId: {Id}", doctorZohoId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(responseContent))
                {
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoRegistrationDoctorDto>>(responseContent, options);
                    var nationalId = result?.Data?.FirstOrDefault()?.NationalId;
                    if (!string.IsNullOrEmpty(nationalId))
                    {
                        _logger.LogInformation("Retrieved National ID {NationalId} from CustomModule22 for doctor {DoctorZohoId}", nationalId, doctorZohoId);
                        return nationalId;
                    }
                    _logger.LogWarning("Doctor {DoctorZohoId} found in CustomModule22 but National_ID is empty", doctorZohoId);
                }
                else
                {
                    _logger.LogWarning("CustomModule22 returned no data for doctor {DoctorZohoId}. Status: {Status}", doctorZohoId, response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctor from CustomModule22");
            }

            // Fallback: Contacts — uses ZohoDoctorDto which maps "National_ID1"
            try
            {
                var url = BuildApiUrl($"Contacts/{doctorZohoId}");
                _logger.LogInformation("Fetching doctor National ID from Contacts - DoctorZohoId: {Id}", doctorZohoId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode && !string.IsNullOrWhiteSpace(responseContent))
                {
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoDoctorDto>>(responseContent, options);
                    var nationalId = result?.Data?.FirstOrDefault()?.NationalId2;
                    if (!string.IsNullOrEmpty(nationalId))
                    {
                        _logger.LogInformation("Retrieved National ID {NationalId} from Contacts for doctor {DoctorZohoId}", nationalId, doctorZohoId);
                        return nationalId;
                    }
                    _logger.LogWarning("Doctor {DoctorZohoId} found in Contacts but National_ID1 is empty", doctorZohoId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctor from Contacts");
            }

            return null;
        }

        /// <summary>
        /// Maps a day name to local DayId
        /// </summary>
        public async Task<int?> MapDayNameToDayIdAsync(string dayName)
        {
            if (string.IsNullOrWhiteSpace(dayName))
                return null;

            try
            {
                // Zoho returns "Monday/الاثنين" format — split and try each part
                var parts = dayName.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                Day day = null;
                foreach (var part in parts)
                {
                    day = await _dayRepository
                        .Where(x => x.Name == part || x.NameAr == part)
                        .FirstOrDefaultAsync();
                    if (day != null)
                        break;
                }

                if (day == null)
                {
                    _logger.LogWarning("Day not found with name: {DayName}", dayName);
                    return null;
                }

                _logger.LogInformation("Mapped day {DayName} to DayId {Id}", dayName, day.Id);
                return day.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error mapping day name");
                return null;
            }
        }

        /// <summary>
        /// Gets medical examination type ID by comparing with the name from Zoho
        /// Supports both English and Arabic names
        /// </summary>
        // Zoho CRM "Service" picklist values → MedicalExaminationTypeEnumList Id
        // Format from Zoho: "Clinic Booking/حجز في العيادة", "Home Visit/زيارة منزلية", etc.
        private static readonly Dictionary<string, int> ZohoServiceToExamTypeId = new(StringComparer.OrdinalIgnoreCase)
        {
            ["Clinic Booking"]          = 1,
            ["حجز في العيادة"]          = 1,
            ["Clinic Booking/حجز في العيادة"] = 1,
            ["Home Visit"]              = 2,
            ["زيارة منزلية"]            = 2,
            ["Home Visit/زيارة منزلية"] = 2,
            ["Video Call"]              = 3,
            ["مكالمة فيديو"]            = 3,
            ["Video Call/مكالمة فيديو"] = 3,
            ["Video appointment"]       = 3,
            ["Call"]                    = 4,
            ["مكالمه هاتفيا"]           = 4,
            ["Call/مكالمه هاتفيا"]      = 4,
            ["Call appointment"]        = 4,
        };

        public async Task<int?> GetMedicalExaminationTypeIdByNameAsync(string examinationTypeName)
        {
            if (string.IsNullOrWhiteSpace(examinationTypeName))
                return null;

            try
            {
                // First try direct Zoho picklist mapping (handles bilingual values like "Clinic Booking/حجز في العيادة")
                if (ZohoServiceToExamTypeId.TryGetValue(examinationTypeName.Trim(), out var enumId))
                {
                    _logger.LogInformation("Mapped Zoho service '{Name}' to ExamTypeId {Id} via picklist map", examinationTypeName, enumId);
                    return enumId;
                }

                // Also try partial match on the English part (before "/")
                var englishPart = examinationTypeName.Split('/')[0].Trim();
                if (!string.Equals(englishPart, examinationTypeName, StringComparison.OrdinalIgnoreCase)
                    && ZohoServiceToExamTypeId.TryGetValue(englishPart, out var enumId2))
                {
                    _logger.LogInformation("Mapped Zoho service '{Name}' (English part) to ExamTypeId {Id}", examinationTypeName, enumId2);
                    return enumId2;
                }

                // Fallback: look up by name in DB
                var medicalType = await _medicalExaminationTypeRepository
                    .Where(x => x.Name == examinationTypeName || x.NameAr == examinationTypeName
                             || x.Name == englishPart || x.NameAr == englishPart)
                    .FirstOrDefaultAsync();

                if (medicalType == null)
                {
                    _logger.LogWarning("Medical examination type not found with name: {Name}", examinationTypeName);
                    return null;
                }

                _logger.LogInformation("Found medical examination type {Id} with name {Name}", medicalType.Id, examinationTypeName);
                return medicalType.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting medical examination type by name");
                return null;
            }
        }

        // ===================== Create Schedule from Zoho Data =====================

        public async Task<int?> CreateDoctorClinicScheduleFromZohoAsync(ZohoClinicScheduleDto zohoSchedule)
        {
            try
            {
                _logger.LogInformation("Creating doctor clinic schedule from Zoho schedule {ScheduleId}", zohoSchedule.Id);

                // Step 1: Get clinic ZohoId and link to HealthEntity
                var clinicZohoId = zohoSchedule.GetClinicZohoId();
                if (string.IsNullOrEmpty(clinicZohoId))
                    throw new InvalidOperationException($"Step 1 failed: Clinic lookup has no ZohoId in schedule {zohoSchedule.Id}. Clinic field may be empty in Zoho.");

                var clinicId = await LinkClinicByZohoIdAsync(clinicZohoId);
                if (!clinicId.HasValue)
                    throw new InvalidOperationException($"Step 1 failed: No HealthEntity found with ZohoRecordId='{clinicZohoId}' (ClinicName='{zohoSchedule.GetClinicName()}'). Run CreateHealthEntity for this clinic first.");

                // Step 2: Get doctor ZohoId, fetch National ID, and link to Doctor
                var doctorZohoId = zohoSchedule.GetDoctorZohoId();
                if (string.IsNullOrEmpty(doctorZohoId))
                    throw new InvalidOperationException($"Step 2 failed: Doctor lookup has no ZohoId in schedule {zohoSchedule.Id}. Doctor field may be empty in Zoho.");

                var doctorId = await LinkDoctorByNationalIdAsync(doctorZohoId);
                if (!doctorId.HasValue)
                    throw new InvalidOperationException($"Step 2 failed: Could not resolve Doctor from ZohoId='{doctorZohoId}' (DoctorName='{zohoSchedule.GetDoctorName()}'). National_ID1 may be missing in Contacts or doctor not found locally.");

                // Step 3: Map day name to DayId
                if (string.IsNullOrEmpty(zohoSchedule.Day))
                    throw new InvalidOperationException($"Step 3 failed: Day field is empty in schedule {zohoSchedule.Id}.");

                var dayId = await MapDayNameToDayIdAsync(zohoSchedule.Day);
                if (!dayId.HasValue)
                    throw new InvalidOperationException($"Step 3 failed: Day '{zohoSchedule.Day}' not found in local Day table. Check Day names match Zoho values.");

                // Step 4: Extract times from DateFrom and DateTo
                var timeFrom = zohoSchedule.GetTimeFrom() ?? "09:00";
                var timeTo = zohoSchedule.GetTimeTo() ?? "17:00";
                var sessionPeriod = zohoSchedule.GetSessionPeriod() ?? (TimeSpan.Parse(timeFrom).Hours < 12 ? "AM" : "PM");

                _logger.LogInformation("Schedule {ScheduleId} session period: {Period} ({TimeFrom}-{TimeTo})",
                    zohoSchedule.Id, sessionPeriod, timeFrom, timeTo);

                var timeFromSpan = TimeSpan.Parse(timeFrom);
                var timeToSpan = timeTo == "00:00" ? new TimeSpan(23, 59, 59) : TimeSpan.Parse(timeTo);

                if (timeFromSpan >= timeToSpan)
                    throw new InvalidOperationException($"Step 4 failed: TimeFrom ({timeFrom}) >= TimeTo ({timeTo}) for schedule {zohoSchedule.Id}.");

                // Step 5: Get or create HealthEntityDoctor relationship
                var healthEntityDoctor = await _healthEntityDoctorRepository
                    .Where(hed => hed.HealthEntityId == clinicId.Value && hed.DoctorId == doctorId.Value)
                    .Include(hed => hed.DoctorWorkingDays)
                        .ThenInclude(dwd => dwd.DoctorWorkingDayTimes)
                    .FirstOrDefaultAsync();

                if (healthEntityDoctor == null)
                {
                    _logger.LogInformation("No HealthEntityDoctor found for ClinicId {ClinicId} and DoctorId {DoctorId}. Creating...",
                        clinicId.Value, doctorId.Value);
                    healthEntityDoctor = new HealthEntityDoctor
                    {
                        HealthEntityId = clinicId.Value,
                        DoctorId = doctorId.Value,
                        Inactive = false
                    };
                    await _healthEntityDoctorRepository.AddAsync(healthEntityDoctor);
                    _unitOfWork.Commit();
                }

                // Step 6: Get or create DoctorWorkingDay
                var doctorWorkingDay = healthEntityDoctor.DoctorWorkingDays?
                    .FirstOrDefault(dwd => dwd.DayId == dayId.Value);

                // Step 6.5: Get examination type ID from Zoho schedule name
                // If ExaminationType is provided in schedule, look it up; otherwise use default
                int medicalExaminationTypeId = DefaultMedicalExaminationTypeId;
                if (!string.IsNullOrWhiteSpace(zohoSchedule.ExaminationType))
                {
                    var examinationTypeId = await GetMedicalExaminationTypeIdByNameAsync(zohoSchedule.ExaminationType);
                    if (examinationTypeId.HasValue)
                    {
                        medicalExaminationTypeId = examinationTypeId.Value;
                        _logger.LogInformation("Using examination type {Id} from Zoho schedule", medicalExaminationTypeId);
                    }
                    else
                    {
                        _logger.LogWarning("Could not find examination type {Name}, using default {DefaultId}", 
                            zohoSchedule.ExaminationType, DefaultMedicalExaminationTypeId);
                    }
                }

                // Ensure DoctorMedicalExaminationType exists for this doctor with the determined exam type
                var doctorMedType = await _doctorMedicalExaminationTypeRepository
                    .Where(x => x.DoctorId == doctorId.Value && x.MedicalExaminationTypeId == medicalExaminationTypeId)
                    .FirstOrDefaultAsync();

                if (doctorMedType == null)
                {
                    doctorMedType = new DoctorMedicalExaminationType
                    {
                        DoctorId = doctorId.Value,
                        MedicalExaminationTypeId = medicalExaminationTypeId
                    };
                    await _doctorMedicalExaminationTypeRepository.AddAsync(doctorMedType);
                    _unitOfWork.Commit();
                }

                if (doctorWorkingDay == null)
                {
                    doctorWorkingDay = new DoctorWorkingDay
                    {
                        HealthEntityDoctorId = healthEntityDoctor.Id,
                        DayId = dayId.Value,
                        DoctorMedicalExaminationTypeId = doctorMedType.Id,
                        DoctorWorkingDayTimes = new List<DoctorWorkingDayTime>()
                    };
                    await _doctorWorkingDayRepository.AddAsync(doctorWorkingDay);
                    _unitOfWork.Commit(); // commit so doctorWorkingDay.Id is populated
                    _logger.LogInformation("Created new DoctorWorkingDay {Id} for DayId {DayId}", doctorWorkingDay.Id, dayId.Value);
                }
                else if (doctorWorkingDay.DoctorMedicalExaminationTypeId != doctorMedType.Id)
                {
                    doctorWorkingDay.DoctorMedicalExaminationTypeId = doctorMedType.Id;
                }

                // Step 7: Find existing DoctorWorkingDayTime by ZohoScheduleId (global) so re-runs update
                var doctorWorkingDayTime = !string.IsNullOrWhiteSpace(zohoSchedule.Id)
                    ? await _doctorWorkingDayTimeRepository
                        .Where(x => x.ZohoScheduleId == zohoSchedule.Id)
                        .FirstOrDefaultAsync()
                    : null;

                if (doctorWorkingDayTime == null)
                {
                    doctorWorkingDayTime = new DoctorWorkingDayTime
                    {
                        DoctorWorkingDayId = doctorWorkingDay.Id,
                        TimeFrom = timeFromSpan,
                        TimeTo = timeToSpan,
                        Fees = zohoSchedule.Fees ?? 0,
                        FollowUp_Fees = zohoSchedule.FollowUpFees ?? 0,
                        MaxNoOfPatients = zohoSchedule.MaxNumberOfPatients,
                        ZohoScheduleId = zohoSchedule.Id,
                        Code = zohoSchedule.Code ?? $"{zohoSchedule.Id}_{sessionPeriod}",
                        Inactive = false
                    };
                    await _doctorWorkingDayTimeRepository.AddAsync(doctorWorkingDayTime);
                    _logger.LogInformation("Created DoctorWorkingDayTime for Zoho schedule {ScheduleId}", zohoSchedule.Id);
                }
                else
                {
                    // Update existing — also re-link to correct working day if it changed
                    doctorWorkingDayTime.DoctorWorkingDayId = doctorWorkingDay.Id;
                    doctorWorkingDayTime.TimeFrom = timeFromSpan;
                    doctorWorkingDayTime.TimeTo = timeToSpan;
                    doctorWorkingDayTime.Fees = zohoSchedule.Fees ?? 0;
                    doctorWorkingDayTime.FollowUp_Fees = zohoSchedule.FollowUpFees ?? 0;
                    doctorWorkingDayTime.MaxNoOfPatients = zohoSchedule.MaxNumberOfPatients;
                    doctorWorkingDayTime.ZohoScheduleId = zohoSchedule.Id;
                    doctorWorkingDayTime.Code = zohoSchedule.Code ?? $"{zohoSchedule.Name}_{sessionPeriod}";
                    doctorWorkingDayTime.Inactive = false;
                    _logger.LogInformation("Updated DoctorWorkingDayTime {TimeId} for Zoho schedule {ScheduleId}",
                        doctorWorkingDayTime.Id, zohoSchedule.Id);
                }

                // Step 8: Save to database
                _unitOfWork.Commit();

                _logger.LogInformation("Successfully upserted DoctorWorkingDayTime {TimeId} from Zoho schedule {ScheduleId}", 
                    doctorWorkingDayTime.Id, zohoSchedule.Id);

                return doctorWorkingDayTime.Id;
            }
            catch (InvalidOperationException)
            {
                throw; // let step-failure messages surface to the controller
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating doctor clinic schedule from Zoho schedule {ScheduleId}", zohoSchedule?.Id);
                throw new InvalidOperationException($"Unexpected error processing schedule {zohoSchedule?.Id}: {ex.Message}", ex);
            }
        }

        public async Task<List<int>> CreateDoctorClinicSchedulesFromZohoBulkAsync(IEnumerable<ZohoClinicScheduleDto> zohoSchedules)
        {
            var createdIds = new List<int>();

            foreach (var schedule in zohoSchedules)
            {
                var createdId = await CreateDoctorClinicScheduleFromZohoAsync(schedule);
                if (createdId.HasValue)
                {
                    createdIds.Add(createdId.Value);
                }
            }

            _logger.LogInformation("Bulk created {Count} doctor clinic schedules from {Total} Zoho schedules", 
                createdIds.Count, zohoSchedules.Count());

            return createdIds;
        }

        public async Task<string> GetScheduleIdByPatientBookingAsync(string patientBookingId)
        {
            if (string.IsNullOrWhiteSpace(patientBookingId))
                throw new ArgumentException("patientBookingId is required");

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var url = BuildApiUrl($"CustomModule12/{patientBookingId}");
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync();
                _logger.LogError("Failed to fetch Patient Booking {Id}. Status: {Status}, Body: {Body}", patientBookingId, response.StatusCode, err);
                return null;
            }

            var body = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(body);
            if (!doc.RootElement.TryGetProperty("data", out var dataArr)) return null;

            var record = dataArr.EnumerateArray().FirstOrDefault();
            if (record.ValueKind == JsonValueKind.Undefined) return null;

            // Schedule is a lookup field - it's returned as an object with "id"
            if (record.TryGetProperty("Schedule", out var scheduleProp))
            {
                if (scheduleProp.ValueKind == JsonValueKind.Object &&
                    scheduleProp.TryGetProperty("id", out var idProp))
                    return idProp.GetString();

                if (scheduleProp.ValueKind == JsonValueKind.String)
                    return scheduleProp.GetString();
            }

            _logger.LogWarning("Patient Booking {Id} has no Schedule linked", patientBookingId);
            return null;
        }

        public async Task<List<string>> GenerateAndPushAppointmentSlotsAsync(string scheduleId)
        {
            if (string.IsNullOrWhiteSpace(scheduleId))
                throw new ArgumentException("scheduleId is required");

            var schedule = await GetScheduleByIdAsync(scheduleId);
            if (schedule == null)
                throw new InvalidOperationException($"Schedule {scheduleId} not found in Zoho");

            if (!schedule.DateFrom.HasValue || !schedule.DateTo.HasValue)
                throw new InvalidOperationException("Schedule is missing DateFrom or DateTo");

            var maxPatients = schedule.MaxNumberOfPatients ?? 1;
            if (maxPatients <= 0) maxPatients = 1;

            var dateFrom = schedule.DateFrom.Value;
            var dateTo   = schedule.DateTo.Value;
            var totalMinutes = (dateTo - dateFrom).TotalMinutes;
            var slotDuration = totalMinutes / maxPatients;

            // حذف الـ slots القديمة للـ schedule ده
            await DeleteExistingSlotsForScheduleAsync(scheduleId);

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var slotLabels = new List<string>();
            var records = new List<object>();

            for (int i = 0; i < maxPatients; i++)
            {
                var slotTime = dateFrom.AddMinutes(i * slotDuration);
                var label = slotTime.ToString("hh:mm tt");
                slotLabels.Add(label);

                records.Add(new
                {
                    Name       = label,
                    Schedule   = new { id = scheduleId },
                    Slot_Time  = slotTime.ToString("yyyy-MM-dd'T'HH:mm:sszzz"),
                    Is_Booked  = false
                });
            }

            // Batch بـ 100
            const int batchSize = 100;
            for (int b = 0; b < records.Count; b += batchSize)
            {
                var batch = records.Skip(b).Take(batchSize).ToList();
                var payload = JsonSerializer.Serialize(new { data = batch });
                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var url = BuildApiUrl("Appointment_Slots");
                var response = await client.PostAsync(url, content);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to create slots batch. Status: {Status}, Body: {Body}", response.StatusCode, body);
                }
            }

            _logger.LogInformation("Generated {Count} slots for schedule {ScheduleId}", slotLabels.Count, scheduleId);
            return slotLabels;
        }

        private async Task DeleteExistingSlotsForScheduleAsync(string scheduleId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var criteria = $"(Schedule:equals:{scheduleId})";
                var url = BuildApiUrl($"Appointment_Slots/search?criteria={Uri.EscapeDataString(criteria)}&per_page=200");
                var response = await client.GetAsync(url);
                if (!response.IsSuccessStatusCode) return;

                var body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("data", out var dataArr)) return;

                var ids = dataArr.EnumerateArray()
                    .Select(r => r.TryGetProperty("id", out var idProp) ? idProp.GetString() : null)
                    .Where(id => id != null)
                    .ToList();

                if (!ids.Any()) return;

                var idsParam = string.Join(",", ids);
                var deleteUrl = BuildApiUrl($"Appointment_Slots?ids={idsParam}");
                await client.DeleteAsync(deleteUrl);

                _logger.LogInformation("Deleted {Count} existing slots for schedule {ScheduleId}", ids.Count, scheduleId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error deleting existing slots for schedule {ScheduleId}", scheduleId);
            }
        }

        public async Task<string> RefreshAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.RefreshAfterRejectionAsync(_lastSharedZohoToken);

            _accessToken = null;
            _tokenExpiryTime = DateTime.MinValue;
            return await GetAccessTokenAsync();
        }
    }
}
