using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using SalamTech.DTO.ZohoCRM;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SalamTech.BLL.Interfaces;
using SalamTech.BLL.Extensions;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.Repositroy.Base;
using Helper.Secuirty;

namespace SalamTech.BLL.Services
{
    public class PolyClinicService : IPolyClinicService
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly ILogger<PolyClinicService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;
        private readonly IUserBLL _userBLL;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<SalamTech.Core.Entities.User> _userRepository;
        private readonly IRepository<Poly_owner> _polyOwnerRepository;
        private readonly IRepository<Poly_info> _polyInfoRepository;
        private readonly IConfiguration _configuration;

        private static string _sharedAccessToken;
        private static DateTime _sharedTokenExpiryTime;
        private static readonly SemaphoreSlim _sharedTokenRefreshSemaphore = new SemaphoreSlim(1, 1);
        private static DateTime _sharedLastTokenRefreshTime = DateTime.MinValue;

        private const string DefaultPolyClinicModule = "CustomModule1";
        private const string PolyClinicFields =
            "id,Code,Name,Full_NameAr,Title_In_English,Title_In_Arabic," +
            "National_ID,National_ID_Owner,National_ID_Owner1," +
            "Mobile_2,PolyPhone,UserPhone,UserEmail,PolyEmail,Password," +
            "Commercial_register_number,Tax_identification_number," +
            // File/Image uploads
            "FrontPhoto,BackPhoto," +
            "FrontNationalIdImage,BackNationalIdImage," +
            "Front_National_ID_Owner,Back_National_ID_Owner," +
            "Tax_identification_Photo,Commercial_register_Photo," +
            "Record_Image,National_ID_Owner1," +
            "StatusPoly";
        private static string _resolvedPolyClinicModule;

