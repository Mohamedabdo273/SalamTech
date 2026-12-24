using AutoMapper.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static SalamTech.BLL.Services.ZohoCrmService;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Webhook service implementation for Doctor events
    /// Automatically syncs doctor data to Zoho on create/update
    /// </summary>
    public class DoctorWebhookService : IDoctorWebhookService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<DoctorWebhookService> _logger;
        private readonly SalamTech.DTO.ZohoCRM.ZohoSettings _zohoSettings;
        private readonly IConfiguration _configuration;
        private readonly IZohoCrmService _zohoCrmService;
        private readonly IZohoProductService _zohoProductService;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly Microsoft.Extensions.DependencyInjection.IServiceScopeFactory _serviceScopeFactory;
        private readonly SemaphoreSlim _tokenRefreshSemaphore = new SemaphoreSlim(1, 1);
        private DateTime _lastTokenRefreshTime = DateTime.MinValue;
        private const string DoctorsEndpoint = "Contacts";
        private const string UpsertAction = "/upsert";

        private string _accessToken;
        private DateTime _tokenExpiryTime;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);
        private const string ProductsEndpoint = "Products";
        public DoctorWebhookService(
             IHttpClientFactory httpClientFactory,
            ILogger<DoctorWebhookService> logger,
            IOptions<SalamTech.DTO.ZohoCRM.ZohoSettings> zohoOptions,
            IConfiguration configuration,

            IZohoCrmService zohoCrmService,
            IZohoProductService zohoProductService,
            IRepository<Doctor> doctorRepository,
            IRepository<HealthEntity> healthEntityRepository,
            Microsoft.Extensions.DependencyInjection.IServiceScopeFactory serviceScopeFactory = null
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _serviceScopeFactory = serviceScopeFactory;
            this._httpClientFactory = httpClientFactory;
            _logger = logger;
            _zohoSettings = zohoOptions?.Value ?? new SalamTech.DTO.ZohoCRM.ZohoSettings();
            this._configuration = configuration;
            _zohoCrmService = zohoCrmService;
            _zohoProductService = zohoProductService;
            _doctorRepository = doctorRepository;
            _healthEntityRepository = healthEntityRepository;
        }
        private async Task<HttpClient> GetAuthenticatedHttpClientAsync()
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30); // Set 30 second timeout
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
        private async Task<string> GetAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.GetAccessTokenAsync();

            // ✅ Quick check without lock - if token is still valid, return immediately
            if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(10))
                return _accessToken;

            // 🔒 Use semaphore to prevent multiple concurrent refresh requests
            await _tokenRefreshSemaphore.WaitAsync();
            try
            {
                // ✅ Double-check after acquiring lock (another thread might have refreshed it)
                if (!string.IsNullOrEmpty(_accessToken) && _tokenExpiryTime > DateTime.UtcNow.AddMinutes(10))
                    return _accessToken;

                // ⏱️ Rate limiting for token refresh (minimum 2 seconds between refreshes)
                var timeSinceLastRefresh = DateTime.UtcNow - _lastTokenRefreshTime;
                if (timeSinceLastRefresh < TimeSpan.FromSeconds(2))
                {
                    var delay = TimeSpan.FromSeconds(2) - timeSinceLastRefresh;
                    _logger.LogWarning("⏱️ Token refresh rate limit: waiting {Delay}ms", delay.TotalMilliseconds);
                    await Task.Delay(delay);
                }

                _logger.LogInformation("🔄 Attempting to refresh Zoho access token from: {AuthUrl}", _zohoSettings.AuthUrl);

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
                    throw new Exception($"Failed to refresh token. Status: {response.StatusCode}, Body: {responseContent}");

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(responseContent, options);

                _accessToken = tokenResponse.AccessToken;
                _tokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
                _lastTokenRefreshTime = DateTime.UtcNow;

                _logger.LogInformation("✅ Successfully refreshed Zoho access token. Expires in: {ExpiresIn} seconds", tokenResponse.ExpiresIn);
                return _accessToken;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network error while refreshing Zoho token. Auth URL: {AuthUrl}. " +
                    "Please verify: 1) Internet connection is active, 2) Firewall allows access to {Domain}, 3) No proxy/VPN is blocking access",
                    _zohoSettings.AuthUrl, new Uri(_zohoSettings.AuthUrl).Host);
                throw new Exception($"Failed to connect to Zoho authentication service at {_zohoSettings.AuthUrl}. " +
                    "Check your internet connection and firewall settings.", httpEx);
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogError(timeoutEx, "Timeout while refreshing Zoho token from {AuthUrl}. The service took more than 30 seconds to respond.",
                    _zohoSettings.AuthUrl);
                throw new Exception($"Timeout while connecting to Zoho authentication. The service is not responding. Please try again later.", timeoutEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Zoho access token from {AuthUrl}", _zohoSettings.AuthUrl);
                throw;
            }
            finally
            {
                // 🔓 Always release the semaphore
                _tokenRefreshSemaphore.Release();
            }
        }

        /// <summary>
        /// Webhook: Doctor Created
        /// Uploads new doctor to Zoho if StatusId=1 and NationalId exists
        /// </summary>
        /// <summary>
        /// Webhook: HealthEntity Created
        /// Uploads new health entity (clinic/hospital) to Zoho Products
        /// </summary>
        public async Task<bool> OnHealthEntityCreatedAsync(int healthEntityId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            int successCount = 0;
            int failCount = 0;

            try
            {
                _logger.LogInformation("🏥 Starting HealthEntity sync to Zoho Products. ID: {HealthEntityId}", healthEntityId);

                // Fetch HealthEntity with all related data
                var healthEntities = await _healthEntityRepository.GetAllAsNoTracking()
                    .Include(h => h.Area)
                    .Include(h => h.City)
                    .Include(h => h.SubArea)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityDoctors)
                        .ThenInclude(hd => hd.Doctor)
                    .Include(h => h.HealthEntityServices)
                        .ThenInclude(hs => hs.ClinicService)
                    .Include(h => h.HealthEntityFeatures)
                        .ThenInclude(hf => hf.Feature)
                    .Where(h => h.Id == healthEntityId)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} health entities to sync", healthEntities.Count);

                if (!healthEntities.Any())
                {
                    _logger.LogWarning("❌ HealthEntity with ID {HealthEntityId} not found", healthEntityId);
                    return false;
                }

                // Map to ZohoProductDto and upsert
                var zohoProducts = new List<ZohoProductDto>();
                foreach (var healthEntity in healthEntities)
                {
                    var zohoProduct = await MapHealthEntityToZohoProduct(healthEntity);
                    if (zohoProduct != null)
                        zohoProducts.Add(zohoProduct);
                }

                if (!zohoProducts.Any())
                {
                    _logger.LogWarning("⚠️ No valid Zoho products to sync");
                    return false;
                }

                // Batch processing similar to Doctor webhook
                int batchSize = 100;
                var batches = zohoProducts.Batch(batchSize);
                int totalBatches = (int)Math.Ceiling((double)zohoProducts.Count / batchSize);
                int currentBatch = 0;

                foreach (var batch in batches)
                {
                    currentBatch++;
                    var batchList = batch.ToList();
                    try
                    {
                        _logger.LogInformation("📦 Processing HealthEntity batch {Current}/{Total} ({Count} records)",
                            currentBatch, totalBatches, batchList.Count);

                        var result = await UpsertHealthEntitiesBulkAsync(batchList.AsEnumerable());

                        if (result)
                        {
                            successCount += batchList.Count;
                            _logger.LogInformation("✅ Successfully synced HealthEntity batch {Current}/{Total}", currentBatch, totalBatches);
                        }
                        else
                        {
                            failCount += batchList.Count;
                            _logger.LogWarning("⚠️ Failed to sync HealthEntity batch {Current}/{Total}", currentBatch, totalBatches);
                        }

                        // Delay between batches to avoid rate limiting
                        if (currentBatch < totalBatches)
                        {
                            int delaySeconds = 3;
                            _logger.LogInformation("⏳ Waiting {Seconds}s before next batch...", delaySeconds);
                            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount += batchList.Count;
                        _logger.LogError(ex, "❌ Error syncing HealthEntity batch {Current}/{Total}", currentBatch, totalBatches);

                        if (ex.Message.Contains("too many requests") || ex.Message.Contains("rate limit"))
                        {
                            _logger.LogWarning("⏸️ Rate limit detected, waiting 60 seconds...");
                            await Task.Delay(TimeSpan.FromSeconds(60));
                        }
                    }
                }

                _logger.LogInformation("🏥 HealthEntity sync completed. Success: {Success}, Failed: {Failed}", successCount, failCount);
                return failCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Fatal error during HealthEntity sync to Zoho Products");
                return false;
            }
        }

        /// <summary>
        /// Webhook: HealthEntity Edit/Updated
        /// Updates existing health entity data in Zoho OR creates new if not found (true Upsert)
        /// </summary>
        public async Task<bool> OnHealthEntityEditAsync(int healthEntityId)
        {

          
            try
            {
                _logger.LogInformation("🔄 Starting sync of all HealthEntities to Zoho Products");

                // Fetch HealthEntity with all related data
                var healthEntities = await _healthEntityRepository.GetAllAsNoTracking()
                    .Include(h => h.Area)
                    .Include(h => h.City)
                    .Include(h => h.SubArea)
                    .Include(h => h.HealthEntityPhones)
                    .Include(h => h.HealthEntityDoctors)
                        .ThenInclude(hd => hd.Doctor)
                    .Include(h => h.HealthEntityServices)
                        .ThenInclude(hs => hs.ClinicService)
                    .Include(h => h.HealthEntityFeatures)
                        .ThenInclude(hf => hf.Feature)
                    .Where(h => h.Id == healthEntityId)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} HealthEntities to sync", healthEntities.Count);

                if (!healthEntities.Any())
                    return false;

                // Log sample data to verify includes are working
                var firstEntity = healthEntities.FirstOrDefault();
                if (firstEntity != null)
                {
                    _logger.LogInformation("📊 Sample entity - ID: {Id}, Name: {Name}, Address: {Address}, City: {City}, Area: {Area}, SubArea: {SubArea}",
                        firstEntity.Id, firstEntity.Name, firstEntity.Address, firstEntity.City?.Name, firstEntity.Area?.Name, firstEntity.SubArea?.NameEn);
                }

                // Map all entities to Zoho products
                var zohoProducts = new List<ZohoProductDto>();
                foreach (var entity in healthEntities)
                {
                    var product = await MapHealthEntityToZohoProduct(entity);
                    zohoProducts.Add(product);
                }

                // Upload in batches of 100
                int batchSize = 1000;
                int successCount = 0;
                int failCount = 0;
                var batches = zohoProducts.Batch(batchSize);
                int totalBatches = (int)Math.Ceiling((double)zohoProducts.Count / batchSize);
                int currentBatch = 0;

                foreach (var batch in batches)
                {
                    currentBatch++;
                    var batchList = batch.ToList();

                    try
                    {
                        _logger.LogInformation("📦 Processing batch {Current}/{Total} ({Count} products)",
                            currentBatch, totalBatches, batchList.Count);

                        var success = await UpsertProductsBulkAsync(batchList);

                        if (success)
                        {
                            successCount += batchList.Count;
                            _logger.LogInformation("✅ Successfully synced batch {Current}/{Total}",
                                currentBatch, totalBatches);
                        }
                        else
                        {
                            failCount += batchList.Count;
                            _logger.LogWarning("⚠️ Failed to sync batch {Current}/{Total}",
                                currentBatch, totalBatches);
                        }

                        // Delay between batches to avoid rate limiting
                        if (currentBatch < totalBatches)
                        {
                            await Task.Delay(TimeSpan.FromSeconds(3));
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount += batchList.Count;
                        _logger.LogError(ex, "❌ Error syncing batch {Current}/{Total}",
                            currentBatch, totalBatches);
                    }
                }

                _logger.LogInformation("Sync completed. Success: {Success}, Failed: {Failed}",
                    successCount, failCount);

                return failCount == 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error during HealthEntity sync to Zoho");
                return false;
            }
        }

        public async Task<bool> OnDoctorCreatedAsync(int Id)
        {
    
            await PushDoctorToRegistrationModuleAsync(Id);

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
                    .Include(d => d.Gender)
                    .Include(d => d.Nationality)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .Include(d => d.DoctorSubSpecialists)
                        .ThenInclude(ds => ds.SubSpecialist)
                    .Include(d => d.DoctorCertificates)
                    .Where(d=> d.Id==Id)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} doctors to sync", doctors.Count);

                var zohoDoctors = doctors.Select(doctor =>
                {
                    // Split full name into parts by asterisk (*)
                    var nameParts = doctor.FullName?.Split('*') ?? new string[] { };
                    var namePartsAr = doctor.FullNameAr?.Split('*') ?? new string[] { };

                    // Get document URLs by type
                    var nationalIdDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 1).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var syndicateDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentType?.Name?.Contains("Syndicate") == true).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var licenseDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 3).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var formDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 5).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                    var approvalDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 6).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();

                    return new ZohoDoctorDto
                    {
                        // IDs and Code
                        Id = doctor.Code,
                        DoctorCode = doctor.Code,
                        UserId = doctor.UserId,

                        // Names - English (split by *)
                        DoctorName = doctor.FullName.Replace('*',' '),
                        FullName = doctor.FullName.Replace('*', ' '),
                        FirstName = nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor",
                        MiddleName = nameParts.Length > 1 ? nameParts[1].Trim() : "",
                        LastName = nameParts.Length > 2 ? nameParts[2].Trim() : (nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor"),
                        NickNameEnglish = doctor.NickName,
                        NickName = doctor.NickName,

                        // Names - Arabic (split by *)
                        FullNameAr = doctor.FullNameAr.Replace('*', ' '),
                        FirstNameArabic = namePartsAr.Length > 0 ? namePartsAr[0].Trim() : "",
                        MiddleNameArabic = namePartsAr.Length > 1 ? namePartsAr[1].Trim() : "",
                        LastNameArabic = namePartsAr.Length > 2 ? namePartsAr[2].Trim() : (namePartsAr.Length > 0 ? namePartsAr[0].Trim() : ""),
                        NickNameArabic = doctor.NickNameAr,
                        NickNameAr = doctor.NickNameAr,

                        // Contact Information
                        Mobile = doctor.User?.Phone,
                        PhoneNumber = doctor.User?.Phone,
                        Email = SanitizeEmail(doctor.User?.Email),

                        // Personal Information
                        Salutation = GetSalutation(doctor.GenderId),
                        GenderId = doctor.GenderId,
                        GenderName = doctor.Gender?.Name,
                        GenderNameAlt = !string.IsNullOrWhiteSpace(doctor.Gender?.Name)
                            ? new List<string> { doctor.Gender.Name }
                            : null,
                        Birthday = doctor.Birthday,
                        BirthDay = doctor.Birthday,

                        // Professional Information
                        Description = doctor.DoctorInfo,
                        DoctorInfo = doctor.DoctorInfo,
                        DoctorInfoAr = doctor.DoctorInfoAr,
                        SeniorityLevel = doctor.SeniorityLevel?.Name,
                        SeniorityLevelId = doctor.SeniorityLevelId,
                        SpecializationName = doctor.Specialist?.Name,
                        SpecialityName = doctor.Specialist?.Name,
                        SpecialistId = doctor.SpecialistId,

                        // Subspecialties as comma-separated list
                        Subspecialties = doctor.DoctorSubSpecialists?
                            .Where(ds => ds.SubSpecialist != null)
                            .Select(ds => ds.SubSpecialist.Name)
                            .ToList(),
                        SubSpecialists = string.Join(", ", doctor.DoctorSubSpecialists?
                            .Where(ds => ds.SubSpecialist != null)
                            .Select(ds => ds.SubSpecialist.Name) ?? Enumerable.Empty<string>()),

                        // Certificates as comma-separated list
                        Certificates = string.Join(", ", doctor.DoctorCertificates?
                            .Select(dc => dc.Title) ?? Enumerable.Empty<string>()),

                        // Official Documents
                        NationalId = doctor.NationalId,
                        NationalId2 = doctor.NationalId,
                        SyndicateId = doctor.SyndicateId,
                        SyndicateId2 = doctor.SyndicateId,
                        LicenseNumber = doctor.LicenseNumber,

                        // Nationality
                        NationalityId = doctor.NationalityId,
                        NationalityName = doctor.Nationality?.Name,

                        // Social & Web
                        Website = doctor.Website,
                        FacebookAccount = doctor.FacebookAccount,

                        // Status & Dates
                        DoctorStage = GetDoctorStage(doctor.StatusId),
                        StatusId = doctor.StatusId,
                        ProfileStatus = doctor.ProfileStatus,
                        LastActivityTime = string.IsNullOrEmpty(doctor.Code) ? DateTime.UtcNow : (DateTime?)null,
                        CreatedDate = doctor.CreatedDate,
                        UpdatedDate = doctor.UpdatedDate,

                        // Profile Image
                        Image = !string.IsNullOrEmpty(doctor.Image) ? ImagePathHelper.ToBlobImageUrl(doctor.Image) : null,

                        // Document Images - National ID (2 photos)
                        NationalIdPhoto1 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(0)?.DocumentUrl),
                        NationalIdPhoto2 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(1)?.DocumentUrl),

                        // Document Images - Syndicate ID
                        SyndicateIdPhoto = ImagePathHelper.ToBlobImageUrl(syndicateDocs.FirstOrDefault()?.DocumentUrl),

                        // Document Images - Medical/Clinic License (4 photos)
                        MedicalLicensePhoto1 = licenseDocs.Count > 0 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[0].DocumentUrl), FileName = "License1.jpg" }
                        } : null,
                        MedicalLicensePhoto2 = licenseDocs.Count > 1 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[1].DocumentUrl), FileName = "License2.jpg" }
                        } : null,
                        MedicalLicensePhoto3 = licenseDocs.Count > 2 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[2].DocumentUrl), FileName = "License3.jpg" }
                        } : null,
                        MedicalLicensePhoto4 = licenseDocs.Count > 3 ? new List<ZohoImageUploadDto>
                        {
                            new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[3].DocumentUrl), FileName = "License4.jpg" }
                        } : null,

                        // Document Images - Form and Approval
                        Form = ImagePathHelper.ToBlobImageUrl(formDocs.FirstOrDefault()?.DocumentUrl),
                        Approval = ImagePathHelper.ToBlobImageUrl(approvalDocs.FirstOrDefault()?.DocumentUrl),
                    };
                }).ToList();

                // Zoho API limits: 100 records/request, ~150 requests/minute
                int batchSize = 4000;
                var batches = zohoDoctors.Batch(batchSize);
                int totalBatches = (int)Math.Ceiling((double)zohoDoctors.Count / batchSize);
                int currentBatch = 0;

                foreach (var batch in batches)
                {
                    currentBatch++;
                    var batchList = batch.ToList();
                    try
                    {
                        _logger.LogInformation("📦 Processing batch {Current}/{Total} ({Count} doctors)",
                            currentBatch, totalBatches, batchList.Count);

                        var batchResults = await Task.WhenAll(batchList.Select(d => _zohoCrmService.UpsertDoctorAsync(d)));
                        var result = batchResults.All(r => r);

                        if (result)
                        {
                            successCount += batchList.Count;
                            _logger.LogInformation("✅ Successfully synced batch {Current}/{Total}", currentBatch, totalBatches);
                        }
                        else
                        {
                            failCount += batchList.Count;
                            _logger.LogWarning("⚠️ Failed to sync batch {Current}/{Total}", currentBatch, totalBatches);
                        }

                        // Add delay between batches to avoid rate limiting (except last batch)
                        if (currentBatch < totalBatches)
                        {
                            int delaySeconds = 3;
                            _logger.LogInformation("⏳ Waiting {Seconds}s before next batch to avoid rate limiting...", delaySeconds);
                            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                        }
                    }
                    catch (Exception ex)
                    {
                        failCount += batchList.Count;
                        _logger.LogError(ex, "❌ Error syncing batch {Current}/{Total}", currentBatch, totalBatches);

                        // If rate limit error, wait longer
                        if (ex.Message.Contains("too many requests") || ex.Message.Contains("rate limit"))
                        {
                            _logger.LogWarning("⏸️ Rate limit detected, waiting 60 seconds...");
                            await Task.Delay(TimeSpan.FromSeconds(60));
                        }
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

        /// <summary>
        /// After a profile update: a doctor with no ZohoId is pushed like a new doctor (OnDoctorCreatedAsync),
        /// otherwise updated (OnDoctorEditAsync). Only one of the two runs, so the Contact is upserted once.
        /// Uses a fresh DI scope because the caller does not await it and the request's DbContext may be disposed.
        /// </summary>
        public async Task<bool> OnDoctorProfileUpdatedAsync(int Id)
        {
            if (_serviceScopeFactory == null)
            {
                _logger.LogWarning("CRM sync after profile update skipped for doctor {Id}: no IServiceScopeFactory", Id);
                return false;
            }

            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var provider = scope.ServiceProvider;
                var doctorRepository = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<IRepository<Doctor>>(provider);
                var webhookService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<IDoctorWebhookService>(provider);

                var registrationService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<IZohoRegistrationService>(provider);

                var doctor = await doctorRepository.GetAllAsNoTracking()
                    .Where(d => d.Id == Id)
                    .Select(d => new { d.ZohoId, Phone = d.User != null ? d.User.Phone : null })
                    .FirstOrDefaultAsync();

                if (doctor == null)
                {
                    _logger.LogWarning("CRM sync after profile update skipped: doctor {Id} not found", Id);
                    return false;
                }

                // CustomModule22: look the doctor up by mobile number (whether or not a ZohoId is stored).
                //  - not on Zoho → upload it and save the new record id in Doctor.ZohoId
                //  - on Zoho     → update it and make Doctor.ZohoId point at that record
                var onZoho = string.IsNullOrWhiteSpace(doctor.Phone)
                    ? null
                    : await registrationService.GetDoctorFromZohoByMobileAsync(doctor.Phone);

                string zohoId;
                if (onZoho == null || string.IsNullOrWhiteSpace(onZoho.Id))
                {
                    _logger.LogInformation("Doctor {Id}: mobile {Phone} not found in CustomModule22; uploading", Id, doctor.Phone);
                    // A stored ZohoId here points at a record that is not on Zoho (deleted / wrong org): it is not
                    // sent in the upload (that matches on Code / National_ID / Phone_Number) and gets replaced below.
                    if (!string.IsNullOrWhiteSpace(doctor.ZohoId))
                        _logger.LogWarning("Doctor {Id}: stored ZohoId {ZohoId} is not on Zoho; it will be replaced by the uploaded record's id", Id, doctor.ZohoId);
                    zohoId = await registrationService.SyncDoctorToZohoAndSaveZohoIdAsync(Id);
                }
                else
                {
                    _logger.LogInformation("Doctor {Id}: mobile {Phone} found in CustomModule22 ({ZohoId}); updating", Id, doctor.Phone, onZoho.Id);
                    zohoId = await registrationService.SyncDoctorToZohoAndSaveZohoIdAsync(Id, onZoho.Id);
                }

                var registered = !string.IsNullOrWhiteSpace(zohoId);
                if (!registered)
                    _logger.LogWarning("CustomModule22 sync after profile update failed for doctor {Id}", Id);

                // Contacts: OnDoctorEditAsync upserts (updates, or creates when missing).
                var edited = await webhookService.OnDoctorEditAsync(Id);
                if (!edited)
                    _logger.LogWarning("Contacts sync after profile update failed for doctor {Id}", Id);
                return edited && registered;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CRM sync after profile update failed for doctor {Id}", Id);
                return false;
            }
        }

        /// <summary>Pushes the doctor to Zoho CustomModule22 (ZohoRegistrationService.SyncDoctorsToZohoAsyncId).
        /// Runs in a fresh DI scope: callers fire OnDoctorCreatedAsync without awaiting, so the request's DbContext may already be gone.</summary>
        private async Task<bool> PushDoctorToRegistrationModuleAsync(int doctorId)
        {
            if (_serviceScopeFactory == null)
            {
                _logger.LogWarning("CustomModule22 push skipped for doctor {Id}: no IServiceScopeFactory", doctorId);
                return false;
            }

            try
            {
                using var scope = _serviceScopeFactory.CreateScope();
                var registrationService = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions
                    .GetRequiredService<IZohoRegistrationService>(scope.ServiceProvider);
                var ok = await registrationService.SyncDoctorsToZohoAsyncId(doctorId);
                _logger.LogInformation("CustomModule22 push for doctor {Id}: {Result}", doctorId, ok);
                return ok;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CustomModule22 push failed for doctor {Id}", doctorId);
                return false;
            }
        }

        /// <summary>
        /// Webhook: Doctor Edit/Updated
        /// Updates existing doctor data in Zoho OR creates new if not found (true Upsert)
        /// </summary>
        public async Task<bool> OnDoctorEditAsync(int Id)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            int successCount = 0;
            int failCount = 0;

            try
            {
                _logger.LogInformation("Starting doctor edit/upsert sync to Zoho CRM");

                var doctors = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.SeniorityLevel)
                    .Include(d => d.Specialist)
                    .Include(d => d.Gender)
                    .Include(d => d.Nationality)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .Include(d => d.DoctorSubSpecialists)
                        .ThenInclude(ds => ds.SubSpecialist)
                    .Include(d => d.DoctorCertificates)
                    .Where(d => d.Id == Id)
                    .ToListAsync();

                _logger.LogInformation("Found {Count} doctors to edit/upsert", doctors.Count);

                if (!doctors.Any())
                {
                    _logger.LogWarning("No doctor found with ID {Id}", Id);
                    return false;
                }

                var doctor = doctors.First();

                // Check if doctor has NationalId (required for Zoho sync)
                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId, cannot update in Zoho", doctor.Id);
                    return false;
                }

                // 🔍 Try to find existing Zoho Contact by NationalId
                _logger.LogInformation("🔍 Searching for existing Zoho Contact with NationalId: {NationalId}", doctor.NationalId);
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                // Split full name into parts by asterisk (*)
                var nameParts = doctor.FullName?.Split('*') ?? new string[] { };
                var namePartsAr = doctor.FullNameAr?.Split('*') ?? new string[] { };

                // Get document URLs by type
                var nationalIdDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 1).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var syndicateDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentType?.Name?.Contains("Syndicate") == true).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var licenseDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 3).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var formDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 5).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();
                var approvalDocs = doctor.DoctorDocuments?.Where(d => d.LegalDocumentTypeId == 6).OrderBy(d => d.DocumentOrder).ToList() ?? new List<DoctorDocument>();

                var zohoDoctor = new ZohoDoctorDto
                {
                    // ✅ Use found Zoho Contact ID (if found) OR leave empty to create new
                    Id = !string.IsNullOrWhiteSpace(zohoContactId) ? zohoContactId : null,
                    DoctorCode = doctor.Code,
                    UserId = doctor.UserId,

                    // Names - English (split by *)
                    DoctorName = doctor.FullName.Replace('*', ' '),
                    FullName = doctor.FullName.Replace('*', ' '),
                    FirstName = nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor",
                    MiddleName = nameParts.Length > 1 ? nameParts[1].Trim() : "",
                    LastName = nameParts.Length > 2 ? nameParts[2].Trim() : (nameParts.Length > 0 ? nameParts[0].Trim() : "Doctor"),
                    NickNameEnglish = doctor.NickName,
                    NickName = doctor.NickName,

                    // Names - Arabic (split by *)
                    FullNameAr = doctor.FullNameAr.Replace('*', ' '),
                    FirstNameArabic = namePartsAr.Length > 0 ? namePartsAr[0].Trim() : "",
                    MiddleNameArabic = namePartsAr.Length > 1 ? namePartsAr[1].Trim() : "",
                    LastNameArabic = namePartsAr.Length > 2 ? namePartsAr[2].Trim() : (namePartsAr.Length > 0 ? namePartsAr[0].Trim() : ""),
                    NickNameArabic = doctor.NickNameAr,
                    NickNameAr = doctor.NickNameAr,

                    // Contact Information
                    Mobile = doctor.User?.Phone,
                    PhoneNumber = doctor.User?.Phone,
                    Email = SanitizeEmail(doctor.User?.Email),

                    // Personal Information
                    Salutation = GetSalutation(doctor.GenderId),
                    GenderId = doctor.GenderId,
                    GenderName = doctor.Gender?.Name,
                    GenderNameAlt = !string.IsNullOrWhiteSpace(doctor.Gender?.Name)
                        ? new List<string> { doctor.Gender.Name }
                        : null,
                    Birthday = doctor.Birthday,
                    BirthDay = doctor.Birthday,

                    // Professional Information
                    Description = doctor.DoctorInfo,
                    DoctorInfo = doctor.DoctorInfo,
                    DoctorInfoAr = doctor.DoctorInfoAr,
                    SeniorityLevel = doctor.SeniorityLevel?.Name,
                    SeniorityLevelId = doctor.SeniorityLevelId,
                    SpecializationName = doctor.Specialist?.Name,
                    SpecialityName = doctor.Specialist?.Name,
                    SpecialistId = doctor.SpecialistId,

                    // Subspecialties as comma-separated list
                    Subspecialties = doctor.DoctorSubSpecialists?
                        .Where(ds => ds.SubSpecialist != null)
                        .Select(ds => ds.SubSpecialist.Name)
                        .ToList(),
                    SubSpecialists = string.Join(", ", doctor.DoctorSubSpecialists?
                        .Where(ds => ds.SubSpecialist != null)
                        .Select(ds => ds.SubSpecialist.Name) ?? Enumerable.Empty<string>()),

                    // Certificates as comma-separated list
                    Certificates = string.Join(", ", doctor.DoctorCertificates?
                        .Select(dc => dc.Title) ?? Enumerable.Empty<string>()),

                    // Official Documents
                    NationalId = doctor.NationalId,
                    NationalId2 = doctor.NationalId,
                    SyndicateId = doctor.SyndicateId,
                    SyndicateId2 = doctor.SyndicateId,
                    LicenseNumber = doctor.LicenseNumber,

                    // Nationality
                    NationalityId = doctor.NationalityId,
                    NationalityName = doctor.Nationality?.Name,

                    // Social & Web
                    Website = doctor.Website,
                    FacebookAccount = doctor.FacebookAccount,

                    // Status & Dates
                    DoctorStage = GetDoctorStage(doctor.StatusId),
                    StatusId = doctor.StatusId,
                    ProfileStatus = doctor.ProfileStatus,
                    LastActivityTime = DateTime.UtcNow,
                    CreatedDate = doctor.CreatedDate,
                    UpdatedDate = doctor.UpdatedDate,

                    // Profile Image
                    Image = !string.IsNullOrEmpty(doctor.Image) ? ImagePathHelper.ToBlobImageUrl(doctor.Image) : null,

                    // Document Images - National ID (2 photos)
                    NationalIdPhoto1 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(0)?.DocumentUrl),
                    NationalIdPhoto2 = ImagePathHelper.ToBlobImageUrl(nationalIdDocs.ElementAtOrDefault(1)?.DocumentUrl),

                    // Document Images - Syndicate ID
                    SyndicateIdPhoto = ImagePathHelper.ToBlobImageUrl(syndicateDocs.FirstOrDefault()?.DocumentUrl),

                    // Document Images - Medical/Clinic License (4 photos)
                    MedicalLicensePhoto1 = licenseDocs.Count > 0 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[0].DocumentUrl), FileName = "License1.jpg" }
                    } : null,
                    MedicalLicensePhoto2 = licenseDocs.Count > 1 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[1].DocumentUrl), FileName = "License2.jpg" }
                    } : null,
                    MedicalLicensePhoto3 = licenseDocs.Count > 2 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[2].DocumentUrl), FileName = "License3.jpg" }
                    } : null,
                    MedicalLicensePhoto4 = licenseDocs.Count > 3 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = ImagePathHelper.ToBlobImageUrl(licenseDocs[3].DocumentUrl), FileName = "License4.jpg" }
                    } : null,

                    // Document Images - Form and Approval
                    Form = ImagePathHelper.ToBlobImageUrl(formDocs.FirstOrDefault()?.DocumentUrl),
                    Approval = ImagePathHelper.ToBlobImageUrl(approvalDocs.FirstOrDefault()?.DocumentUrl),
                };

                // ⚡ True Upsert: Update if exists in Zoho, Create if not found
                if (!string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogInformation("📝 Updating existing doctor {DoctorCode} in Zoho Contact {ZohoContactId}",
                        doctor.Code, zohoContactId);
                }
                else
                {
                    _logger.LogInformation("➕ Creating new doctor {DoctorCode} in Zoho (not found by NationalId)",
                        doctor.Code);
                }

                var result = await _zohoCrmService.UpsertDoctorAsync(zohoDoctor);

                if (result)
                {
                    successCount = 1;
                    _logger.LogInformation("✅ Successfully upserted doctor {DoctorCode} in Zoho", doctor.Code);
                }
                else
                {
                    failCount = 1;
                    _logger.LogWarning("⚠️ Failed to upsert doctor {DoctorCode} in Zoho", doctor.Code);
                }

                _logger.LogInformation("Edit/Upsert sync completed. Success: {0}, Failed: {1}", successCount, failCount);
                return successCount > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error during doctor edit/upsert sync to Zoho CRM");
                return false;
            }
        }

       
        /// <summary>
        /// Webhook: Doctor Updated
        /// Syncs updated doctor data to Zoho if already exists there
        /// </summary>
        /// 
        private string ExtractZohoContactIdFromResponse(string responseContent)
        {
            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                {
                    var firstItem = dataArray[0];
                    if (firstItem.TryGetProperty("details", out var details))
                    {
                        if (details.TryGetProperty("id", out var idProp))
                            return idProp.GetString();
                    }
                    if (firstItem.TryGetProperty("id", out var directId))
                        return directId.GetString();
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to extract Zoho Contact ID from response: {Response}", responseContent);
                return null;
            }
        }
        private void ValidateAndSanitizeProductData(ZohoProductDto product)
        {
            if (product == null)
                return;

            // Zoho field length limits
            const int maxEmailLength = 100;

            // ✅ Validate email format - set to null if invalid
            if (!string.IsNullOrWhiteSpace(product.Email))
            {
                // Trim whitespace
                product.Email = product.Email.Trim();

                if (!IsValidEmail(product.Email))
                {
                    _logger.LogWarning("⚠️ Invalid email format for product {ProductCode}: '{Email}'. Setting to null.",
                        product.ProductCode, product.Email);
                    product.Email = null;
                }
                else if (product.Email.Length > maxEmailLength)
                {
                    _logger.LogWarning("⚠️ Email for product {ProductCode} exceeds {MaxLength} chars. Truncating.",
                        product.ProductCode, maxEmailLength);
                    product.Email = product.Email.Substring(0, maxEmailLength);
                }
            }
        }

        /// <summary>True when Zoho rejected the request specifically because the "id" field we sent is invalid
        /// (e.g. the record was deleted in Zoho, or the stored ZohoRecordId is stale/malformed).</summary>
        private static bool IsInvalidIdError(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent) || !responseContent.Contains("INVALID_DATA"))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                    return false;

                foreach (var item in data.EnumerateArray())
                {
                    var code = item.TryGetProperty("code", out var codeEl) ? codeEl.GetString() : null;
                    if (code != "INVALID_DATA") continue;

                    if (item.TryGetProperty("details", out var details) &&
                        details.TryGetProperty("api_name", out var apiNameEl) &&
                        apiNameEl.GetString() == "id")
                    {
                        return true;
                    }
                }
            }
            catch (JsonException)
            {
                // Fall back to a plain substring check if the shape is unexpected
                return responseContent.Contains("\"api_name\":\"id\"");
            }

            return false;
        }

        /// <summary>Reads the Zoho record id Zoho stored the record under from an upsert response.</summary>
        private static string ExtractUpsertedZohoId(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                    return null;

                foreach (var item in data.EnumerateArray())
                {
                    var status = item.TryGetProperty("status", out var statusEl) ? statusEl.GetString() : null;
                    if (status != "success") continue;

                    if (item.TryGetProperty("details", out var details) &&
                        details.TryGetProperty("id", out var idEl))
                    {
                        return idEl.GetString();
                    }
                }
            }
            catch (JsonException)
            {
                return null;
            }

            return null;
        }

        /// <summary>Persists the Zoho record id for the HealthEntity matching this product's code (the HealthEntity's GUID Code),
        /// without needing to load its related collections.</summary>
        private async Task UpdateHealthEntityZohoRecordIdAsync(string productCode, string zohoRecordId)
        {
            if (string.IsNullOrWhiteSpace(productCode) || !Guid.TryParse(productCode, out var code))
                return;

            try
            {
                var entity = await _healthEntityRepository.GetAsync(h => h.Code == code);
                if (entity == null)
                    return;

                entity.ZohoRecordId = zohoRecordId;
                _healthEntityRepository.Update(entity, new System.Linq.Expressions.Expression<Func<HealthEntity, object>>[] { e => e.ZohoRecordId });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "⚠️ Failed to persist ZohoRecordId '{ZohoId}' for HealthEntity with code {Code}", zohoRecordId, productCode);
            }
        }

        public async Task<bool> UpsertProductsBulkAsync(IEnumerable<ZohoProductDto> products)
        {
            if (products == null || !products.Any())
            {
                _logger.LogWarning("UpsertProductsBulkAsync called with empty products");
                return true;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            foreach (var product in products)
            {
                try
                {
                    // ✅ Validate and sanitize product data before sending to Zoho
                    ValidateAndSanitizeProductData(product);

                    // Log email value for debugging
                    _logger.LogInformation("📧 Product {ProductCode} email after validation: '{Email}'",
                        product.ProductCode, product.Email ?? "NULL");

                    // Build explicit field mapping to ensure correct data structure
                    var productData = new Dictionary<string, object>
                    {
                        // Basic Info
                        ["Code"] = product.ProductCode ?? string.Empty,
                        ["Product_Name"] = product.ProductName ?? string.Empty,
                        ["HealthEntity_Name_Arabic"] = product.ProductNameArabic ?? string.Empty,
                        ["Product_Active"] = product.IsActive ?? true,

                        // Location
                        ["Address"] = product.Address ?? string.Empty,
                        ["Street"] = product.Street ?? string.Empty,
                        ["Building_Number"] = product.BuildingNumber ?? string.Empty,
                        ["Floor_Number"] = product.FloorNumber,
                        ["Appartment_Number"] = product.ApartmentNumber ?? string.Empty,
                        ["Area"] = product.Area ?? string.Empty,
                        ["SubArea"] = product.SubArea ?? string.Empty,
                        ["City"] = product.City ?? string.Empty,

                        // Contact
                        ["E_mail"] = !string.IsNullOrWhiteSpace(product.Email) && IsValidEmail(product.Email) ? product.Email : null,
                        ["Phone_Number"] = product.PhoneNumber ?? string.Empty,
                        ["Another_Phone_Number"] = product.AnotherPhoneNumber ?? string.Empty,
                        ["Another_Phone_Number2"] = product.AnotherPhoneNumber2 ?? string.Empty,

                        // Financial
                        ["FixedFee"] = product.FixedFee ?? string.Empty,

                        // Relationships (Lookup and Multi-select)
                        ["Doctor"] = product.Doctor != null && !string.IsNullOrWhiteSpace(product.Doctor.Id)
                            ? new { id = product.Doctor.Id }
                            : null,
                        ["Doctor.National_ID2"] = product.Doctor != null && !string.IsNullOrWhiteSpace(product.Doctor.National_ID2)
                            ? product.Doctor.National_ID2
                            : null,
                        ["Service"] = product.Service ?? new List<string>(),
                        ["Feature"] = product.Features ?? new List<string>(),
                    };

                    // Add ID if exists (for update)
                    bool sentWithId = !string.IsNullOrWhiteSpace(product.Id);
                    if (sentWithId)
                    {
                        productData["id"] = product.Id;
                    }

                    var payload = new
                    {
                        data = new[] { productData },
                        duplicate_check_fields = new[] { "Product_Code" }
                    };
                    var jsonContent = JsonSerializer.Serialize(payload);

                    // Log the email value being sent to Zoho
                    _logger.LogInformation("📧 Sending to Zoho - Product {ProductCode}, E_mail in payload: '{Email}'",
                        product.ProductCode, productData.ContainsKey("E_mail") ? productData["E_mail"] : "NOT_SET");

                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                    var url = BuildApiUrl($"{ProductsEndpoint}/upsert");

                    _logger.LogInformation("📤 Upserting product: {ProductCode} - {ProductName}",
                        product.ProductCode, product.ProductName);

                    var response = await client.PostAsync(url, content);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    // ✅ A stale/invalid ZohoRecordId stored locally makes Zoho reject the whole upsert.
                    // Retry once without "id" so the record is matched/created via duplicate_check_fields instead.
                    if (!response.IsSuccessStatusCode && sentWithId && IsInvalidIdError(responseContent))
                    {
                        _logger.LogWarning("⚠️ Stored ZohoRecordId '{Id}' for product {ProductCode} was rejected by Zoho as invalid. Retrying without id.",
                            product.Id, product.ProductCode);

                        productData.Remove("id");
                        var retryPayload = new
                        {
                            data = new[] { productData },
                            duplicate_check_fields = new[] { "Product_Code" }
                        };
                        var retryContent = new StringContent(JsonSerializer.Serialize(retryPayload), Encoding.UTF8, "application/json");
                        response = await client.PostAsync(url, retryContent);
                        responseContent = await response.Content.ReadAsStringAsync();
                        sentWithId = false;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("❌ Failed to upsert product {ProductCode}. Status: {Status}, Response: {Response}",
                            product.ProductCode, response.StatusCode,
                            responseContent.Length > 500 ? responseContent.Substring(0, 500) + "..." : responseContent);

                        // Check if it's a validation error
                        if (responseContent.Contains("INVALID_DATA"))
                        {
                            throw new ApplicationException($"Zoho validation error for product {product.ProductCode}: {responseContent}");
                        }

                        return false;
                    }

                    _logger.LogInformation("✅ Successfully upserted product: {ProductCode}", product.ProductCode);

                    // Keep the local ZohoRecordId in sync with whatever Zoho actually stored it under
                    // (new record, or the id was corrected by the no-id retry above).
                    var returnedId = ExtractUpsertedZohoId(responseContent);
                    if (!string.IsNullOrWhiteSpace(returnedId) && !string.Equals(returnedId, product.Id, StringComparison.Ordinal))
                    {
                        await UpdateHealthEntityZohoRecordIdAsync(product.ProductCode, returnedId);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error upserting product {ProductCode}", product.ProductCode);
                    throw;
                }
            }

            return true;
        }
        public async Task UploadDoctorImagesAsync(string zohoContactId, ZohoDoctorDto doctor)
        {
            try
            {
                var imagesToUpload = new List<(string Url, string FieldName)>();

                // Profile Image
                if (!string.IsNullOrEmpty(doctor.Image?.ToString()))
                    imagesToUpload.Add((doctor.Image.ToString(), "Record_Image"));

                // National ID Photos
                if (!string.IsNullOrEmpty(doctor.NationalIdPhoto1?.ToString()))
                    imagesToUpload.Add((doctor.NationalIdPhoto1.ToString(), "National_Id_Photo1"));
                if (!string.IsNullOrEmpty(doctor.NationalIdPhoto2?.ToString()))
                    imagesToUpload.Add((doctor.NationalIdPhoto2.ToString(), "National_Id_Photo2"));

                // Syndicate ID Photo
                if (!string.IsNullOrEmpty(doctor.SyndicateIdPhoto?.ToString()))
                    imagesToUpload.Add((doctor.SyndicateIdPhoto.ToString(), "Syndicate_Id_Photo"));

                // Medical License Photos
                if (doctor.MedicalLicensePhoto1 != null && doctor.MedicalLicensePhoto1.Any())
                    imagesToUpload.Add((doctor.MedicalLicensePhoto1.Last().DownloadUrl, "Medical_License_or_Clinic_License_Photo1"));
                if (doctor.MedicalLicensePhoto2 != null && doctor.MedicalLicensePhoto2.Any())
                    imagesToUpload.Add((doctor.MedicalLicensePhoto2.Last().DownloadUrl, "Medical_License_or_Clinic_License_Photo2"));
                if (doctor.MedicalLicensePhoto3 != null && doctor.MedicalLicensePhoto3.Any())
                    imagesToUpload.Add((doctor.MedicalLicensePhoto3.Last().DownloadUrl, "Medical_License_or_Clinic_License_Photo3"));
                if (doctor.MedicalLicensePhoto4 != null && doctor.MedicalLicensePhoto4.Any())
                    imagesToUpload.Add((doctor.MedicalLicensePhoto4.Last().DownloadUrl, "Medical_License_or_Clinic_License_Photo4"));

                // Form and Approval
                if (!string.IsNullOrEmpty(doctor.Form?.ToString()))
                    imagesToUpload.Add((doctor.Form.ToString(), "Form"));
                if (!string.IsNullOrEmpty(doctor.Approval?.ToString()))
                    imagesToUpload.Add((doctor.Approval.ToString(), "Approval"));

                // Upload each image with delay to avoid rate limiting
                int imageCount = 0;
                foreach (var (imageUrl, fieldName) in imagesToUpload)
                {
                    try
                    {
                        await UploadImageAttachmentAsync(zohoContactId, imageUrl, fieldName);
                        imageCount++;
                        _logger.LogInformation("Uploaded {FieldName} ({Current}/{Total}) for doctor {DoctorCode}",
                            fieldName, imageCount, imagesToUpload.Count, doctor.DoctorCode);

                        // Small delay between image uploads (except last one)
                        if (imageCount < imagesToUpload.Count)
                        {
                            await Task.Delay(TimeSpan.FromMilliseconds(500));
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to upload {FieldName} for doctor {DoctorCode}", fieldName, doctor.DoctorCode);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading images for doctor {DoctorCode}", doctor.DoctorCode);
            }
        }
     

        private async Task<(byte[] Bytes, string FileName, string ContentType)> DownloadImageBytesAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return (null, null, null);

            var normalizedUrl = ImagePathHelper.ToBlobImageUrl(imageUrl);
            if (!Uri.TryCreate(normalizedUrl, UriKind.Absolute, out var imageUri))
            {
                _logger.LogWarning("⏭️ Invalid image URL: {Url}", imageUrl);
                return (null, null, null);
            }

            using var imageClient = _httpClientFactory.CreateClient();
            imageClient.Timeout = TimeSpan.FromSeconds(30);

            var response = await imageClient.GetAsync(imageUri, HttpCompletionOption.ResponseHeadersRead);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("⏭️ Failed to download image from blob URL: {Url}, Status: {StatusCode}", normalizedUrl, response.StatusCode);
                return (null, null, null);
            }

            var bytes = await response.Content.ReadAsByteArrayAsync();
            if (bytes == null || bytes.Length == 0)
            {
                _logger.LogWarning("⏭️ Empty image content from URL: {Url}", normalizedUrl);
                return (null, null, null);
            }

            var fileName = Path.GetFileName(imageUri.LocalPath);
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = $"{Guid.NewGuid()}.jpg";

            var contentType = response.Content.Headers.ContentType?.MediaType;
            if (string.IsNullOrWhiteSpace(contentType))
                contentType = GuessContentType(Path.GetExtension(fileName));

            return (bytes, fileName, contentType);
        }
        /// <summary>
        /// Upload a single image to Zoho CRM Attachments (Related List)
        /// Uses the Attachments API to add files to the Attachments tab
        /// </summary>
        private async Task<bool> UploadImageAttachmentAsync(string zohoContactId, string imageUrl, string fieldApiName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl))
                {
                    _logger.LogDebug("⏭️ No image URL for {FieldName}", fieldApiName);
                    return true;
                }

                _logger.LogInformation("📸 Uploading {FieldName} to Attachments for contact {ContactId}", fieldApiName, zohoContactId);

                var (imageBytes, fileName, contentType) = await DownloadImageBytesAsync(imageUrl);
                if (imageBytes == null || imageBytes.Length == 0)
                    return true;

                // Add field name prefix to filename for easy identification in Zoho
                string attachmentFileName = $"{fieldApiName}_{fileName}";

                _logger.LogInformation("📦 File ready - Size: {SizeKB} KB, Type: {ContentType}, Name: {FileName}",
                    imageBytes.Length / 1024, contentType, attachmentFileName);

                using var client = await GetAuthenticatedHttpClientAsync();

                // Upload to Attachments API
                var uploadUrl = BuildApiUrl($"{DoctorsEndpoint}/{zohoContactId}/Attachments");

                using (var form = new MultipartFormDataContent())
                {
                    var fileContent = new ByteArrayContent(imageBytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    form.Add(fileContent, "file", attachmentFileName);

                    _logger.LogInformation("📤 Uploading to Attachments API - File: {FileName}", attachmentFileName);

                    var response = await client.PostAsync(uploadUrl, form);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("✅ Successfully uploaded {FieldName} to Attachments - Response: {Response}",
                            fieldApiName, responseContent.Length > 200 ? responseContent.Substring(0, 200) + "..." : responseContent);
                        return true;
                    }
                    else
                    {
                        _logger.LogWarning("⚠️ Attachment upload failed for {FieldName} - Status: {StatusCode}, Response: {Response}",
                            fieldApiName, response.StatusCode,
                            responseContent.Length > 500 ? responseContent.Substring(0, 500) + "..." : responseContent);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error uploading {FieldName} to Attachments", fieldApiName);
                return false;
            }
        }

        /// <summary>
        /// Guess content type from file extension
        /// </summary>
        public async Task<string> RefreshAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.RefreshAfterRejectionAsync(_lastSharedZohoToken);

            await _tokenLock.WaitAsync();
            try
            {
                _logger.LogInformation("Force refreshing Zoho CRM access token...");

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
        private string GuessContentType(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension)) return "application/octet-stream";

            var ext = extension.ToLowerInvariant();
            if (ext == ".jpg" || ext == ".jpeg") return "image/jpeg";
            if (ext == ".png") return "image/png";
            if (ext == ".gif") return "image/gif";
            if (ext == ".webp") return "image/webp";
            if (ext == ".bmp") return "image/bmp";
            if (ext == ".pdf") return "application/pdf";
            return "application/octet-stream";
        }

        /// <summary>
        /// Upsert HealthEntities (Clinics/Hospitals) to Zoho Products module in bulk
        /// Similar to UpsertDoctorsBulkAsync but for Products module instead of Contacts
        /// </summary>
        public async Task<bool> UpsertHealthEntitiesBulkAsync(IEnumerable<ZohoProductDto> products)
        {
            if (products == null || !products.Any())
            {
                _logger.LogWarning("No health entities provided for bulk upsert");
                return true;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            foreach (var product in products)
            {
                try
                {
                    // Log the Doctor info for debugging
                    if (product.Doctor != null)
                    {
                        _logger.LogInformation("📋 Product {ProductCode}: Doctor={DoctorId}, DoctorName={DoctorName}", 
                            product.ProductCode, product.Doctor.Id ?? "NULL", product.Doctor.Name ?? "N/A");
                    }
                    else
                    {
                        _logger.LogInformation("📋 Product {ProductCode}: No Doctor assigned", product.ProductCode);
                    }

                    var productData = new Dictionary<string, object>
                    {
                        // Basic Info
                        ["Code"] = product.ProductCode ?? string.Empty,
                        ["Product_Name"] = product.ProductName ?? string.Empty,
                        ["HealthEntity_Name_Arabic"] = product.ProductNameArabic ?? string.Empty,
                        ["Product_Active"] = product.IsActive ?? true,

                        // Location
                        ["Address"] = product.Address ?? string.Empty,
                        ["Street"] = product.Street ?? string.Empty,
                        ["Building_Number"] = product.BuildingNumber ?? string.Empty,
                        ["Floor_Number"] = product.FloorNumber,
                        ["Appartment_Number"] = product.ApartmentNumber ?? string.Empty,
                        ["Area"] = product.Area ?? string.Empty,
                        ["SubArea"] = product.SubArea ?? string.Empty,
                        ["City"] = product.City ?? string.Empty,

                        // Contact
                        ["E_mail"] = !string.IsNullOrWhiteSpace(product.Email) && IsValidEmail(product.Email) ? product.Email : null,
                        ["Phone_Number"] = product.PhoneNumber ?? string.Empty,
                        ["Another_Phone_Number"] = product.AnotherPhoneNumber ?? string.Empty,
                        ["Another_Phone_Number2"] = product.AnotherPhoneNumber2 ?? string.Empty,

                        // Financial
                        ["FixedFee"] = product.FixedFee ?? string.Empty,

                        // Relationships (Lookup and Multi-select)
                        // ⚠️ Only include Service and Feature lists
                        ["Service"] = product.Service ?? new List<string>(),
                        ["Feature"] = product.Features ?? new List<string>(),
                    };

                    // 🏥 DOCTOR LOOKUP: Add only if it has a VALID Zoho ID
                    // Never send an empty or whitespace id to Zoho!
                    if (product.Doctor != null && !string.IsNullOrWhiteSpace(product.Doctor.Id))
                    {
                        productData["Doctor"] = new { id = product.Doctor.Id };
                        _logger.LogInformation("👨‍⚕️ Doctor assigned: ID={DoctorId}, Name={DoctorName}", 
                            product.Doctor.Id, product.Doctor.Name ?? "N/A");
                    }
                    else if (product.Doctor != null)
                    {
                        _logger.LogWarning("⚠️ Doctor assigned but has no valid Zoho ID, skipping Doctor field");
                    }

                    // ✅ CRITICAL: Add Zoho Product ID for UPDATE (if exists)
                    // Without this, Zoho will ALWAYS create a new product instead of updating
                    if (!string.IsNullOrWhiteSpace(product.Id))
                    {
                        productData["id"] = product.Id;
                        _logger.LogInformation("🔄 UPDATE mode: Using existing Zoho Product ID: {ZohoId}", product.Id);
                    }
                    else
                    {
                        _logger.LogInformation("➕ CREATE mode: No Zoho Product ID provided, will create new product");
                    }

                    // Remove null values to avoid JSON serialization issues
                    var keysToRemove = productData.Where(x => x.Value == null).Select(x => x.Key).ToList();
                    foreach (var key in keysToRemove)
                    {
                        _logger.LogInformation("🗑️ Removing null field: {FieldName}", key);
                        productData.Remove(key);
                    }

                    // Log Doctor field if present

                    if (productData.ContainsKey("Doctor"))
                    {
                        _logger.LogInformation("📤 Sending Doctor to Zoho: {Doctor}", JsonSerializer.Serialize(productData["Doctor"]));
                    }

                    var requestData = new
                    {
                        data = new[] { productData }
                    };

                    var content = new StringContent(JsonSerializer.Serialize(requestData), Encoding.UTF8, "application/json");
                    var url = BuildApiUrl("Products/upsert");
                    var response = await client.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogError("Failed to upsert health entity {ProductCode}. Status: {StatusCode}, Error: {Error}",
                            product.ProductCode, response.StatusCode, errorContent);

                        throw new ApplicationException($"Zoho Error: {errorContent}");
                    }

                    var responseContent = await response.Content.ReadAsStringAsync();
                    var zohoProductId = ExtractZohoProductIdFromResponse(responseContent);

                    _logger.LogInformation("✅ Successfully upserted health entity {ProductCode} with Zoho ID {ZohoId}", 
                        product.ProductCode, zohoProductId);

                    // Upload images if product ID was retrieved
                    if (!string.IsNullOrEmpty(zohoProductId))
                    {
                        await UploadHealthEntityImagesAsync(zohoProductId, product);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception while upserting health entity {ProductCode}", product.ProductCode);
                    throw;
                }
            }

            return true;
        }
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Trim and check for basic pattern first
            email = email.Trim();

            // Basic regex pattern for email validation
            var emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// Extract Zoho Product ID from upsert response
        /// </summary>
        private string ExtractZohoProductIdFromResponse(string responseContent)
        {
            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                {
                    var firstItem = dataArray[0];
                    if (firstItem.TryGetProperty("details", out var details))
                    {
                        if (details.TryGetProperty("id", out var idProp))
                            return idProp.GetString();
                    }
                    if (firstItem.TryGetProperty("id", out var directId))
                        return directId.GetString();
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to extract Zoho Product ID from response: {Response}", responseContent);
                return null;
            }
        }

        /// <summary>
        /// Upload HealthEntity image/logo to Zoho Products module
        /// </summary>
        private async Task UploadHealthEntityImagesAsync(string zohoProductId, ZohoProductDto product)
        {
            try
            {
                if (product == null || string.IsNullOrWhiteSpace(zohoProductId))
                    return;

                var imagesToUpload = new List<(string Url, string FieldName)>();

                // Logo/Record Image
                if (!string.IsNullOrEmpty(product.RecordImage?.ToString()))
                    imagesToUpload.Add((product.RecordImage.ToString(), "Record_Image"));

                if (!imagesToUpload.Any())
                    return;

                _logger.LogInformation("📸 Uploading {Count} images for HealthEntity {ProductCode}",
                    imagesToUpload.Count, product.ProductCode);

                foreach (var (imageUrl, fieldName) in imagesToUpload)
                {
                    await UploadHealthEntityImageAsync(zohoProductId, imageUrl, fieldName);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading images for health entity {ProductCode}", product.ProductCode);
            }
        }

        /// <summary>
        /// Upload a single image to a HealthEntity product in Zoho
        /// </summary>
        private async Task<bool> UploadHealthEntityImageAsync(string zohoProductId, string imageUrl, string fieldApiName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(imageUrl) || string.IsNullOrWhiteSpace(fieldApiName))
                    return false;

                _logger.LogInformation("📤 Attempting to upload {FieldName} for product {ProductId} from: {Url}",
                    fieldApiName, zohoProductId, imageUrl);

                var (imageBytes, fileName, contentType) = await DownloadImageBytesAsync(imageUrl);
                if (imageBytes == null || imageBytes.Length == 0)
                    return true;
                string attachmentFileName = $"{fieldApiName}_{fileName}";

                _logger.LogInformation("📦 File ready - Size: {SizeKB} KB, Type: {ContentType}, Name: {FileName}",
                    imageBytes.Length / 1024, contentType, attachmentFileName);

                using var client = await GetAuthenticatedHttpClientAsync();
                var uploadUrl = BuildApiUrl($"Products/{zohoProductId}/Attachments");

                using (var form = new MultipartFormDataContent())
                {
                    var fileContent = new ByteArrayContent(imageBytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    form.Add(fileContent, "file", attachmentFileName);

                    _logger.LogInformation("📤 Uploading to Attachments API - File: {FileName}", attachmentFileName);

                    var response = await client.PostAsync(uploadUrl, form);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation("✅ Successfully uploaded {FieldName} to Attachments - Response: {Response}",
                            fieldApiName, responseContent.Length > 200 ? responseContent.Substring(0, 200) + "..." : responseContent);
                        return true;
                    }
                    else
                    {
                        _logger.LogWarning("⚠️ Failed to upload {FieldName} - Status: {StatusCode}, Error: {Error}",
                            fieldApiName, response.StatusCode, responseContent);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception uploading image {FieldName} for product {ProductId}", fieldApiName, zohoProductId);
                return false;
            }
        }

        public async Task OnDoctorUpdatedAsync(Doctor doctor)
        {
            if (doctor == null || string.IsNullOrWhiteSpace(doctor.ZohoId))
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Updated - ID: {DoctorId}, ZohoId: {ZohoId}", doctor.Id, doctor.ZohoId);

                if (doctor.StatusId != 1)
                {
                    _logger.LogDebug("⏭️ Skipping Zoho sync for inactive doctor {DoctorId}", doctor.Id);
                    return;
                }

                _logger.LogInformation("📤 Updating doctor {DoctorId} in Zoho", doctor.Id);
                
                // Map Doctor entity to ZohoDoctorDto with ALL possible fields
                var zohoDoctor = new ZohoDoctorDto
                {
                    // Basic IDs
                    Id = doctor.ZohoId,
                    DoctorCode = doctor.Code,
                    
                    // Names - English
                    DoctorName = doctor.FullName.Replace('*', ' '),
                    FullName = doctor.FullName.Replace('*', ' '),
                    FullNameAlt = doctor.FullName.Replace('*', ' '),
                    FirstName = ExtractFirstName(doctor.FullName),
                    MiddleName = ExtractMiddleName(doctor.FullName),
                    LastName = ExtractLastName(doctor.FullName),
                    NickNameEnglish = doctor.NickName,
                    
                    // Names - Arabic
                    FullNameAr = doctor.FullNameAr.Replace('*', ' '),
                    FullNameArAlt = doctor.FullNameAr.Replace('*', ' '),
                    FirstNameArabic = ExtractFirstName(doctor.FullNameAr),
                    MiddleNameArabic = ExtractMiddleName(doctor.FullNameAr),
                    LastNameArabic = ExtractLastName(doctor.FullNameAr),
                    NickNameArabic = doctor.NickNameAr,
                    
                    // Contact Information
                    Email = SanitizeEmail(doctor.User?.Email),
                    Mobile = NormalizePhone(doctor.User?.Phone),
                    Phone = NormalizePhone(doctor.User?.Phone),
                    
                    // Identity Documents
                    NationalId = doctor.NationalId,
                    NationalId2 = doctor.NationalId,
                    SyndicateId = doctor.SyndicateId,
                    LicenseNumber = doctor.LicenseNumber,
                    
                    // Personal Information
                    Birthday = doctor.Birthday,
                    BirthDay = doctor.Birthday,
                    GenderId = doctor.GenderId,
                    Salutation = GetSalutation(doctor.GenderId),
                    
                    // Professional Information
                    SpecialistId = doctor.SpecialistId,
                    SeniorityLevelId = doctor.SeniorityLevelId,
                    
                    // Media
                    Image = doctor.Image,
                    
                    // Status and Stages
                    DoctorStage = GetDoctorStage(doctor.StatusId),
                    LastActivityTime = DateTime.UtcNow
                };
                
                var success = await _zohoCrmService.UpsertDoctorAsync(zohoDoctor);
                
                if (success)
                {
                    doctor.ZohoLastModifiedUtc = DateTime.UtcNow;
                    _doctorRepository.Update(doctor);
                    
                    _logger.LogInformation("✅ Successfully updated doctor {DoctorId} in Zoho", doctor.Id);
                }
                else
                {
                    _logger.LogWarning("⚠️ Failed to update doctor {DoctorId} in Zoho", doctor.Id);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorUpdatedAsync webhook for doctor {DoctorId}", doctor.Id);
            }
        }

    
        public async Task OnDoctorNationalIdPhoto1CreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Get or create Zoho Contact
                var zohoContactId = await GetOrCreateZohoContactIdAsync(doctor);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ Could not find or create Zoho Contact for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

                // Prepare doctor images
                var nationalIdDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 1)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

      
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                    // National ID Photos
                    NationalIdPhoto1 = nationalIdDocs.ElementAtOrDefault(0)?.DocumentUrl,                 
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        private async Task<string> GetOrCreateZohoContactIdAsync(Doctor doctor)
        {
            var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);
            
            if (string.IsNullOrWhiteSpace(zohoContactId))
            {
                _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}, creating...", doctor.NationalId);
                
                // Create doctor in Zoho
                var created = await OnDoctorCreatedAsync(doctor.Id);
                if (created)
                {
                    // Wait and search again
                    await Task.Delay(2000);
                    zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);
                    
                    if (!string.IsNullOrWhiteSpace(zohoContactId))
                    {
                        _logger.LogInformation("✅ Created doctor in Zoho, ContactId: {ZohoContactId}", zohoContactId);
                    }
                    else
                    {
                        _logger.LogWarning("⚠️ Failed to retrieve Zoho ContactId after creation");
                    }
                }
            }
            
            return zohoContactId;
        }

        public async Task OnDoctorNationalIdPhoto2CreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

                // Prepare doctor images
                var nationalIdDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 1)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

          

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                    // National ID Photos
                    NationalIdPhoto2 = nationalIdDocs.ElementAtOrDefault(1)?.DocumentUrl,                
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorSyndicateIdPhotoCreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

        

                var syndicateDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentType?.Name?.Contains("Syndicate") == true)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

         

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

               
                    // Syndicate ID Photo
                    SyndicateIdPhoto = syndicateDocs.FirstOrDefault()?.DocumentUrl,

                  
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorMedicalLicensePhoto1CreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

            

                var licenseDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 3)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

           

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {                 
                    // Medical License Photos
                    MedicalLicensePhoto1 = licenseDocs.Count > 0 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = licenseDocs[0].DocumentUrl, FileName = "License1.jpg" }
                    } : null,               
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorMedicalLicensePhoto2CreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

          
                var licenseDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 3)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                 
                    MedicalLicensePhoto2 = licenseDocs.Count > 1 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = licenseDocs[1].DocumentUrl, FileName = "License2.jpg" }
                    } : null,
                 
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorMedicalLicensePhoto3CreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

                // Prepare doctor images
          

                var licenseDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 3)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();


                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                
              
                    MedicalLicensePhoto3 = licenseDocs.Count > 2 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = licenseDocs[2].DocumentUrl, FileName = "License3.jpg" }
                    } : null,
                    MedicalLicensePhoto4 = licenseDocs.Count > 3 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = licenseDocs[3].DocumentUrl, FileName = "License4.jpg" }
                    } : null,

                
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorMedicalLicensePhoto4CreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

             

                var licenseDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 3)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

          

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                  
                    MedicalLicensePhoto4 = licenseDocs.Count > 3 ? new List<ZohoImageUploadDto>
                    {
                        new ZohoImageUploadDto { DownloadUrl = licenseDocs[3].DocumentUrl, FileName = "License4.jpg" }
                    } : null,

             
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorFormCreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

            

                var formDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 5)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                    // National ID Photos
                   
                    // Form and Approval
                    Form = formDocs.FirstOrDefault()?.DocumentUrl,
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        public async Task OnDoctorApprovalCreatedAsync(DoctorDocument document)
        {
            if (document == null)
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Created - DocId: {DocId}, DoctorId: {DoctorId}",
                    document.Id, document.DoctorId);

                // Get doctor with all related data including documents
                var doctor = await _doctorRepository.GetAllAsNoTracking()
                    .Include(d => d.User)
                    .Include(d => d.DoctorDocuments)
                        .ThenInclude(dd => dd.LegalDocumentType)
                    .FirstOrDefaultAsync(d => d.Id == document.DoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("⏭️ Doctor not found for document {DocId}", document.Id);
                    return;
                }

                if (string.IsNullOrWhiteSpace(doctor.NationalId))
                {
                    _logger.LogWarning("⏭️ Doctor {DoctorId} has no NationalId", doctor.Id);
                    return;
                }

                _logger.LogInformation("🔍 Searching Zoho for doctor with NationalId: {NationalId}", doctor.NationalId);

                // Search for Zoho Contact by NationalId
                var zohoContactId = await SearchZohoContactByNationalIdAsync(doctor.NationalId);

                if (string.IsNullOrWhiteSpace(zohoContactId))
                {
                    _logger.LogWarning("⏭️ No Zoho Contact found for NationalId: {NationalId}", doctor.NationalId);
                    return;
                }

                _logger.LogInformation("✅ Found Zoho Contact: {ZohoContactId} for NationalId: {NationalId}",
                    zohoContactId, doctor.NationalId);

           

                var approvalDocs = doctor.DoctorDocuments?
                    .Where(d => d.LegalDocumentTypeId == 6)
                    .OrderBy(d => d.DocumentOrder)
                    .ToList() ?? new List<DoctorDocument>();

                // Create DTO with images
                var zohoDoctor = new ZohoDoctorDto
                {
                    DoctorCode = doctor.Code,
                    Image = doctor.Image,

                
                    Approval = approvalDocs.FirstOrDefault()?.DocumentUrl
                };

                // Upload all images to Zoho Contact
                _logger.LogInformation("📤 Uploading images for doctor {DoctorCode} to Zoho Contact {ZohoContactId}",
                    doctor.Code, zohoContactId);

                await UploadDoctorImagesAsync(zohoContactId, zohoDoctor);

                _logger.LogInformation("✅ Successfully uploaded images for doctor {DoctorCode}", doctor.Code);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentCreatedAsync webhook for document {DocId}", document.Id);
            }
        }

        /// <summary>
        /// Search Zoho CRM for Contact by NationalId
        /// Returns Zoho Contact ID if found, null otherwise
        /// </summary>
        private async Task<string> SearchZohoContactByNationalIdAsync(string nationalId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nationalId))
                    return null;

                using var client = await GetAuthenticatedHttpClientAsync();

                // Use Search API instead of COQL (requires ZohoCRM.modules.contacts.READ scope)
                var searchUrl = BuildApiUrl($"Contacts/search?criteria=(National_ID2:equals:{nationalId})");

                _logger.LogInformation("🔍 Searching Zoho for NationalId: {NationalId}", nationalId);

                var response = await client.GetAsync(searchUrl);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("⚠️ Zoho search failed - Status: {StatusCode}, Response: {Response}",
                        response.StatusCode, responseContent);
                    return null;
                }

                // Parse response to extract Contact ID
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && 
                    dataArray.ValueKind == JsonValueKind.Array && 
                    dataArray.GetArrayLength() > 0)
                {
                    var firstContact = dataArray[0];
                    if (firstContact.TryGetProperty("id", out var idProp))
                    {
                        var contactId = idProp.GetString();
                        _logger.LogInformation("✅ Found Zoho Contact ID: {ContactId}", contactId);
                        return contactId;
                    }
                }

                _logger.LogInformation("ℹ️ No Zoho Contact found for NationalId: {NationalId}", nationalId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error searching Zoho by NationalId: {NationalId}", nationalId);
                return null;
            }
        }

        /// <summary>
        /// Webhook: Doctor Document Deleted
        /// Removes attachment from doctor's Zoho record (if API supports it)
        /// </summary>
        public async Task OnDoctorDocumentDeletedAsync(string doctorZohoId, string documentUrl)
        {
            if (string.IsNullOrWhiteSpace(doctorZohoId) || string.IsNullOrWhiteSpace(documentUrl))
                return;

            try
            {
                _logger.LogInformation("🪝 Webhook triggered: Doctor Document Deleted - ZohoId: {ZohoId}, URL: {URL}", 
                    doctorZohoId, documentUrl);

                // Note: Zoho doesn't have a direct API to delete specific attachments
                // You would need to implement this via manual deletion or custom logic
                // For now, just log the event
                
                _logger.LogInformation("⚠️ Document deleted. Manual removal from Zoho may be needed. ZohoId: {ZohoId}", doctorZohoId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorDocumentDeletedAsync webhook");
            }
        }

        // ===================== Helper Methods =====================

        /// <summary>
        /// Validate and sanitize email for Zoho API
        /// Returns null if email is empty or invalid
        /// </summary>
        private string SanitizeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            email = email.Trim();
            
            // Basic email validation
            if (!email.Contains("@") || email.Length < 5)
                return null;

            // Check for valid format
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Truncate string to maximum length for Zoho fields
        /// Returns empty string if input is null
        /// </summary>
        private string TruncateString(string input, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            if (input.Length <= maxLength)
                return input;

            _logger.LogWarning("Truncating field value from {Original} to {Max} characters", input.Length, maxLength);
            return input.Substring(0, maxLength);
        }

        /// <summary>
        /// Normalize phone number to Egyptian format
        /// Converts various formats to 01X format
        /// </summary>
        private string NormalizePhone(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var digits = new string(input.Where(c => char.IsDigit(c)).ToArray());

            // Normalize Egyptian numbers: strip country code and ensure 11 digits starting with 0
            if (digits.StartsWith("0020") && digits.Length == 13)
                digits = digits.Substring(3); // drop 002, becomes 10 digits
            else if (digits.StartsWith("20") && digits.Length == 12)
                digits = digits.Substring(2); // drop 20, becomes 10 digits

            // If 10 digits and starts with 1, add leading 0
            if (digits.Length == 10 && digits.StartsWith("1"))
                digits = "0" + digits;

            // If 10 digits and starts with 0, it's missing a digit - assume it should be 01X instead of 0X
            if (digits.Length == 10 && digits.StartsWith("0") && !digits.StartsWith("01"))
            {
                digits = "01" + digits.Substring(1);
            }

            return digits;
        }

        /// <summary>
        /// Get salutation based on gender
        /// </summary>
        private string GetSalutation(int genderId)
        {
            return genderId == 1 ? "Mr." : genderId == 2 ? "Ms." : "Dr.";
        }

        /// <summary>
        /// Map doctor profile status to Zoho stage
        /// </summary>
        private string GetDoctorStage(int profileStatus)
        {
            return profileStatus switch
            {
                4 => "In Review/في المراجعة",
                2 => "Rejected/مرفوض",
                3 => "In Active/غير مفعل",
                1 => "Approved/الموافقة",
                _ => "-None-"
            };
        }

        /// <summary>
        /// Extract first name from full name (before first *)
        /// </summary>
        private string ExtractFirstName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return null;

            var parts = fullName.Split('*');
            return parts.Length > 0 ? parts[0].Trim() : fullName;
        }

        /// <summary>
        /// Extract middle name from full name (between first * and second *)
        /// </summary>
        private string ExtractMiddleName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return null;

            var parts = fullName.Split('*');
            return parts.Length > 1 ? parts[1].Trim() : null;
        }

        /// <summary>
        /// Extract last name from full name (after second *)
        /// </summary>
        private string ExtractLastName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return null;

            var parts = fullName.Split('*');
            return parts.Length > 2 ? parts[2].Trim() : (parts.Length > 1 ? parts[1].Trim() : null);
        }

        /// <summary>
        /// Map HealthEntity to ZohoProductDto
        /// Simplified version - focuses on core fields for Product upsert
        /// </summary>
        private async Task<ZohoProductDto> MapHealthEntityToZohoProduct(HealthEntity healthEntity)
        {
            try
            {
                if (healthEntity == null)
                    return new ZohoProductDto { ProductName = "Error: Null entity" };

                _logger.LogDebug("📍 Mapping HealthEntity {HealthEntityId}: Name={Name}, Address={Address}, City={City}, Area={Area}, SubArea={SubArea}",
                    healthEntity.Id, healthEntity.Name, healthEntity.Address, healthEntity.City?.Name, healthEntity.Area?.Name, healthEntity.SubArea?.NameEn);

                // Get phones safely with null checks
                var phones = new List<HealthEntityPhone>();
                if (healthEntity.HealthEntityPhones != null)
                {
                    phones = healthEntity.HealthEntityPhones
                        .Where(p => p != null)
                        .OrderBy(p => p.Id)
                        .ToList();
                }

                // Collect all active doctors keyed by NationalId (preferred) and pick a preferred one for the main lookup
                string doctorZohoId = null;
                string doctorNationalId = null;
                List<ZohoLookupDto> doctorLookups = null;

                if (healthEntity.HealthEntityDoctors != null && healthEntity.HealthEntityDoctors.Any())
                {
                    var activeDoctors = healthEntity.HealthEntityDoctors
                        .Where(d => d != null && !d.Inactive && d.Doctor != null)
                        .Select(d => d.Doctor)
                        .ToList();


                    doctorLookups = new List<ZohoLookupDto>();

                    foreach (var doc in activeDoctors)
                    {
                        if (string.IsNullOrWhiteSpace(doc.NationalId))
                        {
                            _logger.LogWarning("⚠️ Doctor {DoctorId} '{DoctorName}' has no NationalId - skipping from health entity lookups",
                                doc.Id, doc.FullName);
                            continue;
                        }

                        var nationalId = doc.NationalId.Trim();

                        // احصل على ZohoId بالبحث عن NationalId
                        var zohoId = await SearchZohoContactByNationalIdAsync(nationalId);

                        doctorLookups.Add(new ZohoLookupDto
                        {
                            Id = zohoId?.Trim(),
                            National_ID2 = nationalId,
                            Name = doc.FullName
                        });
                    }

                    // إزالة التكرار حسب NationalId
                    doctorLookups = doctorLookups
                        .Where(l => !string.IsNullOrWhiteSpace(l.National_ID2))
                        .GroupBy(l => l.National_ID2)
                        .Select(g => g.First())
                        .ToList();

                    // الأفضلية: من لديه NationalId وبجانبه ZohoId، ثم أي NationalId
                    var preferredDoctor = doctorLookups
                        ?.OrderByDescending(d => !string.IsNullOrWhiteSpace(d.Id))
                        .FirstOrDefault();

                    if (preferredDoctor != null)
                    {
                        doctorZohoId = preferredDoctor.Id;
                        doctorNationalId = preferredDoctor.National_ID2;
                    }
                }

                // Get services safely
                var services = new List<string>();
                if (healthEntity.HealthEntityServices != null)
                {
                    services = healthEntity.HealthEntityServices
                        .Where(s => s != null && s.ClinicService != null)
                        .Select(s => s.ClinicService.Name)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList();
                }

                // Get features safely
                var features = new List<string>();
                if (healthEntity.HealthEntityFeatures != null)
                {
                    features = healthEntity.HealthEntityFeatures
                        .Where(f => f != null && f.Feature != null)
                        .Select(f => f.Feature.Name)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList();
                }

                var product = new ZohoProductDto
                {
                    // Use existing ZohoRecordId for update, null for create
                    Id = healthEntity.ZohoRecordId,

                    // Basic Info
                    ProductCode = healthEntity.Code.ToString(),
                    ProductName = healthEntity.Name ?? string.Empty,
                    ProductNameArabic = healthEntity.NameAr,
                    Email = SanitizeEmail(healthEntity.Email),
                    IsActive = !healthEntity.Inactive,

                    // Location
                    Address = healthEntity.Address,
                    Street = healthEntity.Street,
                    BuildingNumber = healthEntity.BlockNo,
                    FloorNumber = healthEntity.FloorNo,
                    ApartmentNumber = healthEntity.ApartmentNo,
                    Area = healthEntity.Area?.Name,
                    City = healthEntity.City?.Name,
                    SubArea = healthEntity.SubArea?.NameEn,

                    // Financial
                    FixedFee = healthEntity.FixedFee?.ToString(),

                    // Image (will be uploaded separately if needed)
                    RecordImage = healthEntity.Logo,

                    // Phone Numbers
                    PhoneNumber = phones.ElementAtOrDefault(0)?.Phone,
                    AnotherPhoneNumber = phones.ElementAtOrDefault(1)?.Phone,
                    AnotherPhoneNumber2 = phones.ElementAtOrDefault(2)?.Phone,

                    // Relationships
                    Doctor = new ZohoLookupDto { Id = doctorZohoId, National_ID2 = doctorNationalId },
                    ConnectedTo = doctorLookups,
                    Service = services,
                    Features = features
                };

                _logger.LogDebug("✅ Successfully mapped HealthEntity {HealthEntityId} - Mapped Address={Address}, City={City}, Area={Area}, SubArea={SubArea}",
                    healthEntity.Id, product.Address, product.City, product.Area, product.SubArea);
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error mapping HealthEntity to ZohoProductDto: {Message}", ex.Message);
                // Return empty product to avoid stopping the sync
                return new ZohoProductDto { ProductName = "Error mapping entity" };
            }
        }
    }
}
