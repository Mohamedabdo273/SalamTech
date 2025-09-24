using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;
using System.Linq;
using SalamTech.Repositroy.Base;
using SalamTech.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Text.Json.Serialization;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Enums;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SalamTech.BLL;
using SalamTech.Core.Infrastructure;
using System.IO;

namespace SalamTech.BLL.Services
{
    public class ZohoCrmService : IZohoCrmService
    {
        // API Endpoints
        private const string DoctorsEndpoint = "Contacts";
        private const string UpsertAction = "/upsert";

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ZohoCrmService> _logger;
        private readonly ZohoSettings _zohoSettings;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IUserBLL _userBLL;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<Core.Entities.User> _userRepository;
        private readonly IRepository<Specialist> _specialistRepository;
        private readonly IRepository<SeniorityLevel> _seniorityLevelRepository;
        private readonly IUnitOfWork unitOfWork;

        private string _accessToken;
        private DateTime _tokenExpiryTime = DateTime.MinValue;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);

        public ZohoCrmService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<ZohoCrmService> logger,
            IOptions<ZohoSettings> zohoSettings,
            IDoctorBLL doctorBLL,
            IUserBLL userBLL,
            IRepository<Doctor> doctorRepostory,
            IRepository<Core.Entities.User> userRepository,
            IRepository<Specialist> specialistRepository,
            IRepository<SeniorityLevel> seniorityLevelRepository,
            IUnitOfWork unitOfWork
        )
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _zohoSettings = zohoSettings?.Value ?? throw new ArgumentNullException(nameof(zohoSettings));
            _doctorBLL = doctorBLL ?? throw new ArgumentNullException(nameof(doctorBLL));
            _userBLL = userBLL ?? throw new ArgumentNullException(nameof(userBLL));
            _doctorRepository = doctorRepostory ?? throw new ArgumentNullException(nameof(doctorRepostory));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _specialistRepository = specialistRepository ?? throw new ArgumentNullException(nameof(specialistRepository));
            _seniorityLevelRepository = seniorityLevelRepository ?? throw new ArgumentNullException(nameof(seniorityLevelRepository));
            this.unitOfWork = unitOfWork;

            if (string.IsNullOrEmpty(_zohoSettings.AuthUrl))
                _zohoSettings.AuthUrl = "https://accounts.zoho.com/oauth/v2/token";

            if (string.IsNullOrEmpty(_zohoSettings.Scope))
                _zohoSettings.Scope = "ZohoCRM.modules.ALL,ZohoCRM.settings.ALL,ZohoCRM.users.READ";
        }

        // ===================== Auth =====================
        private async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                return _accessToken;

            await _tokenLock.WaitAsync();
            try
            {
                if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                    return _accessToken;

                _logger.LogInformation("Refreshing Zoho CRM access token...");

                var client = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Post, _zohoSettings.AuthUrl);

                var formData = new Dictionary<string, string>
                {
                    { "grant_type", "refresh_token" },
                    { "client_id", _zohoSettings.ClientId },
                    { "client_secret", _zohoSettings.ClientSecret },
                    { "refresh_token", _zohoSettings.RefreshToken }
                };

                request.Content = new FormUrlEncodedContent(formData);

                var response = await client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Zoho Auth Error - Status: {StatusCode}, Response: {Response}", response.StatusCode, responseContent);
                    throw new HttpRequestException($"Zoho auth failed with status {(int)response.StatusCode}: {responseContent}");
                }

                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(responseContent);
                if (string.IsNullOrEmpty(tokenResponse?.AccessToken))
                    throw new InvalidOperationException($"Failed to retrieve access token from Zoho. Raw: {responseContent}");

                _accessToken = tokenResponse.AccessToken;
                _tokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn - 300);

                _logger.LogInformation("Successfully refreshed Zoho CRM access token. Expires at: {ExpiryTime}", _tokenExpiryTime);
                return _accessToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing Zoho CRM access token");
                throw new ApplicationException("Failed to refresh Zoho CRM access token", ex);
            }
            finally
            {
                _tokenLock.Release();
            }
        }

        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var client = _httpClientFactory.CreateClient();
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

        // ===================== Sync/Upsert/Delete =====================
        public async Task<bool> SyncDoctorsToZohoAsync()
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            int successCount = 0;
            int failCount = 0;

            try
            {
                _logger.LogInformation("Starting doctor sync to Zoho CRM");

                var doctors = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.SeniorityLevel)
                    .Include(d => d.Specialist)
                    .Where(d => d.StatusId == 1)
                    .Skip(4100)
                    .Take(109)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} doctors to sync", doctors.Count);

                var zohoDoctors = doctors.Select(doctor => new ZohoDoctorDto
                {
                    Id = doctor.Code,
                    DoctorName = doctor.FullName,
                    FirstName = doctor.FullName.Split('*')[0].Trim(),
                    LastName = doctor.FullName.Split('*').Last().Trim(),
                    Mobile = doctor.User?.Phone,
                    Description = doctor.DoctorInfo,
                    SeniorityLevel = doctor.SeniorityLevel?.Name,
                    DoctorStage = GetDoctorStage(doctor.StatusId),
                    Salutation = GetSalutation(doctor.GenderId),
                    LastActivityTime = string.IsNullOrEmpty(doctor.Code) ? DateTime.UtcNow : (DateTime?)null,
                    ProfileStatus = doctor.StatusId,
                    SyndicateId = doctor.SyndicateId,
                    LicenseNumber = doctor.LicenseNumber,
                    NationalId = doctor.NationalId,
                    SpecializationName = doctor.Specialist?.Name,
                }).ToList();

                int batchSize = 100;
                var batches = zohoDoctors.Batch(batchSize);

                foreach (var batch in batches)
                {
                    var batchList = batch.ToList();
                    try
                    {
                        _logger.LogInformation("Processing batch of {Count} doctors", batchList.Count);
                        var result = await UpsertDoctorsBulkAsync(batchList);

                        if (result)
                        {
                            successCount += batchList.Count;
                            _logger.LogInformation("Successfully synced {Count} doctors", batchList.Count);
                        }
                        else
                        {
                            failCount += batchList.Count;
                            _logger.LogWarning("Failed to sync {Count} doctors", batchList.Count);
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount += batchList.Count;
                        _logger.LogError(ex, "Error syncing batch of {Count} doctors", batchList.Count);
                    }
                }

                _logger.LogInformation("Sync completed. Success: {0}, Failed: {1}", successCount, failCount);
                return successCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error during doctor sync to Zoho CRM");
                return false;
            }
        }

        public async Task<bool> UpsertDoctorAsync(ZohoDoctorDto doctor) =>
            await UpsertDoctorsBulkAsync(new List<ZohoDoctorDto> { doctor });

        public async Task<bool> DeleteDoctorAsync(string doctorId) =>
            await DeleteDoctorsBulkAsync(new[] { doctorId });

        public async Task<bool> DeleteDoctorsBulkAsync(IEnumerable<string> doctorIds)
        {
            if (doctorIds == null || !doctorIds.Any())
            {
                _logger.LogWarning("No doctor IDs provided for bulk delete");
                return true;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var success = true;
            var batchSize = 100;

            foreach (var batch in doctorIds.Batch(batchSize))
            {
                var batchList = batch.ToList();
                try
                {
                    var idsParam = string.Join(",", batchList);
                    var url = BuildApiUrl($"{DoctorsEndpoint}?ids={Uri.EscapeDataString(idsParam)}");

                    _logger.LogInformation("Deleting {Count} doctors with IDs: {Ids}", batchList.Count, idsParam);

                    var response = await client.DeleteAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Failed to delete doctors. Status: {StatusCode}, Response: {Response}",
                            response.StatusCode, responseContent);
                        success = false;
                        continue;
                    }

                    var result = JsonSerializer.Deserialize<ZohoDeleteResponse>(responseContent);
                    if (result?.Data?[0]?.Status != "success")
                    {
                        _logger.LogError("Failed to delete doctors. Response indicates failure: {Response}", responseContent);
                        success = false;
                        continue;
                    }

                    _logger.LogInformation("Successfully deleted {Count} doctors", batchList.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception while deleting doctors batch");
                    success = false;
                }

                if (batchList.Count >= batchSize)
                    await Task.Delay(1000);
            }

            return success;
        }

        public async Task<bool> UpsertDoctorsBulkAsync(IEnumerable<ZohoDoctorDto> doctors)
        {
            if (doctors == null || !doctors.Any())
            {
                _logger.LogWarning("No doctors provided for bulk upsert");
                return true;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            foreach (var doctor in doctors)
            {
                try
                {
                    var requestData = new Dictionary<string, object>
                    {
                        ["data"] = new[] {
                            new Dictionary<string, object>
                            {
                                ["Doctor_Name"] = !string.IsNullOrEmpty(doctor.DoctorName) ? doctor.DoctorName : doctor.FullName,
                                ["Owner"] = doctor.Owner != null ? new { id = doctor.Owner.Id } : null,
                                ["Description"] = doctor.Description ?? string.Empty,
                                ["Mobile"] = doctor.Mobile ?? doctor.PhoneNumber,
                                ["Last_Activity_Time"] = doctor.LastActivityTime?.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                                ["Seniority_Level"] = doctor.SeniorityLevel ?? string.Empty,
                                ["Doctor_Stage"] = doctor.DoctorStage ?? string.Empty,
                                ["First_Name"] = doctor.FirstName ?? string.Empty,
                                ["Last_Name"] = doctor.LastName ?? string.Empty,
                                ["Salutation"] = doctor.Salutation ?? string.Empty,
                                ["SpecialityName"] = doctor.SpecializationName ?? string.Empty,
                                ["National_ID2"] = doctor.NationalId ?? string.Empty,
                                ["Syndicate_ID"] = doctor.SyndicateId ?? string.Empty,
                                ["License_Number"] = doctor.LicenseNumber ?? string.Empty,
                            }
                        }
                    };

                    var content = new StringContent(JsonSerializer.Serialize(requestData), Encoding.UTF8, "application/json");
                    var url = BuildApiUrl(DoctorsEndpoint + UpsertAction);
                    var response = await client.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to upsert doctor {DoctorCode}. Status: {StatusCode}, Error: {Error}",
                            doctor.DoctorCode, response.StatusCode, errorContent);

                        throw new ApplicationException($"Zoho Error: {errorContent}");
                    }

                    _logger.LogInformation("Successfully upserted doctor {DoctorCode}", doctor.DoctorCode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception while upserting doctor {DoctorCode}", doctor.DoctorCode);
                    throw;
                }
            }

            return true;
        }

        // ===================== Reading from Zoho =====================
        public async Task<IEnumerable<ZohoDoctorDto>> GetDoctorsFromZohoAsync()
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var doctors = new List<ZohoDoctorDto>();
            string pageToken = null;
            bool moreRecords = true;

            // حقل Image (File Upload)
            var fields = "id,Doctor_Name,First_Name,Last_Name,FullName,FullNameAr,Mobile,Phone,Phone_Number,Email,Password,GenderName,Seniority_Level,SpecialityName,National_ID2,Syndicate_ID,License_Number,BirthDay,Description,Doctor_Stage,Salutation,Last_Activity_Time,Image";

            try
            {
                while (moreRecords)
                {
                    var url = BuildApiUrl($"{DoctorsEndpoint}?per_page=200&fields={fields}" +
                                          (pageToken != null ? $"&page_token={pageToken}" : ""));

                    _logger.LogInformation("Fetching doctors from Zoho CRM - PageToken: {PageToken}", pageToken);

                    var response = await client.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Zoho API Error - Status: {StatusCode}, Response: {Response}",
                            response.StatusCode, responseContent);
                        throw new HttpRequestException(
                            $"Zoho API request failed with status code {response.StatusCode}: {responseContent}");
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoDoctorDto>>(responseContent, options);

                    if (result?.Data != null && result.Data.Any())
                    {
                        doctors.AddRange(result.Data);
                        _logger.LogInformation("Retrieved {Count} doctors", result.Data.Count);
                        pageToken = result.Info?.NextPageToken;
                        moreRecords = result.Info?.MoreRecords ?? false;
                    }
                    else
                    {
                        moreRecords = false;
                    }
                }

                _logger.LogInformation("Successfully retrieved {Count} doctors from Zoho CRM", doctors.Count);
                return doctors;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting doctors from Zoho CRM");
                throw;
            }
        }

        public async Task<bool> DeleteFirstNDoctorsAsync(int count)
        {
            if (count <= 0)
            {
                _logger.LogWarning("Invalid count provided for doctor deletion");
                return false;
            }

            try
            {
                _logger.LogInformation($"Starting to delete first {count} doctors from Zoho CRM");

                var allDoctors = await GetDoctorsFromZohoAsync();
                var doctorIds = allDoctors.Take(count).Select(d => d.Id).ToList();

                if (!doctorIds.Any())
                {
                    _logger.LogInformation("No doctors found to delete");
                    return true;
                }

                _logger.LogInformation($"Found {doctorIds.Count} doctors to delete");

                var batchSize = 100;
                var batches = doctorIds.Batch(batchSize);
                int deletedCount = 0;
                int batchNumber = 1;
                int totalBatches = (int)Math.Ceiling(doctorIds.Count / (double)batchSize);

                foreach (var batch in batches)
                {
                    var batchList = batch.ToList();
                    var success = await DeleteDoctorsBulkAsync(batchList);

                    if (success)
                    {
                        deletedCount += batchList.Count;
                        _logger.LogInformation($"Successfully deleted batch {batchNumber}/{totalBatches}. Total deleted: {deletedCount}");
                        await Task.Delay(1000);
                    }
                    else
                    {
                        _logger.LogError($"Failed to delete batch {batchNumber}/{totalBatches}");
                    }
                    batchNumber++;
                }

                _logger.LogInformation($"Completed deletion of {deletedCount} doctors");
                return deletedCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting doctors from Zoho CRM");
                throw;
            }
        }

        // ===================== Helpers (mapping/status) =====================
        private string GetSalutation(int? genderId) =>
            genderId == 1 ? "Mr." : genderId == 2 ? "Ms." : "Dr.";

        private string GetStatusName(int statusId) =>
            statusId switch
            {
                1 => "Active",
                2 => "Inactive",
                3 => "Pending",
                4 => "Suspended",
                _ => "Active"
            };

        private string GetDoctorStage(int profileStatus) =>
            profileStatus switch
            {
                (int)DoctorStatus.Approve => "Approve",
                (int)DoctorStatus.Reject => "Reject",
                (int)DoctorStatus.Inactive => "Inactive",
                (int)DoctorStatus.InReview => "In review",
                _ => "New"
            };

        private string GetSalutation(int genderId) =>
            genderId == 1 ? "Mr." : genderId == 2 ? "Ms." : "Dr.";

        // ===================== Zoho Response Models =====================
        public class ZohoApiResponse<T>
        {
            [JsonPropertyName("data")]
            public List<T> Data { get; set; }

            [JsonPropertyName("info")]
            public ZohoInfo Info { get; set; }
        }

        public class ZohoInfo
        {
            [JsonPropertyName("more_records")]
            public bool MoreRecords { get; set; }

            [JsonPropertyName("next_page_token")]
            public string NextPageToken { get; set; }
        }

        public class ZohoDeleteResponse
        {
            [JsonPropertyName("data")]
            public List<ZohoDeleteStatus> Data { get; set; }
        }

        public class ZohoDeleteStatus
        {
            [JsonPropertyName("code")]
            public string Code { get; set; }

            [JsonPropertyName("status")]
            public string Status { get; set; }

            [JsonPropertyName("message")]
            public string Message { get; set; }
        }

        public class ZohoTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("api_domain")]
            public string ApiDomain { get; set; }

            [JsonPropertyName("token_type")]
            public string TokenType { get; set; }

            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
        }

        // ===================== Import Users/Doctors =====================
        public async Task<int> ImportUsersFromZohoAsync()
        {
            try
            {
                _logger.LogInformation("Starting Zoho users import...");
                var contacts = await GetDoctorsFromZohoAsync();

                int added = 0;
                int skipped = 0;
                int doctorsAdded = 0;

                foreach (var c in contacts)
                {
                    var phoneRaw = !string.IsNullOrWhiteSpace(c.Mobile)
                        ? c.Mobile
                        : (!string.IsNullOrWhiteSpace(c.Phone) ? c.Phone : c.PhoneNumber);
                    var phone = NormalizePhone(phoneRaw);
                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        skipped++;
                        continue;
                    }

                    var existingUser = await _userRepository.GetAsync(u => u.Phone == phone && u.Inactive == false);
                    if (existingUser != null)
                    {
                        skipped++;
                        continue;
                    }

                    var nameCandidate = FirstNonEmpty(
                        c.DoctorName,
                        c.FullName,
                        c.FullNameAlt,
                        ($"{c.FirstName} {c.LastName}").Trim());

                    var email = c.Email;
                    var password = string.IsNullOrWhiteSpace(c.Password) ? GenerateTempPassword(8) : c.Password;

                    var userDto = new DTO.CreateUserDto
                    {
                        Phone = phone,
                        Email = email,
                        Name = string.IsNullOrWhiteSpace(nameCandidate) ? phone : nameCandidate,
                        Password = password,
                        UserTypeId = 2
                    };

                    var resp = await _userBLL.Create(userDto, true);
                    if (resp != null && (resp.Success || resp.Data != null))
                    {
                        added++;
                        var createdUserId = resp.Data != null ? resp.Data.Id : (existingUser?.Id ?? 0);
                        if (createdUserId > 0)
                        {
                            var existingDoctor = await _doctorRepository.GetAsync(d => d.UserId == createdUserId);
                            if (existingDoctor == null)
                            {
                                var genderId = MapGenderId(FirstNonEmpty(c.GenderNameAlt, c.GenderName));
                                var seniorityId = await ResolveSeniorityLevelIdAsync(c.SeniorityLevel);
                                var specialistId = await ResolveSpecialistIdAsync(FirstNonEmpty(c.SpecialityName, c.SpecializationName));

                                var doctorEntity = new Doctor
                                {
                                    UserId = createdUserId,
                                    Code = Guid.NewGuid().ToString(),
                                    FullName = FirstNonEmpty(c.FullName, c.FullNameAlt, nameCandidate)?.Replace(' ', '*'),
                                    FullNameAr = FirstNonEmpty(c.FullNameAr, c.FullNameArAlt)?.Replace(' ', '*'),
                                    GenderId = genderId > 0 ? genderId : 1,
                                    Birthday = c.BirthDay ?? c.Birthday,
                                    SpecialistId = specialistId,
                                    SeniorityLevelId = seniorityId,
                                    NationalityId = (c.NationalityId > 0 ? c.NationalityId : 1),
                                    NationalId = FirstNonEmpty(c.NationalId2, c.NationalId),
                                    SyndicateId = FirstNonEmpty(c.SyndicateId2, c.SyndicateId),
                                    LicenseNumber = c.LicenseNumber,
                                    StatusId = 1,
                                    ProfileStatus = 4,
                                    CreatedDate = DateTime.UtcNow
                                };

                                // ====== 1) File Upload field: Image ======
                                if (string.IsNullOrWhiteSpace(doctorEntity.Image) && !string.IsNullOrWhiteSpace(c.Id))
                                {
                                    try
                                    {
                                        var ids = ExtractZohoImageIds(c.Image);
                                        string savedPath = null;

                                        if (!string.IsNullOrWhiteSpace(ids.fieldsAttachmentId))
                                        {
                                            savedPath = await DownloadAndSaveFieldAttachmentAsync(c.Id, ids.fieldsAttachmentId);
                                        }
                                        else if (!string.IsNullOrWhiteSpace(ids.fileId))
                                        {
                                            savedPath = await DownloadAndSaveFileByFileIdAsync(ids.fileId);
                                        }

                                        if (!string.IsNullOrWhiteSpace(savedPath))
                                            doctorEntity.Image = savedPath;
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogWarning(ex, "Failed to download File Upload (Image) for Contact {ContactId}", c.Id);
                                    }
                                }

                                // ====== 2) Attachments tab ======
                                if (string.IsNullOrWhiteSpace(doctorEntity.Image) && !string.IsNullOrWhiteSpace(c.Id))
                                {
                                    try
                                    {
                                        var attachmentId = await GetFirstAttachmentIdAsync(c.Id);
                                        if (!string.IsNullOrWhiteSpace(attachmentId))
                                        {
                                            var savedPath = await DownloadAndSaveAttachmentAsync(c.Id, attachmentId);
                                            if (!string.IsNullOrWhiteSpace(savedPath))
                                                doctorEntity.Image = savedPath;
                                        }
                                    }
                                    catch (Exception attEx)
                                    {
                                        _logger.LogWarning(attEx, "Failed to fetch/save attachment image for Zoho Contact {ContactId}", c.Id);
                                    }
                                }

                                // ====== 3) Photo endpoint ======
                                if (string.IsNullOrWhiteSpace(doctorEntity.Image) && !string.IsNullOrWhiteSpace(c.Id))
                                {
                                    try
                                    {
                                        var savedPath = await DownloadContactPhotoAsync(c.Id);
                                        if (!string.IsNullOrWhiteSpace(savedPath))
                                            doctorEntity.Image = savedPath;
                                    }
                                    catch (Exception photoEx)
                                    {
                                        _logger.LogWarning(photoEx, "Failed to download contact photo for Zoho Contact {ContactId}", c.Id);
                                    }
                                }

                                // ====== 4) Legacy URL in Image field (rare) ======
                                if (string.IsNullOrWhiteSpace(doctorEntity.Image) && c.Image is string imgStr && LooksLikeHttpUrl(imgStr))
                                {
                                    try
                                    {
                                        var savedPath = await DownloadAndSaveProfileImageAsync(imgStr);
                                        if (!string.IsNullOrWhiteSpace(savedPath))
                                            doctorEntity.Image = savedPath;
                                    }
                                    catch (Exception imgEx)
                                    {
                                        _logger.LogWarning(imgEx, "Failed to download/save doctor image from Zoho for phone {Phone}", phone);
                                    }
                                }

                                // ====== Default placeholder ======
                                if (string.IsNullOrWhiteSpace(doctorEntity.Image))
                                    doctorEntity.Image = await GetOrCreateDefaultProfileImageAsync();

                                await _doctorRepository.AddAsync(doctorEntity);
                                unitOfWork.Commit();
                                doctorsAdded++;
                            }
                        }
                    }
                    else
                    {
                        skipped++;
                        _logger.LogWarning("Failed to create user for phone {Phone}. Message: {Message}", phone, resp?.Message);
                    }
                }

                _logger.LogInformation("Zoho import finished. Users Added: {Added}, Doctors Added: {DoctorsAdded}, Skipped: {Skipped}", added, doctorsAdded, skipped);
                return added;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing users from Zoho");
                throw;
            }
        }

        private string NormalizePhone(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;
            var digits = new string(input.Where(char.IsDigit).ToArray());
            return digits;
        }

        private string GenerateTempPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789@#";
            var rnd = new Random();
            return new string(Enumerable.Repeat(chars, length).Select(s => s[rnd.Next(s.Length)]).ToArray());
        }

        private int MapGenderId(string genderName)
        {
            if (string.IsNullOrWhiteSpace(genderName)) return 0;
            var g = genderName.Trim().ToLowerInvariant();
            if (g == "male") return 1;
            if (g == "female") return 2;
            return 0;
        }

        private async Task<int?> ResolveSeniorityLevelIdAsync(string seniorityName)
        {
            if (string.IsNullOrWhiteSpace(seniorityName)) return null;
            var entity = _seniorityLevelRepository.Where(s => s.Name == seniorityName).FirstOrDefault();
            return entity?.Id;
        }

        private async Task<int?> ResolveSpecialistIdAsync(string specialistName)
        {
            if (string.IsNullOrWhiteSpace(specialistName)) return null;
            var entity = _specialistRepository.Where(s => s.Name == specialistName).FirstOrDefault();
            return entity?.Id;
        }

        private string FirstNonEmpty(params string[] values)
        {
            if (values == null) return null;
            foreach (var v in values)
                if (!string.IsNullOrWhiteSpace(v)) return v;
            return null;
        }

        private static bool LooksLikeHttpUrl(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            return Uri.TryCreate(s, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        // Determines a reliable base path where wwwroot exists.
        private string ResolveWebRootBasePath()
        {
            try
            {
                var configured = _configuration["WebRootPath"];
                if (!string.IsNullOrWhiteSpace(configured))
                    return configured;

                var baseDir = AppContext.BaseDirectory;
                var candidate = Path.Combine(baseDir, "wwwroot");
                if (Directory.Exists(candidate))
                    return baseDir;

                return Directory.GetCurrentDirectory();
            }
            catch
            {
                return Directory.GetCurrentDirectory();
            }
        }

        // ===================== Image save helpers =====================
        private async Task<string> DownloadAndSaveProfileImageAsync(string imageUrl)
        {
            try
            {
                Image image;
                if (imageUrl.StartsWith("data:image", StringComparison.OrdinalIgnoreCase))
                {
                    var commaIndex = imageUrl.IndexOf(',');
                    if (commaIndex <= 0) return null;
                    var base64 = imageUrl.Substring(commaIndex + 1);
                    var bytes = Convert.FromBase64String(base64);
                    using var ms = new MemoryStream(bytes);
                    try { image = Image.Load(ms); } catch { return null; }
                }
                else
                {
                    if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
                        return null;

                    using var client = await GetAuthenticatedHttpClientAsync();
                    using var response = await client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogWarning("Image download failed: {StatusCode} for {Url}", response.StatusCode, imageUrl);
                        return null;
                    }

                    var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                    if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                        return null;

                    await using var imgStream = await response.Content.ReadAsStreamAsync();
                    try { image = Image.Load(imgStream); } catch { return null; }
                }

                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var folderName = Path.Combine("wwwroot", "Images", "Doctor", "Profile");
                var pathToSave = Path.Combine(ResolveWebRootBasePath(), folderName);
                Directory.CreateDirectory(pathToSave);

                var fileName = Guid.NewGuid().ToString() + ".jpg";
                var fullPath = Path.Combine(pathToSave, fileName);
                var dbPath = "/Images/Doctor/Profile/" + fileName;

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    image.SaveAsJpeg(fs);
                }

                return dbPath.Replace("\\", "/");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error saving profile image from URL: {Url}", imageUrl);
                return null;
            }
        }

        private async Task<string> GetOrCreateDefaultProfileImageAsync()
        {
            var folderName = Path.Combine("wwwroot", "Images", "Doctor", "Profile");
            var pathToSave = Path.Combine(ResolveWebRootBasePath(), folderName);
            Directory.CreateDirectory(pathToSave);

            var fileName = "default.jpg";
            var fullPath = Path.Combine(pathToSave, fileName);
            var dbPath = "/Images/Doctor/Profile/" + fileName;

            if (!File.Exists(fullPath))
            {
                using var image = new Image<SixLabors.ImageSharp.PixelFormats.Rgba32>(700, 700, new SixLabors.ImageSharp.PixelFormats.Rgba32(240, 240, 240, 255));
                await using var fs = new FileStream(fullPath, FileMode.Create);
                image.SaveAsJpeg(fs);
            }

            return dbPath;
        }

        private async Task<string> DownloadContactPhotoAsync(string contactId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            var url = BuildApiUrl($"{DoctorsEndpoint}/{contactId}/photo");
            var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode)
                return null;

            var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                return null;

            await using var stream = await response.Content.ReadAsStreamAsync();
            Image image;
            try { image = Image.Load(stream); } catch { return null; }

            image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

            var folderName = Path.Combine("wwwroot", "Images", "Doctor", "Profile");
            var pathToSave = Path.Combine(ResolveWebRootBasePath(), folderName);
            Directory.CreateDirectory(pathToSave);

            var fileName = Guid.NewGuid().ToString() + ".jpg";
            var fullPath = Path.Combine(pathToSave, fileName);
            var dbPath = "/Images/Doctor/Profile/" + fileName;

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                image.SaveAsJpeg(fs);
            }

            return dbPath.Replace("\\", "/");
        }

        // ===== Image IDs extraction for File Upload field =====
        private static string GetJsonStringProp(JsonElement obj, params string[] names)
        {
            for (int i = 0; i < names.Length; i++)
            {
                JsonElement p;
                if (obj.TryGetProperty(names[i], out p) && p.ValueKind == JsonValueKind.String)
                    return p.GetString();
            }
            return null;
        }

        /// <summary>
        /// Extract fields_attachment_id/attachment_Id and file_Id from the Image field (supports Array/Object/String JSON).
        /// Returns tuple: (fieldsAttachmentId, fileId).
        /// </summary>
        private static (string fieldsAttachmentId, string fileId) ExtractZohoImageIds(object imageField)
        {
            try
            {
                if (imageField is JsonElement el)
                {
                    return ExtractFromJsonElement(el);
                }

                if (imageField is string s)
                {
                    s = s == null ? null : s.Trim();
                    if (!string.IsNullOrEmpty(s) && (s.StartsWith("{") || s.StartsWith("[")))
                    {
                        using var doc = JsonDocument.Parse(s);
                        return ExtractFromJsonElement(doc.RootElement);
                    }
                }
            }
            catch
            {
                // ignore
            }
            return (null, null);

            (string fieldsAttachmentId, string fileId) ExtractFromJsonElement(JsonElement root)
            {
                if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                {
                    var first = root[0];
                    var fa = GetJsonStringProp(first, "fields_attachment_id", "attachment_Id", "attachment_id");
                    var fid = GetJsonStringProp(first, "file_Id", "file_id");
                    return (fa, fid);
                }

                if (root.ValueKind == JsonValueKind.Object)
                {
                    var fa = GetJsonStringProp(root, "fields_attachment_id", "attachment_Id", "attachment_id");
                    var fid = GetJsonStringProp(root, "file_Id", "file_id");
                    return (fa, fid);
                }

                return (null, null);
            }
        }

        // ===== File Upload downloaders =====
        private async Task<string> DownloadAndSaveFieldAttachmentAsync(string recordId, string fieldsAttachmentId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            var url = BuildApiUrl($"{DoctorsEndpoint}/{recordId}/actions/download_fields_attachment?fields_attachment_id={Uri.EscapeDataString(fieldsAttachmentId)}");
            var resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (!resp.IsSuccessStatusCode)
                return null;

            var mediaType = resp.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                return null;

            var ext = GuessImageExtension(mediaType);
            await using var stream = await resp.Content.ReadAsStreamAsync();
            Image image;
            try { image = Image.Load(stream); } catch { return null; }

            image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

            var folderName = Path.Combine("wwwroot", "Images", "Doctor", "Profile");
            var pathToSave = Path.Combine(ResolveWebRootBasePath(), folderName);
            Directory.CreateDirectory(pathToSave);

            var fileName = Guid.NewGuid().ToString() + ext;
            var fullPath = Path.Combine(pathToSave, fileName);
            var dbPath = "/Images/Doctor/Profile/" + fileName;

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase)) image.SaveAsPng(fs);
                else image.SaveAsJpeg(fs);
            }

            return dbPath.Replace("\\", "/");
        }

        private async Task<string> DownloadAndSaveFileByFileIdAsync(string fileId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            var url = BuildApiUrl($"files?id={Uri.EscapeDataString(fileId)}");
            var resp = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (!resp.IsSuccessStatusCode)
                return null;

            var mediaType = resp.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                return null;

            var ext = GuessImageExtension(mediaType);

            await using var stream = await resp.Content.ReadAsStreamAsync();
            Image image;
            try { image = Image.Load(stream); } catch { return null; }

            image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

            var folderName = Path.Combine("wwwroot", "Images", "Doctor", "Profile");
            var pathToSave = Path.Combine(ResolveWebRootBasePath(), folderName);
            Directory.CreateDirectory(pathToSave);

            var fileName = Guid.NewGuid().ToString() + ext;
            var fullPath = Path.Combine(pathToSave, fileName);
            var dbPath = "/Images/Doctor/Profile/" + fileName;

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase)) image.SaveAsPng(fs);
                else image.SaveAsJpeg(fs);
            }

            return dbPath.Replace("\\", "/");
        }

        private static string GuessImageExtension(string mediaType)
        {
            if (string.IsNullOrWhiteSpace(mediaType)) return ".jpg";
            mediaType = mediaType.ToLowerInvariant();

            switch (mediaType)
            {
                case "image/jpeg":
                case "image/jpg":
                    return ".jpg";
                case "image/png":
                    return ".png";
                case "image/webp":
                    return ".webp";
                case "image/gif":
                    return ".gif";
                case "image/bmp":
                    return ".bmp";
                case "image/tiff":
                    return ".tiff";
                default:
                    return ".jpg";
            }
        }

        // ===== Attachments tab helpers =====
        private async Task<string> GetFirstAttachmentIdAsync(string contactId)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"{DoctorsEndpoint}/{contactId}/Attachments");
                _logger.LogInformation("Listing attachments from URL: {Url}", url);
                var response = await client.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return null;

                using var doc = JsonDocument.Parse(content);
                if (!doc.RootElement.TryGetProperty("data", out var dataElem) || dataElem.ValueKind != JsonValueKind.Array || dataElem.GetArrayLength() == 0)
                    return null;

                var first = dataElem[0];
                if (first.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.String)
                    return idProp.GetString();

                return null;
            }
            catch
            {
                return null;
            }
        }

        private async Task<string> DownloadAndSaveAttachmentAsync(string contactId, string attachmentId)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"{DoctorsEndpoint}/{contactId}/Attachments/{attachmentId}");
                _logger.LogInformation("Downloading attachment from URL: {Url}", url);
                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                    return null;

                var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                    return null;

                await using var stream = await response.Content.ReadAsStreamAsync();
                Image image;
                try { image = Image.Load(stream); } catch { return null; }
                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var folderName = Path.Combine("wwwroot", "Images", "Doctor", "Profile");
                var pathToSave = Path.Combine(ResolveWebRootBasePath(), folderName);
                Directory.CreateDirectory(pathToSave);

                var fileName = Guid.NewGuid().ToString() + ".jpg";
                var fullPath = Path.Combine(pathToSave, fileName);
                var dbPath = "/Images/Doctor/Profile/" + fileName;

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    image.SaveAsJpeg(fs);
                }

                return dbPath.Replace("\\", "/");
            }
            catch
            {
                return null;
            }
        }
    }
}