        public PolyClinicService(
            ILogger<PolyClinicService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IUserBLL userBLL,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork,
            IRepository<SalamTech.Core.Entities.User> userRepository,
            IRepository<Poly_owner> polyOwnerRepository,
            IRepository<Poly_info> polyInfoRepository,
            IConfiguration configuration
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _userBLL = userBLL;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
            _polyOwnerRepository = polyOwnerRepository;
            _polyInfoRepository = polyInfoRepository;
            _configuration = configuration;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.GetAccessTokenAsync();

            // ✅ Quick check without lock - if token is still valid, return immediately
            if (!string.IsNullOrEmpty(_sharedAccessToken) && _sharedTokenExpiryTime > DateTime.UtcNow.AddMinutes(10))
                return _sharedAccessToken;

            // 🔒 Use semaphore to prevent multiple concurrent refresh requests
            await _sharedTokenRefreshSemaphore.WaitAsync();
            try
            {
                // ✅ Double-check after acquiring lock (another thread might have refreshed it)
                if (!string.IsNullOrEmpty(_sharedAccessToken) && _sharedTokenExpiryTime > DateTime.UtcNow.AddMinutes(10))
                    return _sharedAccessToken;

                // ⏱️ Rate limiting for token refresh (minimum 2 seconds between refreshes)
                var timeSinceLastRefresh = DateTime.UtcNow - _sharedLastTokenRefreshTime;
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

                async Task<(bool ok, string body, System.Net.HttpStatusCode status)> SendRefreshAsync()
                {
                    var resp = await client.PostAsync(_zohoSettings.AuthUrl, new FormUrlEncodedContent(request));
                    var body = await resp.Content.ReadAsStringAsync();
                    return (resp.IsSuccessStatusCode, body, resp.StatusCode);
                }

                var (ok, responseContent, status) = await SendRefreshAsync();

                // Zoho sometimes returns 400 with: "You have made too many requests continuously"
                if (!ok && IsZohoTokenRateLimit(responseContent))
                {
                    var backoff = TimeSpan.FromSeconds(30);
                    _logger.LogWarning("Zoho token endpoint rate limited (too many requests). Backing off {Seconds}s then retrying once.", backoff.TotalSeconds);
                    await Task.Delay(backoff);
                    (ok, responseContent, status) = await SendRefreshAsync();
                }

                if (!ok)
                    throw new Exception($"Failed to refresh token. Status: {status}, Body: {responseContent}");

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(responseContent, options);

                _sharedAccessToken = tokenResponse.AccessToken;
                _sharedTokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn);
                _sharedLastTokenRefreshTime = DateTime.UtcNow;

                _logger.LogInformation("✅ Successfully refreshed Zoho access token. Expires in: {ExpiresIn} seconds", tokenResponse.ExpiresIn);
                return _sharedAccessToken;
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
                _sharedTokenRefreshSemaphore.Release();
            }
        }

        private static bool IsZohoTokenRateLimit(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.ValueKind != JsonValueKind.Object)
                    return false;

                if (doc.RootElement.TryGetProperty("error_description", out var desc) && desc.ValueKind == JsonValueKind.String)
                {
                    var s = desc.GetString();
                    return !string.IsNullOrWhiteSpace(s) && s.Contains("too many requests", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch
            {
                // ignore
            }

            return responseContent.Contains("too many requests", StringComparison.OrdinalIgnoreCase);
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

        private static bool IsInvalidModuleResponse(HttpResponseMessage response, string responseContent)
        {
            if (response == null)
                return false;

            if ((int)response.StatusCode != 400)
                return false;

            return !string.IsNullOrWhiteSpace(responseContent)
                   && responseContent.Contains("INVALID_MODULE", StringComparison.OrdinalIgnoreCase);
        }

        private List<string> GetPolyClinicModuleCandidates()
        {
            var candidates = new List<string>
            {
                DefaultPolyClinicModule,
                "PolyClinic",
                "Poly_Clinic",
                "Polyclinic"
            };

            return candidates
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private async Task<string> ResolvePolyClinicModuleAsync(HttpClient client, bool forceRefresh = false)
        {
            if (!forceRefresh && !string.IsNullOrWhiteSpace(_resolvedPolyClinicModule))
                return _resolvedPolyClinicModule;

            try
            {
                var url = BuildApiUrl("settings/modules");
                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to read Zoho modules list. Status: {Status}. Falling back to {FallbackModule}",
                        response.StatusCode, DefaultPolyClinicModule);
                    return _resolvedPolyClinicModule = DefaultPolyClinicModule;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var modulesResponse = JsonSerializer.Deserialize<ZohoModulesResponse>(responseContent, options);
                var modules = modulesResponse?.Modules ?? new List<ZohoModuleItem>();
                var candidates = GetPolyClinicModuleCandidates();

                var exact = modules.FirstOrDefault(m =>
                    !string.IsNullOrWhiteSpace(m.ApiName)
                    && candidates.Contains(m.ApiName, StringComparer.OrdinalIgnoreCase));

                if (exact != null)
                {
                    _resolvedPolyClinicModule = exact.ApiName;
                    _logger.LogInformation("Resolved PolyClinic Zoho module: {Module}", _resolvedPolyClinicModule);
                    return _resolvedPolyClinicModule;
                }

                var polyByLabel = modules.FirstOrDefault(m =>
                {
                    var text = $"{m.ModuleName} {m.SingularLabel} {m.PluralLabel} {m.ApiName}";
                    return !string.IsNullOrWhiteSpace(text)
                           && text.Contains("poly", StringComparison.OrdinalIgnoreCase)
                           && text.Contains("clinic", StringComparison.OrdinalIgnoreCase);
                });

                if (polyByLabel != null && !string.IsNullOrWhiteSpace(polyByLabel.ApiName))
                {
                    _resolvedPolyClinicModule = polyByLabel.ApiName;
                    _logger.LogInformation("Resolved PolyClinic module by label/name: {Module}", _resolvedPolyClinicModule);
                    return _resolvedPolyClinicModule;
                }

                _resolvedPolyClinicModule = DefaultPolyClinicModule;
                return _resolvedPolyClinicModule;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error resolving PolyClinic module; fallback to {FallbackModule}", DefaultPolyClinicModule);
                return _resolvedPolyClinicModule = DefaultPolyClinicModule;
            }
        }

        public async Task<IEnumerable<ZohoPolyClinicDto>> GetAllPolyClinicsAsync()
        {
            var records = new List<ZohoPolyClinicDto>();

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var module = await ResolvePolyClinicModuleAsync(client);
                string pageToken = null;
                bool moreRecords = true;

                while (moreRecords)
                {
                    var url = BuildApiUrl($"{module}?per_page=200&fields={Uri.EscapeDataString(PolyClinicFields)}" +
                                          (pageToken != null ? $"&page_token={Uri.EscapeDataString(pageToken)}" : ""));

                    var response = await client.GetAsync(url);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (IsInvalidModuleResponse(response, responseContent))
                    {
                        var refreshedModule = await ResolvePolyClinicModuleAsync(client, true);
                        if (!string.Equals(refreshedModule, module, StringComparison.OrdinalIgnoreCase))
                        {
                            module = refreshedModule;
                            url = BuildApiUrl($"{module}?per_page=200&fields={Uri.EscapeDataString(PolyClinicFields)}" +
                                              (pageToken != null ? $"&page_token={Uri.EscapeDataString(pageToken)}" : ""));
                            response = await client.GetAsync(url);
                            responseContent = await response.Content.ReadAsStringAsync();
                        }
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogError("Failed to fetch PolyClinic list from Zoho. Status: {Status}, Body: {Body}",
                            response.StatusCode,
                            string.IsNullOrWhiteSpace(responseContent) ? "<empty>" : (responseContent.Length > 800 ? responseContent.Substring(0, 800) + "..." : responseContent));
                        break;
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                    var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPolyClinicDto>>(responseContent, options);

                    if (result?.Data != null && result.Data.Any())
                    {
                        records.AddRange(result.Data.Where(d => d != null));
                    }

                    pageToken = result?.Info?.NextPageToken;
                    moreRecords = result?.Info?.MoreRecords ?? false;
                }

                return records;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all PolyClinic records from Zoho");
                return new List<ZohoPolyClinicDto>();
            }
        }

        public async Task<ZohoPolyClinicDto> GetPolyClinicAsync(string zohoId = null, string code = null)
        {
            if (!string.IsNullOrWhiteSpace(zohoId))
                return await GetPolyClinicByZohoIdAsync(zohoId);

            if (!string.IsNullOrWhiteSpace(code))
                return await GetPolyClinicByCodeAsync(code);

            _logger.LogWarning("GetPolyClinicAsync called without zohoId or code");
            return null;
        }

        public async Task<ZohoPolyClinicDto> GetPolyClinicByZohoIdAsync(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                _logger.LogWarning("GetPolyClinicByZohoIdAsync called with empty zohoId");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var module = await ResolvePolyClinicModuleAsync(client);
                var url = BuildApiUrl($"{module}/{zohoId}?fields={Uri.EscapeDataString(PolyClinicFields)}");
                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (IsInvalidModuleResponse(response, responseContent))
                {
                    var refreshedModule = await ResolvePolyClinicModuleAsync(client, true);
                    if (!string.Equals(refreshedModule, module, StringComparison.OrdinalIgnoreCase))
                    {
                        module = refreshedModule;
                        url = BuildApiUrl($"{module}/{zohoId}?fields={Uri.EscapeDataString(PolyClinicFields)}");
                        response = await client.GetAsync(url);
                        responseContent = await response.Content.ReadAsStringAsync();
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch PolyClinic by ZohoId. ZohoId: {ZohoId}, Status: {Status}, Body: {Body}",
                        zohoId,
                        response.StatusCode,
                        string.IsNullOrWhiteSpace(responseContent) ? "<empty>" : responseContent);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPolyClinicDto>>(responseContent, options);
                return result?.Data?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching PolyClinic by ZohoId: {ZohoId}", zohoId);
                throw; // surface the real error instead of returning null (misleading 404)
            }
        }

        public async Task<ZohoPolyClinicDto> GetPolyClinicByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                _logger.LogWarning("GetPolyClinicByCodeAsync called with empty code");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var module = await ResolvePolyClinicModuleAsync(client);
                var criteria = $"(Code:equals:{code})";
                var url = BuildApiUrl($"{module}/search?criteria={Uri.EscapeDataString(criteria)}&fields={Uri.EscapeDataString(PolyClinicFields)}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (IsInvalidModuleResponse(response, responseContent))
                {
                    var refreshedModule = await ResolvePolyClinicModuleAsync(client, true);
                    if (!string.Equals(refreshedModule, module, StringComparison.OrdinalIgnoreCase))
                    {
                        module = refreshedModule;
                        url = BuildApiUrl($"{module}/search?criteria={Uri.EscapeDataString(criteria)}&fields={Uri.EscapeDataString(PolyClinicFields)}");
                        response = await client.GetAsync(url);
                        responseContent = await response.Content.ReadAsStringAsync();
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch PolyClinic by Code. Code: {Code}, Status: {Status}", code, response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoPolyClinicDto>>(responseContent, options);
                return result?.Data?.FirstOrDefault();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching PolyClinic by Code: {Code}", code);
                return null;
            }
        }

        public async Task<PolyClinicCreateResultDto> CreatePolyClinicFromZohoAsync(string zohoId = null, string code = null)
        {
            var record = await GetPolyClinicAsync(zohoId, code);
            if (record == null)
            {
                _logger.LogWarning("CreatePolyClinicFromZohoAsync: Zoho record not found. ZohoId={ZohoId}, Code={Code}", zohoId, code);
                return null;
            }

            try
            {
                var userPhone = FirstNonEmpty(record.UserPhone, record.PolyPhone, record.Mobile2);
                var userEmail = FirstNonEmpty(record.UserEmail, record.PolyEmail);
                var userName = ResolveFirstName(record);
                var password = string.IsNullOrWhiteSpace(record.Password) ? GenerateTempPassword() : record.Password;

                if (string.IsNullOrWhiteSpace(userPhone))
                    throw new Exception("UserPhone is required to create User for PolyClinic.");

                var codeGuid = TryParseGuid(record.Code) ?? TryParseGuid(code);
                var info = await _polyInfoRepository.GetAsync(x => x.ZohoId == record.Id);
                if (info == null && codeGuid.HasValue)
                {
                    info = await _polyInfoRepository.GetAsync(x => x.Code == codeGuid.Value);
                }

                Poly_owner owner = null;
                SalamTech.Core.Entities.User user = null;

                if (info != null)
                {
                    owner = await _polyOwnerRepository.GetByIdAsync(info.OwnerID);
                    if (owner != null)
                    {
                        user = await _userRepository.GetByIdAsync(owner.UserID);
                    }
                }

                if (owner == null && user == null)
                {
                    user = await _userRepository.GetAsync(x => x.Phone == userPhone && x.UserTypeId == 4);
                    if (user != null)
                    {
                        owner = await _polyOwnerRepository.GetAsync(x => x.UserID == user.Id);
                    }
                }

                if (user == null)
                {
                    var createUserResponse = await _userBLL.Create(new CreateUserDto
                    {
                        Name = userName,
                        Phone = userPhone,
                        Email = userEmail,
                        Password = password,
                        UserTypeId = 4
                    }, true);

                    if (createUserResponse == null || !createUserResponse.Success || createUserResponse.Data == null)
                    {
                        var message = createUserResponse?.Message ?? "Failed to create/find User for PolyClinic";
                        throw new Exception(message);
                    }

                    user = await _userRepository.GetByIdAsync(createUserResponse.Data.Id);
                    if (user == null)
                        throw new Exception("Created User not found after create operation.");
                }

                user.Name = userName;
                user.Phone = userPhone;
                if (!string.IsNullOrWhiteSpace(userEmail))
                    user.Email = userEmail;
                user.UserTypeId = 4;
                user.Inactive = false;
                if (!string.IsNullOrWhiteSpace(password))
                    user.Password = _passwordHasher.HashPassword(password);

                var userId = user.Id;
                if (owner == null)
                    owner = await _polyOwnerRepository.GetAsync(x => x.UserID == userId);

                var downloadedImages = await DownloadPolyClinicFileUploadsAsync(record);

                if (owner == null)
                {
                    owner = new Poly_owner
                    {
                        UserID = userId,
                        UserType = 4,
                        Name = record.FullName,
                        NameAr = record.FullNameAr,
                        IdNumber = record.NationalIdAdmin,
                        Email = FirstNonEmpty(record.UserEmail, record.PolyEmail),
                        Phone = record.PolyPhone,
                        Mobile1 = record.Mobile2,
                        Mobile2 = record.Mobile2,
                        IdImageFront = FirstNonEmpty(
                            GetImagePath(downloadedImages, "Front_National_ID_Owner"),
                            GetImagePath(downloadedImages, "FrontNationalIdImage"),
                            GetImagePath(downloadedImages, "National_ID_Owner1")),
                        IdImageBack = FirstNonEmpty(
                            GetImagePath(downloadedImages, "Back_National_ID_Owner"),
                            GetImagePath(downloadedImages, "BackNationalIdImage")),
                        Inactive = false,
                        IsDeleted = false
                    };

                    await _polyOwnerRepository.AddAsync(owner);
                }
                else
                {
                    owner.Name = record.FullName;
                    owner.NameAr = record.FullNameAr;
                    owner.IdNumber = record.NationalIdAdmin;
                    owner.Email = FirstNonEmpty(record.UserEmail, record.PolyEmail);
                    owner.Phone = record.PolyPhone;
                    owner.Mobile1 = record.Mobile2;
                    owner.Mobile2 = record.Mobile2;
                    owner.UserType = 4;

                    _logger.LogInformation("downloadedImages keys: [{Keys}]", string.Join(", ", downloadedImages.Keys));

                    var ownerFront = FirstNonEmpty(
                        GetImagePath(downloadedImages, "Front_National_ID_Owner"),
                        GetImagePath(downloadedImages, "FrontNationalIdImage"),
                        GetImagePath(downloadedImages, "National_ID_Owner1"));
                    _logger.LogInformation("ownerFront = {V}", ownerFront ?? "<null>");
                    if (!string.IsNullOrWhiteSpace(ownerFront))
                        owner.IdImageFront = ownerFront;

                    var ownerBack = FirstNonEmpty(
                        GetImagePath(downloadedImages, "Back_National_ID_Owner"),
                        GetImagePath(downloadedImages, "BackNationalIdImage"));
                    _logger.LogInformation("ownerBack = {V}", ownerBack ?? "<null>");
                    if (!string.IsNullOrWhiteSpace(ownerBack))
                        owner.IdImageBack = ownerBack;

                }

                _unitOfWork.Commit();

                if (info == null)
                {
                    info = await _polyInfoRepository.GetAsync(x => x.OwnerID == owner.Id);
                }

                var statusId = MapPolyClinicStatus(record.PickList1);
                if (info == null)
                {
                    info = new Poly_info
                    {
                        ZohoId = record.Id,
                        Name = record.TitleInEnglish,
                        NameAr = record.TitleInArabic,
                        CommercialRecNo = record.CommercialRegisterNumber,
                        TaxCertificateNo = record.TaxIdentificationNumber,
                        TaxCertificateImage1 = FirstNonEmpty(
                            GetImagePath(downloadedImages, "Tax_identification_Photo"),
                            GetImagePath(downloadedImages, "FrontPhoto")),
                        TaxCertificateImage2 = FirstNonEmpty(
                            GetImagePath(downloadedImages, "Commercial_register_Photo"),
                            GetImagePath(downloadedImages, "BackPhoto")),
                        OwnerID = owner.Id,
                        Status = statusId,
                        Code = Guid.NewGuid(),
                        Inactive = false,
                        IsDeleted = false
                    };

                    await _polyInfoRepository.AddAsync(info);
                }
                else
                {
                    info.ZohoId = record.Id;
                    info.Name = record.TitleInEnglish;
                    info.NameAr = record.TitleInArabic;
                    info.CommercialRecNo = record.CommercialRegisterNumber;
                    info.TaxCertificateNo = record.TaxIdentificationNumber;
                    info.OwnerID = owner.Id;
                    info.Status = statusId;

                    var taxPhoto = FirstNonEmpty(
                        GetImagePath(downloadedImages, "Tax_identification_Photo"),
                        GetImagePath(downloadedImages, "FrontPhoto"));
                    if (!string.IsNullOrWhiteSpace(taxPhoto))
                        info.TaxCertificateImage1 = taxPhoto;

                    var commPhoto = FirstNonEmpty(
                        GetImagePath(downloadedImages, "Commercial_register_Photo"),
                        GetImagePath(downloadedImages, "BackPhoto"));
                    if (!string.IsNullOrWhiteSpace(commPhoto))
                        info.TaxCertificateImage2 = commPhoto;
                }

                _unitOfWork.Commit();

                return new PolyClinicCreateResultDto
                {
                    UserId = userId,
                    OwnerId = owner.Id,
                    InfoId = info.Id,
                    ZohoId = record.Id,
                    StatusText = record.PickList1,
                    StatusId = statusId,
                    SavedImages = downloadedImages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PolyClinic from Zoho. ZohoId={ZohoId}, Code={Code}", zohoId, code);
                throw;
            }
        }

        public IEnumerable<ZohoFileUploadRefDto> GetPolyClinicFileUploadReferences(ZohoPolyClinicDto polyClinic)
        {
            if (polyClinic == null)
                return new List<ZohoFileUploadRefDto>();

            return new List<ZohoFileUploadRefDto>
            {
                ExtractFileUploadReference("FrontPhoto",               polyClinic.FrontPhoto),
                ExtractFileUploadReference("BackPhoto",                polyClinic.BackPhoto),
                ExtractFileUploadReference("Commercial_register_Photo",polyClinic.CommercialRegisterPhoto),
                ExtractFileUploadReference("Tax_identification_Photo", polyClinic.TaxIdentificationPhoto),
                ExtractFileUploadReference("FrontNationalIdImage",     polyClinic.FrontNationalIdImage),
                ExtractFileUploadReference("BackNationalIdImage",      polyClinic.BackNationalIdImage),
                ExtractFileUploadReference("Front_National_ID_Owner",  polyClinic.FrontNationalIdAdmin),
                ExtractFileUploadReference("Back_National_ID_Owner",   polyClinic.BackNationalIdAdmin),
                ExtractFileUploadReference("National_ID_Owner1",       polyClinic.NationalIdOwnerFile),
                ExtractFileUploadReference("Record_Image",             polyClinic.RecordImage),
            }.Where(x => x != null &&
                        (!string.IsNullOrWhiteSpace(x.DownloadUrl) ||
                         !string.IsNullOrWhiteSpace(x.FileId) ||
                         !string.IsNullOrWhiteSpace(x.FieldsAttachmentId)))
             .ToList();
        }

        public ZohoFileUploadRefDto ExtractFileUploadReference(string fieldApiName, object fileFieldValue)
        {
            if (fileFieldValue == null)
                return new ZohoFileUploadRefDto { FieldApiName = fieldApiName };

            try
            {
                using var doc = JsonDocument.Parse(JsonSerializer.Serialize(fileFieldValue));

                var normalized = doc.RootElement;
                if (normalized.ValueKind == JsonValueKind.Array && normalized.GetArrayLength() > 0)
                    normalized = normalized[0];

                // Image Upload fields return a plain URL string
                if (normalized.ValueKind == JsonValueKind.String)
                {
                    var urlValue = normalized.GetString();
                    return new ZohoFileUploadRefDto
                    {
                        FieldApiName = fieldApiName,
                        DownloadUrl = urlValue
                    };
                }

                if (normalized.ValueKind != JsonValueKind.Object)
                    return new ZohoFileUploadRefDto { FieldApiName = fieldApiName };

                return new ZohoFileUploadRefDto
                {
                    FieldApiName = fieldApiName,
                    FieldsAttachmentId = GetJsonStringPropCI(normalized, "fields_attachment_id", "attachment_Id"),
                    FileId = GetJsonStringPropCI(normalized, "file_id", "fileId", "File_Id", "FileId"),
                    DownloadUrl = GetJsonStringPropCI(normalized, "download_url", "downloadUrl", "Download_Url")
                };
            }
            catch
            {
                return new ZohoFileUploadRefDto { FieldApiName = fieldApiName };
            }
        }

        public async Task<Dictionary<string, string>> DownloadPolyClinicFileUploadsAsync(ZohoPolyClinicDto polyClinic)
        {
            var result = new Dictionary<string, string>();

            if (polyClinic == null || string.IsNullOrWhiteSpace(polyClinic.Id))
                return result;

            var fields = new List<(string FieldApiName, object Value)>
            {
                // Commercial & Tax docs
                ("FrontPhoto",               polyClinic.FrontPhoto),
                ("BackPhoto",                polyClinic.BackPhoto),
                ("Commercial_register_Photo",polyClinic.CommercialRegisterPhoto),
                ("Tax_identification_Photo", polyClinic.TaxIdentificationPhoto),
                // Owner national ID
                ("FrontNationalIdImage",     polyClinic.FrontNationalIdImage),
                ("BackNationalIdImage",      polyClinic.BackNationalIdImage),
                // Admin national ID
                ("Front_National_ID_Owner",  polyClinic.FrontNationalIdAdmin),
                ("Back_National_ID_Owner",   polyClinic.BackNationalIdAdmin),
                // Other
                ("National_ID_Owner1",       polyClinic.NationalIdOwnerFile),
                ("Record_Image",             polyClinic.RecordImage),
            };

            foreach (var field in fields)
            {
                if (field.Value == null)
                {
                    _logger.LogDebug("PolyClinic image field '{Field}' is null — skipping.", field.FieldApiName);
                    continue;
                }

                var reference = ExtractFileUploadReference(field.FieldApiName, field.Value);
                _logger.LogInformation(
                    "PolyClinic image extract '{Field}': DownloadUrl={DUrl}, FileId={FId}, AttachmentId={AId}",
                    field.FieldApiName,
                    reference?.DownloadUrl ?? "<null>",
                    reference?.FileId ?? "<null>",
                    reference?.FieldsAttachmentId ?? "<null>");

                var savedPath = await DownloadAndSavePolyClinicFileAsync(polyClinic.Id, field.FieldApiName, reference);
                if (!string.IsNullOrWhiteSpace(savedPath))
                {
                    _logger.LogInformation("PolyClinic image '{Field}' uploaded → {Path}", field.FieldApiName, savedPath);
                    result[field.FieldApiName] = savedPath;
                }
                else
                {
                    _logger.LogWarning("PolyClinic image '{Field}' download/upload failed or returned empty.", field.FieldApiName);
                }
            }

            _logger.LogInformation("PolyClinic image downloads complete. Saved: {Count} fields: {Keys}",
                result.Count, string.Join(", ", result.Keys));

            return result;
        }

        private async Task<string> DownloadAndSavePolyClinicFileAsync(string recordId, string fieldApiName, ZohoFileUploadRefDto reference)
        {
            if (reference == null)
                return null;

            if (!string.IsNullOrWhiteSpace(reference.DownloadUrl))
            {
                var pathByUrl = await DownloadAndSaveFromUrlAsync(reference.DownloadUrl, fieldApiName);
                if (!string.IsNullOrWhiteSpace(pathByUrl))
                    return pathByUrl;
            }

            if (!string.IsNullOrWhiteSpace(reference.FieldsAttachmentId))
            {
                var pathByAttachment = await DownloadAndSaveFromFieldsAttachmentAsync(recordId, reference.FieldsAttachmentId, fieldApiName);
                if (!string.IsNullOrWhiteSpace(pathByAttachment))
                    return pathByAttachment;
            }

            if (!string.IsNullOrWhiteSpace(reference.FileId))
            {
                var pathByFileId = await DownloadAndSaveFromFileIdAsync(reference.FileId, fieldApiName);
                if (!string.IsNullOrWhiteSpace(pathByFileId))
                    return pathByFileId;
            }

            return null;
        }

        private async Task<string> DownloadAndSaveFromFieldsAttachmentAsync(string recordId, string fieldsAttachmentId, string fieldApiName)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var module = await ResolvePolyClinicModuleAsync(client);
                var url = BuildApiUrl($"{module}/{recordId}/actions/download_fields_attachment?fields_attachment_id={Uri.EscapeDataString(fieldsAttachmentId)}");

                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("PolyClinic fields attachment download failed. RecordId: {RecordId}, Field: {Field}, AttachmentId: {AttachmentId}, Status: {Status}",
                        recordId, fieldApiName, fieldsAttachmentId, response.StatusCode);
                    return null;
                }

                return await SaveResponseToAzureBlobAsync(response, fieldApiName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic fields attachment. RecordId: {RecordId}, Field: {Field}",
                    recordId, fieldApiName);
                return null;
            }
        }

        private async Task<string> DownloadAndSaveFromFileIdAsync(string fileId, string fieldApiName)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"files?id={Uri.EscapeDataString(fileId)}");

                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("PolyClinic file_id download failed. FileId: {FileId}, Field: {Field}, Status: {Status}",
                        fileId, fieldApiName, response.StatusCode);
                    return null;
                }

                return await SaveResponseToAzureBlobAsync(response, fieldApiName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic file by file_id. FileId: {FileId}, Field: {Field}",
                    fileId, fieldApiName);
                return null;
            }
        }

        private async Task<string> DownloadAndSaveFromUrlAsync(string downloadUrl, string fieldApiName)
        {
            try
            {
                HttpClient client;
                if (downloadUrl.Contains("zohoapis.com", StringComparison.OrdinalIgnoreCase))
                    client = await GetAuthenticatedHttpClientAsync();
                else
                    client = _httpClientFactory.CreateClient();

                using var response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("PolyClinic download_url download failed. Field: {Field}, Url: {Url}, Status: {Status}",
                        fieldApiName, downloadUrl, response.StatusCode);
                    return null;
                }

                return await SaveResponseToAzureBlobAsync(response, fieldApiName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading PolyClinic file from download_url. Field: {Field}, Url: {Url}",
                    fieldApiName, downloadUrl);
                return null;
            }
        }

        private async Task<string> SaveResponseToAzureBlobAsync(HttpResponseMessage response, string fieldApiName)
        {
            var connectionString = _configuration["AzureBlob:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                _logger.LogWarning("AzureBlob:ConnectionString not configured. Cannot upload {Field}.", fieldApiName);
                return null;
            }

            var containerName = _configuration["AzureBlob:ContainerName"] ?? "images";
            var extension = GetExtensionFromResponse(response);
            var blobFolder = ResolveBlobFolderForField(fieldApiName);
            var blobPath = $"{blobFolder}/{fieldApiName}_{Guid.NewGuid():N}{extension}";
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/octet-stream";

            var containerClient = new BlobContainerClient(connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            var blobClient = containerClient.GetBlobClient(blobPath);
            await using var stream = await response.Content.ReadAsStreamAsync();
            await blobClient.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            });

            return blobClient.Uri.ToString();
        }

        private static string ResolveBlobFolderForField(string fieldApiName) => fieldApiName switch
        {
            "Front_National_ID_Owner" or "Back_National_ID_Owner"
            or "FrontNationalIdImage"  or "BackNationalIdImage"
            or "National_ID_Owner1"                                => "HealthEntity/Poly_Owner",
            _                                                      => "HealthEntity/Poly_Info"
        };

        private static string ResolveFolderForField(string fieldApiName)
        {
            return fieldApiName switch
            {
                "FrontNationalIdImage" => Path.Combine("Images", "HealthEntity", "Poly_Owner"),
                "BackNationalIdImage" => Path.Combine("Images", "HealthEntity", "Poly_Owner"),
                "FrontPhoto" => Path.Combine("Images", "HealthEntity", "Poly_Info"),
                "BackPhoto" => Path.Combine("Images", "HealthEntity", "Poly_Info"),
                _ => Path.Combine("Images", "HealthEntity", "Poly_Info")
            };
        }

        private static string GetExtensionFromResponse(HttpResponseMessage response)
        {
            var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                           ?? response.Content.Headers.ContentDisposition?.FileName;

            if (!string.IsNullOrWhiteSpace(fileName))
            {
                fileName = fileName.Trim('"');
                var extByName = Path.GetExtension(fileName);
                if (!string.IsNullOrWhiteSpace(extByName))
                    return extByName;
            }

            var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
            return mediaType switch
            {
                "image/jpeg" => ".jpg",
                "image/jpg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                "application/pdf" => ".pdf",
                _ => ".bin"
            };
        }

        private static string ResolveImageStorageBasePath()
        {
            try
            {
                return AppContext.BaseDirectory;
            }
            catch
            {
                return Directory.GetCurrentDirectory();
            }
        }

        private static string FirstNonEmpty(params string[] values)
        {
            if (values == null || values.Length == 0)
                return null;

            foreach (var value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();
            }

            return null;
        }

        private static string ResolveFirstName(ZohoPolyClinicDto record)
        {
            var source = FirstNonEmpty(record?.FullName, record?.TitleInEnglish, "PolyClinic");
            if (string.IsNullOrWhiteSpace(source))
                return "PolyClinic";

            var first = source.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
            return string.IsNullOrWhiteSpace(first) ? source : first;
        }

        private static string GenerateTempPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789@#";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length).Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private static int? MapPolyClinicStatus(string statusText)
        {
            if (string.IsNullOrWhiteSpace(statusText))
                return null;

            // Zoho values may be bilingual e.g. "Approved/الموافقة" — check each part
            var parts = statusText.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var part in parts)
            {
                var value = part.Trim().ToLowerInvariant();
                var mapped = value switch
                {
                    "approved" or "approve" or "الموافقة"     => (int?)1,
                    "rejected" or "reject"  or "مرفوض"        => (int?)2,
                    "in active" or "inactive" or "غير مفعل"   => (int?)3,
                    "in review" or "في المراجعة"              => (int?)4,
                    _ => null
                };
                if (mapped.HasValue) return mapped;
            }
            return null;
        }

        private static string GetImagePath(Dictionary<string, string> images, string key)
        {
            if (images == null || string.IsNullOrWhiteSpace(key))
                return null;

            return images.TryGetValue(key, out var value) ? ImagePathHelper.ToBlobImageUrl(value) : null;
        }

        private static Guid? TryParseGuid(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            return Guid.TryParse(value, out var parsed) ? parsed : (Guid?)null;
        }

        private static string GetJsonStringProp(JsonElement obj, params string[] names)
            => GetJsonStringPropCI(obj, names);

        /// <summary>Case-insensitive property lookup across multiple candidate names.</summary>
        private static string GetJsonStringPropCI(JsonElement obj, params string[] names)
        {
            if (obj.ValueKind != JsonValueKind.Object)
                return null;

            // First pass: exact match (fast)
            foreach (var name in names)
                if (obj.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String)
                    return prop.GetString();

            // Second pass: case-insensitive scan
            foreach (var kv in obj.EnumerateObject())
            {
                if (kv.Value.ValueKind != JsonValueKind.String) continue;
                foreach (var name in names)
                    if (string.Equals(kv.Name, name, StringComparison.OrdinalIgnoreCase))
                        return kv.Value.GetString();
            }

            return null;
        }

        private class ZohoApiResponse<T>
        {
            [JsonPropertyName("data")]
            public List<T> Data { get; set; }

            [JsonPropertyName("info")]
            public ZohoInfo Info { get; set; }
        }

        private class ZohoModulesResponse
        {
            [JsonPropertyName("modules")]
            public List<ZohoModuleItem> Modules { get; set; }
        }

        private class ZohoModuleItem
        {
            [JsonPropertyName("api_name")]
            public string ApiName { get; set; }

            [JsonPropertyName("module_name")]
            public string ModuleName { get; set; }

            [JsonPropertyName("singular_label")]
            public string SingularLabel { get; set; }

            [JsonPropertyName("plural_label")]
            public string PluralLabel { get; set; }
        }

        private class ZohoInfo
        {
            [JsonPropertyName("more_records")]
            public bool MoreRecords { get; set; }

            [JsonPropertyName("next_page_token")]
            public string NextPageToken { get; set; }
        }

        private class ZohoTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
        }
    }
}