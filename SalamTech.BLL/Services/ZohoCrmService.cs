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
        private readonly IRepository<Doctor> _doctorRepository;

        private string _accessToken;
        private DateTime _tokenExpiryTime = DateTime.MinValue;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);

        public ZohoCrmService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            ILogger<ZohoCrmService> logger,
            IOptions<ZohoSettings> zohoSettings,
            IDoctorBLL doctorBLL,
            IRepository<Doctor> doctorRepostory)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _zohoSettings = zohoSettings?.Value ?? throw new ArgumentNullException(nameof(zohoSettings));
            _doctorBLL = doctorBLL ?? throw new ArgumentNullException(nameof(doctorBLL));
            _doctorRepository = doctorRepostory ?? throw new ArgumentNullException(nameof(doctorRepostory));

            // Initialize defaults
            if (string.IsNullOrEmpty(_zohoSettings.AuthUrl))
            {
                _zohoSettings.AuthUrl = "https://accounts.zoho.com/oauth/v2/token";
            }
            if (string.IsNullOrEmpty(_zohoSettings.Scope))
            {
                _zohoSettings.Scope = "ZohoCRM.modules.ALL,ZohoCRM.settings.ALL,ZohoCRM.users.READ";
            }
        }

        // Get / Refresh Access Token
        private async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
            {
                return _accessToken;
            }

            await _tokenLock.WaitAsync();
            try
            {
                if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(5))
                {
                    return _accessToken;
                }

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
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(responseContent);

                if (string.IsNullOrEmpty(tokenResponse?.AccessToken))
                {
                    throw new InvalidOperationException("Failed to retrieve access token from Zoho");
                }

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
            {
                throw new InvalidOperationException("Zoho API base URL is not configured");
            }
            return $"{_zohoSettings.ApiBaseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";
        }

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
     .Include(d=>d.Specialist)
     .Where(d=>d.StatusId == 1)
     .Skip(4100)
     .Take(109)
     .ToListAsync();
                _logger.LogInformation("Found {Count} doctors to sync", doctors.Count);
                var zohoDoctors = doctors.Select(doctor => new ZohoDoctorDto
                {
                    Id = doctor.Code,
                    DoctorName = doctor.FullName,
                    FirstName = doctor.FullName.Split('*')[0].Trim(),
                    LastName= doctor.FullName.Split('*').Last().Trim(),
                    Mobile = doctor.User?.Phone,
                    Description = doctor.DoctorInfo,
                    SeniorityLevel = doctor.SeniorityLevel?.Name,
                    DoctorStage = GetDoctorStage(doctor.StatusId),
                    Salutation = GetSalutation(doctor.GenderId),
                    LastActivityTime = string.IsNullOrEmpty(doctor.Code) ? DateTime.UtcNow : (DateTime?)null,
                    ProfileStatus = doctor.StatusId,
                    SyndicateId=doctor.SyndicateId,
                    LicenseNumber = doctor.LicenseNumber,
                    NationalId = doctor.NationalId,
                    SpecializationName=doctor.Specialist?.Name,
                }).ToList();

                // Process in batches to avoid timeouts
                int batchSize = 100;
                var batches = zohoDoctors.Batch(batchSize);

                foreach (var batch in batches)
                {
                    var batchList = batch.ToList();
                    int currentBatchSize = batchList.Count();
                    try
                    {
                        _logger.LogInformation("Processing batch of {Count} doctors", currentBatchSize);

                        var result = await UpsertDoctorsBulkAsync(batchList);

                        if (result)
                        {
                            successCount += currentBatchSize;
                            _logger.LogInformation("Successfully synced {Count} doctors", currentBatchSize);
                        }
                        else
                        {
                            failCount += currentBatchSize;
                            _logger.LogWarning("Failed to sync {Count} doctors", currentBatchSize);
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount += currentBatchSize;
                        _logger.LogError(ex, "Error syncing batch of {Count} doctors", currentBatchSize);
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

        public async Task<bool> UpsertDoctorAsync(ZohoDoctorDto doctor)
        {
            return await UpsertDoctorsBulkAsync(new List<ZohoDoctorDto> { doctor });
        }

        public async Task<bool> DeleteDoctorAsync(string doctorId)
        {
            return await DeleteDoctorsBulkAsync(new[] { doctorId });
        }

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
            var batchSize = 100; // Zoho's maximum batch size for deletions

            foreach (var batch in doctorIds.Batch(batchSize))
            {
                var batchList = batch.ToList();
                try
                {
                    // Format the IDs as a comma-separated string without quotes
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

                    // Check the response content for success/failure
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
                
                // Add a small delay between batches to avoid rate limiting
                if (batchList.Count >= batchSize)
                {
                    await Task.Delay(1000);
                }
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
        ["SpecialityName"]=doctor.SpecializationName ?? string.Empty,
        ["National_ID2"]=doctor.NationalId ?? string.Empty,
        ["Syndicate_ID"]=doctor.SyndicateId ?? string.Empty,
        ["License_Number"]=doctor.LicenseNumber ?? string.Empty,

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

                        // ⛔ لو Zoho رجع Error، ارمي Exception بالـ ErrorContent
                        throw new ApplicationException($"Zoho Error: {errorContent}");
                    }

                    _logger.LogInformation("Successfully upserted doctor {DoctorCode}", doctor.DoctorCode);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception while upserting doctor {DoctorCode}", doctor.DoctorCode);
                    throw; // ✅ كده الـ Controller هيشوف الـ Exception ويبعته في الـ Response
                }
            }

            return true;
        }


        public async Task<IEnumerable<ZohoDoctorDto>> GetDoctorsFromZohoAsync()
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var doctors = new List<ZohoDoctorDto>();
            string pageToken = null;
            bool moreRecords = true;
            var fields = "Doctor_Name,First_Name,Last_Name,Mobile,Description,Seniority_Level,Doctor_Stage,Salutation,Last_Activity_Time,Salutation";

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

                // Get all doctor IDs first
                var allDoctors = await GetDoctorsFromZohoAsync();
                var doctorIds = allDoctors.Take(count).Select(d => d.Id).ToList();

                if (!doctorIds.Any())
                {
                    _logger.LogInformation("No doctors found to delete");
                    return true;
                }

                _logger.LogInformation($"Found {doctorIds.Count} doctors to delete");

                // Delete in batches of 100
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

                        // Small delay to avoid hitting rate limits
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


        // Helper method to determine salutation based on gender
        private string GetSalutation(int? genderId)
        {
            return genderId == 1 ? "Mr." : genderId == 2 ? "Ms." : "Dr.";
        }


        // Helper method to get status name from status ID
        private string GetStatusName(int statusId)
        {
            // You might want to replace this with actual status names from your database
            return statusId switch
            {
                1 => "Active",
                2 => "Inactive",
                3 => "Pending",
                4 => "Suspended",
                _ => "Active"
            };
        }

        // Helper method to determine doctor stage based on profile status
        private string GetDoctorStage(int profileStatus)
        {
            return profileStatus switch
            {
                (int)DoctorStatus.Approve => "Approve",     // 1 -> Active
                (int)DoctorStatus.Reject => "Reject",    // 2 -> Rejected
                (int)DoctorStatus.Inactive => "Inactive",  // 3 -> Inactive
                (int)DoctorStatus.InReview => "In review", // 4 -> In Review
                _ => "New"                                 // Default for any other value
            };
        }

        // Helper method to determine salutation based on gender
        private string GetSalutation(int genderId)
        {
            // Assuming 1 = Male, 2 = Female, others = Dr.
            return genderId == 1 ? "Mr." : genderId == 2 ? "Ms." : "Dr.";
        }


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
    }
}
