using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using SalamTech.BLL.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;
using static SalamTech.BLL.Services.ZohoCrmService;
using System.IO;
using System.Diagnostics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;


namespace SalamTech.BLL.Services
{
    public class PolyClinic : IPolyClinic
    {
        // Shared singleton token cache: per-instance (scoped) tokens minted a new Zoho token on every request → "too many requests".
        private readonly SalamTech.BLL.Interfaces.IZohoTokenService _sharedZohoTokenService;
        private string _lastSharedZohoToken;
        private readonly ILogger<ZohoProductService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ZohoSettings _zohoSettings;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<HealthEntity> _healthEntityRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private readonly IRepository<HealthEntityService> _healthEntityServiceRepository;
        private readonly IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private readonly IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private readonly IRepository<Doctor> _doctorRepository;
        private readonly IRepository<Service> _serviceRepository;
        private readonly IRepository<features> _featuresRepository;
        private readonly IRepository<Poly_info> _polyInfoRepository;
        private readonly IRepository<Area> _area;
        private readonly IRepository<City> _city;
        private readonly IRepository<SubArea> _subArea;
        private readonly IRepository<Day> _day;
        // NOTE: ZohoProductService is registered as Scoped, so instance fields reset per request.
        // To avoid hitting Zoho refresh_token rate limits, keep a shared token cache across requests.
        private static string _sharedAccessToken;
        private static DateTime _sharedTokenExpiryTime;
        private static readonly SemaphoreSlim _sharedTokenRefreshSemaphore = new SemaphoreSlim(1, 1);
        private static DateTime _sharedLastTokenRefreshTime = DateTime.MinValue;

        // Cache for Doctor NationalId -> ZohoId mapping to avoid repeated API calls
        private readonly Dictionary<string, string> _doctorZohoIdCache = new Dictionary<string, string>();
        private DateTime _lastApiCallTime = DateTime.MinValue;
        private readonly TimeSpan _minTimeBetweenCalls = TimeSpan.FromMilliseconds(300); // ~3 calls per second max

        // (kept for backward compatibility; shared cache is used instead)
        private readonly SemaphoreSlim _tokenRefreshSemaphore = new SemaphoreSlim(1, 1);
        private DateTime _lastTokenRefreshTime = DateTime.MinValue;

        private const string ProductsEndpoint = "Clinic";
        private readonly string _clinicScheduleModule;

        public PolyClinic(
            ILogger<ZohoProductService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            IConfiguration configuration,
            IUnitOfWork unitOfWork,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<HealthEntityService> healthEntityServiceRepository,
            IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<Service> serviceRepository,
            IRepository<features> featuresRepository,
            IRepository<Poly_info> polyInfoRepository,
            IRepository<Area> area,
            IRepository<City> city,
            IRepository<SubArea> subArea,
            IRepository<Day> day
            , SalamTech.BLL.Interfaces.IZohoTokenService sharedZohoTokenService = null)
        {
            _sharedZohoTokenService = sharedZohoTokenService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _clinicScheduleModule = string.IsNullOrWhiteSpace(_zohoSettings.ClinicScheduleModuleName)
                ? "Clinic"
                : _zohoSettings.ClinicScheduleModuleName.Trim();
            _unitOfWork = unitOfWork;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _doctorRepository = doctorRepository;
            _serviceRepository = serviceRepository;
            _featuresRepository = featuresRepository;
            _polyInfoRepository = polyInfoRepository;
            _area = area;
            _city = city;
            _subArea = subArea;
            this._day = day;
        }

        // ===================== Authentication =====================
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

        // ===================== GET Operations =====================
        public async Task<ZohoProductByIdDto> GetAllProductsAsync(string zohoId = null, string code = null)
        {
            if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(code))
            {
                _logger.LogWarning("GetAllProductsAsync called without zohoId or code parameter");
                return null;
            }

            // If zohoId is provided, fetch by ID
            if (!string.IsNullOrWhiteSpace(zohoId))
            {
                return await GetProductByIdAsync(zohoId);
            }

            // If code is provided, fetch by code
            if (!string.IsNullOrWhiteSpace(code))
            {
                return await GetProductByCodeAsync(code);
            }

            return null;
        }

        public async Task<ZohoProductByIdDto> GetProductByIdAsync(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                _logger.LogWarning("GetProductByIdAsync called with empty productId");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var fields = "id,Address,Another_Phone_Number,Another_Phone_Number2,ApartmentNo,AreaName,Building_Number,City,Record_Image,Owner,Code,Connected_To__s,Created_By,E_mail,Email,Email_Opt_Out,Feature,FixedFee,Floor_Number,HealthEntity_Name_Arabic,Name,Insurance_Companies,Phone_Number,PolyClinic,Service,Street";
                var url = BuildApiUrl($"{ProductsEndpoint}/{productId}?fields={Uri.EscapeDataString(fields)}");

                _logger.LogInformation("Fetching product from Zoho. ProductId: {ProductId}", productId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch product. Status: {Status}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductByIdDto>>(responseContent, options);
                var byIdDto = result?.Data?.FirstOrDefault();
                if (byIdDto == null)
                    return null;

                await EnrichPolyClinicLookupAsync(byIdDto, client);

                return MapZohoProductByIdToProductDto(byIdDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID: {ProductId}", productId);
                return null;
            }
        }

        private async Task EnrichPolyClinicLookupAsync(ZohoProductByIdDto byIdDto, HttpClient client)
        {
            if (byIdDto?.PolyClinic == null || string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Id))
                return;

            var polyClinicLookup = await GetLookupDetailsAsync(byIdDto.PolyClinic.Id.Trim(), client);
            if (polyClinicLookup == null)
            {
                if (string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Title_In_English) && !string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Name))
                    byIdDto.PolyClinic.Title_In_English = byIdDto.PolyClinic.Name;

                if (string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Title_In_Arabic) && !string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Name))
                    byIdDto.PolyClinic.Title_In_Arabic = byIdDto.PolyClinic.Name;

                return;
            }

            byIdDto.PolyClinic = new ZohoProductByIdDto.ZohoLookupDto
            {
                Id = string.IsNullOrWhiteSpace(polyClinicLookup.Id) ? byIdDto.PolyClinic.Id : polyClinicLookup.Id,
                Name = !string.IsNullOrWhiteSpace(polyClinicLookup.Name) ? polyClinicLookup.Name : byIdDto.PolyClinic.Name,
                Code = !string.IsNullOrWhiteSpace(polyClinicLookup.Code) ? polyClinicLookup.Code : byIdDto.PolyClinic.Code,
                Title_In_English = !string.IsNullOrWhiteSpace(polyClinicLookup.Title_In_English)
                    ? polyClinicLookup.Title_In_English
                    : (!string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Title_In_English)
                        ? byIdDto.PolyClinic.Title_In_English
                        : (!string.IsNullOrWhiteSpace(polyClinicLookup.Name) ? polyClinicLookup.Name : byIdDto.PolyClinic.Name)),
                Title_In_Arabic = !string.IsNullOrWhiteSpace(polyClinicLookup.Title_In_Arabic)
                    ? polyClinicLookup.Title_In_Arabic
                    : (!string.IsNullOrWhiteSpace(byIdDto.PolyClinic.Title_In_Arabic)
                        ? byIdDto.PolyClinic.Title_In_Arabic
                        : (!string.IsNullOrWhiteSpace(polyClinicLookup.HealthEntity_Name_Arabic)
                            ? polyClinicLookup.HealthEntity_Name_Arabic
                            : (!string.IsNullOrWhiteSpace(polyClinicLookup.Name) ? polyClinicLookup.Name : byIdDto.PolyClinic.Name)))
            };
        }

        private async Task<ZohoLookupRecordDto> GetLookupDetailsAsync(string recordId, HttpClient client)
        {
            if (string.IsNullOrWhiteSpace(recordId))
                return null;

            try
            {
                var lookupFields = "id,name,Code,Title_In_English,Title_In_Arabic,HealthEntity_Name_Arabic,Name";
                foreach (var module in GetPolyClinicLookupModuleCandidates())
                {
                    var lookupUrl = BuildApiUrl($"{module}/{recordId}?fields={Uri.EscapeDataString(lookupFields)}");

                    var lookupResponse = await client.GetAsync(lookupUrl);
                    var lookupContent = await lookupResponse.Content.ReadAsStringAsync();

                    if (!lookupResponse.IsSuccessStatusCode)
                    {
                        _logger.LogDebug("PolyClinic enrichment lookup failed for module {Module}. RecordId: {RecordId}, Status: {StatusCode}",
                            module, recordId, lookupResponse.StatusCode);
                        continue;
                    }

                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                    var lookupResult = JsonSerializer.Deserialize<ZohoApiResponse<ZohoLookupRecordDto>>(lookupContent, options);
                    var lookup = lookupResult?.Data?.FirstOrDefault();
                    if (lookup != null)
                        return lookup;
                }

                _logger.LogWarning("Failed to enrich PolyClinic lookup from all modules. RecordId: {RecordId}", recordId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error enriching PolyClinic lookup for RecordId: {RecordId}", recordId);
                return null;
            }
        }

        private IEnumerable<string> GetPolyClinicLookupModuleCandidates()
        {
            var candidates = new List<string>
            {
                "CustomModule1",
                "PolyClinic",
                "Poly_Clinic",
                "Polyclinic",
                ProductsEndpoint
            };

            return candidates
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase);
        }

        private class ZohoLookupRecordDto
        {
            [JsonPropertyName("id")]
            public string Id { get; set; }

            [JsonPropertyName("name")]
            public string Name { get; set; }

            [JsonPropertyName("Code")]
            public string Code { get; set; }

            [JsonPropertyName("Title_In_English")]
            public string Title_In_English { get; set; }

            [JsonPropertyName("Title_In_Arabic")]
            public string Title_In_Arabic { get; set; }

            [JsonPropertyName("HealthEntity_Name_Arabic")]
            public string HealthEntity_Name_Arabic { get; set; }
        }

        private static ZohoProductByIdDto MapZohoProductByIdToProductDto(ZohoProductByIdDto source)
        {
            if (source == null)
                return null;

            return new ZohoProductByIdDto
            {
                Id = source.Id,
                Code = source.Code,
                Name = source.Name,
                HealthEntityNameArabic = source.HealthEntityNameArabic,
                Address = source.Address,
                Street = source.Street,
                BuildingNumber = source.BuildingNumber,
                FloorNumber = source.FloorNumber,
                ApartmentNo = !string.IsNullOrWhiteSpace(source.ApartmentNo)
                    ? source.ApartmentNo
                    : source.ApartmentNumberLegacy,
                AreaName = !string.IsNullOrWhiteSpace(source.AreaName)
                    ? source.AreaName
                    : source.AreaLegacy,
                City = source.City,
                RecordImage = ImagePathHelper.ToBlobImageUrl(source.RecordImage?.ToString()),
                Email = !string.IsNullOrWhiteSpace(source.EMail) ? source.EMail : source.Email,
                EMail = !string.IsNullOrWhiteSpace(source.EMail) ? source.EMail : source.Email,
                Feature = source.Feature,
                FixedFee = source.FixedFee,
                InsuranceCompanies = source.InsuranceCompanies,
                PhoneNumber = source.PhoneNumber,
                AnotherPhoneNumber = source.AnotherPhoneNumber,
                AnotherPhoneNumber2 = source.AnotherPhoneNumber2,
                Service = source.Service,
                Owner = source.Owner,
                ConnectedTo = source.ConnectedTo,
                PolyClinic = source.PolyClinic,
                CreatedBy = source.CreatedBy
            };
        }

        private static ZohoProductByIdDto NormalizeProductImages(ZohoProductByIdDto dto)
        {
            if (dto == null)
                return null;

            dto.RecordImage = ImagePathHelper.ToBlobImageUrl(dto.RecordImage?.ToString());
            return dto;
        }

        private static List<ZohoProductByIdDto> NormalizeProductImages(IEnumerable<ZohoProductByIdDto> dtos)
        {
            return dtos?.Select(NormalizeProductImages).ToList() ?? new List<ZohoProductByIdDto>();
        }

        public async Task<ZohoProductByIdDto> GetProductByNameAsync(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                _logger.LogWarning("GetProductByNameAsync called with empty productName");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var searchCriteria = $"(Product_Name:equals:{productName})";
                var url = BuildApiUrl($"{ProductsEndpoint}/search?criteria={Uri.EscapeDataString(searchCriteria)}");

                _logger.LogInformation("Searching product in Zoho. Name: {Name}", productName);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to search product. Status: {Status}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductByIdDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching product by name: {Name}", productName);
                return null;
            }
        }

        public async Task<ZohoProductByIdDto> GetProductByCodeAsync(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
            {
                _logger.LogWarning("GetProductByCodeAsync called with empty productCode");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var searchCriteria = $"(Product_Code:equals:{productCode})";
                var url = BuildApiUrl($"{ProductsEndpoint}/search?criteria={Uri.EscapeDataString(searchCriteria)}");

                _logger.LogInformation("Searching product in Zoho. Code: {Code}", productCode);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to search product by code. Status: {Status}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductByIdDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching product by code: {Code}", productCode);
                return null;
            }
        }

        public async Task<IEnumerable<ZohoProductByIdDto>> GetProductsByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                _logger.LogWarning("GetProductsByCategoryAsync called with empty category");
                return new List<ZohoProductByIdDto>();
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var searchCriteria = $"(Product_Category:equals:{category})";
                var url = BuildApiUrl($"{ProductsEndpoint}/search?criteria={Uri.EscapeDataString(searchCriteria)}");

                _logger.LogInformation("Searching products by category. Category: {Category}", category);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to search products by category. Status: {Status}", response.StatusCode);
                    return new List<ZohoProductByIdDto>();
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductByIdDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products by category: {Category}", category);
                return new List<ZohoProductByIdDto>();
            }
        }

        public async Task<IEnumerable<ZohoProductByIdDto>> GetActiveProductsAsync()
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var searchCriteria = "(Product_Active:equals:true)";
                var url = BuildApiUrl($"{ProductsEndpoint}/search?criteria={Uri.EscapeDataString(searchCriteria)}");

                _logger.LogInformation("Fetching active products from Zoho");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch active products. Status: {Status}", response.StatusCode);
                    return new List<ZohoProductByIdDto>();
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductByIdDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching active products");
                return new List<ZohoProductByIdDto>();
            }
        }

        private static ZohoLookupDto MapLookupToBase(ZohoProductByIdDto.ZohoLookupDto source)
        {
            if (source == null)
                return null;

            return new ZohoLookupDto
            {
                Id = source.Id,
                Name = !string.IsNullOrWhiteSpace(source.Title_In_English)
                    ? source.Title_In_English
                    : (!string.IsNullOrWhiteSpace(source.Title_In_Arabic) ? source.Title_In_Arabic : source.Name),
                Code = source.Code,
                National_ID2 = null
            };
        }

        private static List<ZohoLookupDto> MapLookupListToBase(List<ZohoProductByIdDto.ZohoLookupDto> source)
        {
            if (source == null)
                return null;

            return source.Select(MapLookupToBase).Where(x => x != null).ToList();
        }

        private static ZohoProductByIdDto.ZohoLookupDto MapLookupToById(ZohoLookupDto source)
        {
            if (source == null)
                return null;

            return new ZohoProductByIdDto.ZohoLookupDto
            {
                Id = source.Id,
                Name = source.Name,
                Title_In_English = source.Name,
                Title_In_Arabic = source.Name,
                Code = source.Code
            };
        }

        private static List<ZohoProductByIdDto.ZohoLookupDto> MapLookupListToById(List<ZohoLookupDto> source)
        {
            if (source == null)
                return null;

            return source.Select(MapLookupToById).Where(x => x != null).ToList();
        }

        private static ZohoProductDto ToZohoProductDto(ZohoProductByIdDto source)
        {
            if (source == null)
                return null;

            return new ZohoProductDto
            {
                Id = source.Id,
                ProductName = source.Name,
                ProductCode = source.Code,
                ProductNameArabic = source.HealthEntityNameArabic,
                Address = source.Address,
                Street = source.Street,
                BuildingNumber = source.BuildingNumber,
                FloorNumber = source.FloorNumber,
                ApartmentNumber = !string.IsNullOrWhiteSpace(source.ApartmentNo) ? source.ApartmentNo : source.ApartmentNumberLegacy,
                Area = !string.IsNullOrWhiteSpace(source.AreaName) ? source.AreaName : source.AreaLegacy,
                SubArea = null,
                City = source.City,
                Email = string.IsNullOrWhiteSpace(source.Email) ? source.EMail : source.Email,
                PhoneNumber = source.PhoneNumber,
                AnotherPhoneNumber = source.AnotherPhoneNumber,
                AnotherPhoneNumber2 = source.AnotherPhoneNumber2,
                FixedFee = source.FixedFee,
                IsActive = true,
                Doctor = source.PolyClinic == null
                    ? null
                    : new ZohoLookupDto
                    {
                        Id = source.PolyClinic.Id,
                        Code = source.PolyClinic.Code,
                        Name = !string.IsNullOrWhiteSpace(source.PolyClinic.Title_In_English)
                            ? source.PolyClinic.Title_In_English
                            : (!string.IsNullOrWhiteSpace(source.PolyClinic.Title_In_Arabic)
                                ? source.PolyClinic.Title_In_Arabic
                                : source.PolyClinic.Name)
                    },
                DoctorNationalId2 = source.PolyClinic?.Code,
                Features = source.Feature,
                Service = source.Service,
                InsuranceCompanies = source.InsuranceCompanies,
                RecordImage = ImagePathHelper.ToBlobImageUrl(source.RecordImage?.ToString()),
                Owner = MapLookupToBase(source.Owner),
                ConnectedTo = MapLookupListToBase(source.ConnectedTo),
                QuantityInStock = null,
                Manufacturer = null,
                ProductCategory = null
            };
        }

        private static ZohoProductByIdDto ToZohoProductByIdDto(ZohoProductDto source)
        {
            if (source == null)
                return null;

            return new ZohoProductByIdDto
            {
                Id = source.Id,
                Name = source.ProductName,
                Code = source.ProductCode,
                HealthEntityNameArabic = source.ProductNameArabic,
                Address = source.Address,
                Street = source.Street,
                BuildingNumber = source.BuildingNumber,
                FloorNumber = source.FloorNumber,
                ApartmentNo = source.ApartmentNumber,
                AreaName = source.Area,
                AreaLegacy = source.Area,
                City = source.City,
                Email = source.Email,
                EMail = source.Email,
                PhoneNumber = source.PhoneNumber,
                AnotherPhoneNumber = source.AnotherPhoneNumber,
                AnotherPhoneNumber2 = source.AnotherPhoneNumber2,
                FixedFee = source.FixedFee,
                Feature = source.Features,
                Service = source.Service,
                InsuranceCompanies = source.InsuranceCompanies,
                RecordImage = ImagePathHelper.ToBlobImageUrl(source.RecordImage?.ToString()),
                Owner = MapLookupToById(source.Owner),
                ConnectedTo = MapLookupListToById(source.ConnectedTo),
                EmailOptOut = null,
                PolyClinic = null,
                CreatedBy = null
            };
        }

        // ===================== CREATE/UPDATE Operations =====================
        /// <summary>
        /// Validate and sanitize product data before sending to Zoho
        /// Truncates fields that exceed Zoho's maximum length limits
        /// </summary>
        private void ValidateAndSanitizeProductData(ZohoProductDto product)
        {
            if (product == null)
                return;

            // Zoho field length limits
            const int maxServiceLength = 1000;
            const int maxFeatureLength = 1000;
            const int maxProductNameLength = 255;
            const int maxEmailLength = 100;
            const int maxPhoneLength = 30;
            const int maxAddressLength = 500;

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

            // Validate and truncate Service field
            if (product.Service != null && product.Service.Any())
            {
                var serviceString = string.Join(", ", product.Service);
                if (serviceString.Length > maxServiceLength)
                {
                    _logger.LogWarning(
                        "⚠️ Service field for product {ProductCode} exceeds {MaxLength} chars ({ActualLength}). Truncating.",
                        product.ProductCode, maxServiceLength, serviceString.Length);

                    // Rebuild service list with truncation
                    var services = new List<string>();
                    var currentLength = 0;

                    foreach (var service in product.Service)
                    {
                        if (currentLength + service.Length + 2 > maxServiceLength) // +2 for ", "
                            break;

                        services.Add(service);
                        currentLength += service.Length + 2;
                    }

                    product.Service = services;
                    _logger.LogInformation("✂️ Service field truncated to {Count} items", services.Count);
                }
            }

            // Validate and truncate Feature field
            if (product.Features != null && product.Features.Any())
            {
                var featureString = string.Join(", ", product.Features);
                if (featureString.Length > maxFeatureLength)
                {
                    _logger.LogWarning(
                        "⚠️ Feature field for product {ProductCode} exceeds {MaxLength} chars ({ActualLength}). Truncating.",
                        product.ProductCode, maxFeatureLength, featureString.Length);

                    // Rebuild feature list with truncation
                    var features = new List<string>();
                    var currentLength = 0;

                    foreach (var feature in product.Features)
                    {
                        if (currentLength + feature.Length + 2 > maxFeatureLength) // +2 for ", "
                            break;

                        features.Add(feature);
                        currentLength += feature.Length + 2;
                    }

                    product.Features = features;
                    _logger.LogInformation("✂️ Feature field truncated to {Count} items", features.Count);
                }
            }

            // Validate and truncate ProductName
            if (!string.IsNullOrWhiteSpace(product.ProductName) && product.ProductName.Length > maxProductNameLength)
            {
                _logger.LogWarning(
                    "⚠️ ProductName for product {ProductCode} exceeds {MaxLength} chars. Truncating.",
                    product.ProductCode, maxProductNameLength);
                product.ProductName = product.ProductName.Substring(0, maxProductNameLength);
            }

            // Validate phone numbers
            if (!string.IsNullOrWhiteSpace(product.PhoneNumber) && product.PhoneNumber.Length > maxPhoneLength)
            {
                _logger.LogWarning(
                    "⚠️ PhoneNumber for product {ProductCode} exceeds {MaxLength} chars. Truncating.",
                    product.ProductCode, maxPhoneLength);
                product.PhoneNumber = product.PhoneNumber.Substring(0, maxPhoneLength);
            }

            // Validate and truncate Address
            if (!string.IsNullOrWhiteSpace(product.Address) && product.Address.Length > maxAddressLength)
            {
                _logger.LogWarning(
                    "⚠️ Address for product {ProductCode} exceeds {MaxLength} chars. Truncating.",
                    product.ProductCode, maxAddressLength);
                product.Address = product.Address.Substring(0, maxAddressLength);
            }
        }

        public async Task<bool> UpsertProductAsync(ZohoProductByIdDto product)
        {
            return await UpsertProductAsync(ToZohoProductDto(product));
        }

        public async Task<bool> UpsertProductAsync(ZohoProductDto product)
        {
            if (product == null)
            {
                _logger.LogWarning("UpsertProductAsync called with null product");
                return false;
            }

            return await UpsertProductsBulkAsync(new[] { product });
        }

        public async Task<bool> UpsertProductsBulkAsync(IEnumerable<ZohoProductByIdDto> products)
        {
            var mapped = products?.Select(ToZohoProductDto).Where(p => p != null).ToList();
            return await UpsertProductsBulkAsync(mapped);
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
                    if (!string.IsNullOrWhiteSpace(product.Id))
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
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error upserting product {ProductCode}", product.ProductCode);
                    throw;
                }
            }

            return true;
        }

        public async Task<string> CreateProductAsync(ZohoProductByIdDto product)
        {
            return await CreateProductAsync(ToZohoProductDto(product));
        }

        public async Task<string> CreateProductAsync(ZohoProductDto product)
        {
            if (product == null)
            {
                _logger.LogWarning("CreateProductAsync called with null product");
                return null;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var payload = new { data = new[] { product } };
                var jsonContent = JsonSerializer.Serialize(payload);

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var url = BuildApiUrl(ProductsEndpoint);

                _logger.LogInformation("Creating product in Zoho. Name: {Name}", product.ProductName);

                var response = await client.PostAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to create product. Status: {Status}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                using var doc = JsonDocument.Parse(responseContent);

                string newZohoId = null;
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                {
                    var first = dataArray[0];
                    if (first.TryGetProperty("id", out var idProp))
                    {
                        newZohoId = idProp.GetString();
                        _logger.LogInformation("Product created successfully in Zoho. ID: {ProductId}", newZohoId);
                    }
                }

                if (string.IsNullOrEmpty(newZohoId))
                    return null;

                // Create local HealthEntity
                await CreateLocalHealthEntityAsync(product, newZohoId);

                return newZohoId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product in Zoho");
                return null;
            }
        }

        private async Task CreateLocalHealthEntityAsync(ZohoProductDto product, string zohoId)
        {
            try
            {
                _logger.LogInformation("Creating local HealthEntity for Product: {ProductName}", product.ProductName);

                // Create HealthEntity with HealthEntityTypeId = 1
                var healthEntity = new HealthEntity
                {
                    HealthEntityTypeId = 1,
                    Name = product.ProductName,
                    NameAr = product.ProductNameArabic,
                    Email = product.Email,
                    Address = product.Address,
                    Street = product.Street,
                    BlockNo = product.BuildingNumber?.ToString(),
                    FloorNo = product.FloorNumber,
                    ApartmentNo = product.ApartmentNumber,
                    FixedFee = product.FixedFee != null ? decimal.TryParse(product.FixedFee, out var fee) ? fee : (decimal?)null : null,
                    Inactive = !product.IsActive,
                    IsApproved = true,
                    CreatedDate = DateTime.Now
                };

                // Get Area and City IDs if available
                if (!string.IsNullOrWhiteSpace(product.Area))
                {
                    var area = _area.GetAllAsNoTracking().FirstOrDefault(a => a.Name == product.Area || a.NameAr == product.Area);
                    if (area != null)
                        healthEntity.AreaId = area.Id;
                }

                if (!string.IsNullOrWhiteSpace(product.City))
                {
                    var city = _city.GetAllAsNoTracking().FirstOrDefault(c => c.Name == product.City || c.NameAr == product.City);
                    if (city != null)
                        healthEntity.CityId = city.Id;
                }

                if (!string.IsNullOrWhiteSpace(product.SubArea))
                {
                    var subArea = _subArea.GetAllAsNoTracking().FirstOrDefault(sa => sa.NameEn == product.SubArea || sa.NameAr == product.SubArea);
                    if (subArea != null)
                        healthEntity.SubAreaID = subArea.Id;
                }

                await _healthEntityRepository.AddAsync(healthEntity);
                _unitOfWork.Commit();

                _logger.LogInformation("HealthEntity created with ID: {HealthEntityId}", healthEntity.Id);

                // Link Doctor if available
                if (product.Doctor != null && !string.IsNullOrWhiteSpace(product.Doctor.Id))
                {
                    await LinkDoctorToHealthEntityAsync(healthEntity.Id, product.Doctor.Id);
                }

                // Link Services if available
                if (product.Service != null && product.Service.Any())
                {
                    await LinkServicesToHealthEntityAsync(healthEntity.Id, product.Service);
                }

                // Link Features if available
                if (product.Features != null && product.Features.Any())
                {
                    await LinkFeaturesToHealthEntityAsync(healthEntity.Id, product.Features);
                }

                _logger.LogInformation("Successfully created HealthEntity and linked relationships for Product: {ProductName}", product.ProductName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating local HealthEntity for product: {ProductName}", product.ProductName);
            }
        }

        private async Task LinkDoctorByNationalIdAsync(int healthEntityId, string nationalId)
        {
            try
            {
                // Find doctor by NationalId
                var doctor = _doctorRepository.GetAllAsNoTracking()
                    .FirstOrDefault(d => d.NationalId == nationalId);

                if (doctor == null)
                {
                    _logger.LogWarning("Doctor not found with NationalId: {NationalId}", nationalId);
                    return;
                }

                // Check if relationship already exists
                var existingLink = _healthEntityDoctorRepository.GetAllAsNoTracking()
                    .FirstOrDefault(hed => hed.HealthEntityId == healthEntityId && hed.DoctorId == doctor.Id);

                if (existingLink != null)
                {
                    _logger.LogInformation("Doctor already linked to HealthEntity");
                    return;
                }

                var healthEntityDoctor = new HealthEntityDoctor
                {
                    HealthEntityId = healthEntityId,
                    DoctorId = doctor.Id,
                    Inactive = false
                };

                await _healthEntityDoctorRepository.AddAsync(healthEntityDoctor);
                _unitOfWork.Commit();

                _logger.LogInformation("Linked Doctor {DoctorId} (NationalId: {NationalId}) to HealthEntity {HealthEntityId}",
                    doctor.Id, nationalId, healthEntityId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking doctor by NationalId to HealthEntity");
            }
        }

        private async Task LinkDoctorToHealthEntityAsync(int healthEntityId, string zohoDoctorId)
        {
            try
            {
                // Find doctor by ZohoId first
                var doctor = _doctorRepository.GetAllAsNoTracking().FirstOrDefault(d => d.ZohoId == zohoDoctorId);

                if (doctor == null)
                {
                    _logger.LogWarning("Doctor not found with ZohoId: {ZohoDoctorId}", zohoDoctorId);
                    return;
                }

                // Check if relationship already exists
                var existingLink = _healthEntityDoctorRepository.GetAllAsNoTracking()
                    .FirstOrDefault(hed => hed.HealthEntityId == healthEntityId && hed.DoctorId == doctor.Id);

                if (existingLink != null)
                {
                    _logger.LogInformation("Doctor already linked to HealthEntity");
                    return;
                }

                var healthEntityDoctor = new HealthEntityDoctor
                {
                    HealthEntityId = healthEntityId,
                    DoctorId = doctor.Id,
                    Inactive = false
                };

                await _healthEntityDoctorRepository.AddAsync(healthEntityDoctor);
                _unitOfWork.Commit();

                _logger.LogInformation("Linked Doctor {DoctorId} to HealthEntity {HealthEntityId}", doctor.Id, healthEntityId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking doctor to HealthEntity");
            }
        }

        private async Task LinkServicesToHealthEntityAsync(int healthEntityId, List<string> serviceNames)
        {
            try
            {
                foreach (var serviceName in serviceNames)
                {
                    if (string.IsNullOrWhiteSpace(serviceName))
                        continue;

                    var service = _serviceRepository.GetAllAsNoTracking()
                        .FirstOrDefault(s => s.Name == serviceName || s.NameAr == serviceName);

                    if (service == null)
                    {
                        _logger.LogWarning("Service not found: {ServiceName}", serviceName);
                        continue;
                    }

                    // Check if already linked
                    var existingLink = _healthEntityServiceRepository.GetAllAsNoTracking()
                        .FirstOrDefault(hes => hes.HealthEntityId == healthEntityId && hes.ClinicServiceId == service.Id);

                    if (existingLink != null)
                        continue;

                    var healthEntityService = new HealthEntityService
                    {
                        HealthEntityId = healthEntityId,
                        ClinicServiceId = service.Id,
                        Fees = null
                    };

                    await _healthEntityServiceRepository.AddAsync(healthEntityService);
                }

                _unitOfWork.Commit();
                _logger.LogInformation("Linked {Count} services to HealthEntity {HealthEntityId}", serviceNames.Count, healthEntityId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking services to HealthEntity");
            }
        }

        private async Task LinkFeaturesToHealthEntityAsync(int healthEntityId, List<string> featureNames)
        {
            try
            {
                foreach (var featureName in featureNames)
                {
                    if (string.IsNullOrWhiteSpace(featureName))
                        continue;

                    var feature = _featuresRepository.GetAllAsNoTracking()
                        .FirstOrDefault(f => f.Name == featureName || f.NameAr == featureName);

                    if (feature == null)
                    {
                        _logger.LogWarning("Feature not found: {FeatureName}", featureName);
                        continue;
                    }

                    // Check if already linked
                    var existingLink = _healthEntityFeaturesRepository.GetAllAsNoTracking()
                        .FirstOrDefault(hef => hef.HealthEntityID == healthEntityId && hef.featureID == feature.Id);

                    if (existingLink != null)
                        continue;

                    var healthEntityFeature = new HealthEntityFeatures
                    {
                        HealthEntityID = healthEntityId,
                        featureID = feature.Id
                    };

                    await _healthEntityFeaturesRepository.AddAsync(healthEntityFeature);
                }

                _unitOfWork.Commit();
                _logger.LogInformation("Linked {Count} features to HealthEntity {HealthEntityId}", featureNames.Count, healthEntityId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking features to HealthEntity");
            }
        }

        private async Task CreateHealthEntityPhonesAsync(int healthEntityId, ZohoProductDto product)
        {
            try
            {
                var existingPhones = _healthEntityPhoneRepository.GetAll()
                    .Where(p => p.HealthEntityId == healthEntityId)
                    .ToList();

                foreach (var phone in existingPhones)
                {
                    _healthEntityPhoneRepository.Delete(phone);
                }
                _unitOfWork.Commit();

                var phonesToAdd = BuildHealthEntityPhones(healthEntityId, product);
                if (!phonesToAdd.Any())
                {
                    _logger.LogInformation("No valid phone numbers found for HealthEntity {HealthEntityId}", healthEntityId);
                    return;
                }

                foreach (var phone in phonesToAdd)
                {
                    await _healthEntityPhoneRepository.AddAsync(phone);
                }

                _unitOfWork.Commit();
                _logger.LogInformation("Created {Count} HealthEntityPhone records for HealthEntity {HealthEntityId}",
                    phonesToAdd.Count, healthEntityId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating HealthEntityPhone records for HealthEntity {HealthEntityId}", healthEntityId);
            }
        }

        private static void ApplyPhoneFallbackFromByIdDto(ZohoProductDto target, ZohoProductByIdDto source)
        {
            if (target == null || source == null)
                return;

            if (string.IsNullOrWhiteSpace(target.PhoneNumber) && !string.IsNullOrWhiteSpace(source.PhoneNumber))
                target.PhoneNumber = source.PhoneNumber;

            if (string.IsNullOrWhiteSpace(target.AnotherPhoneNumber) && !string.IsNullOrWhiteSpace(source.AnotherPhoneNumber))
                target.AnotherPhoneNumber = source.AnotherPhoneNumber;

            if (string.IsNullOrWhiteSpace(target.AnotherPhoneNumber2) && !string.IsNullOrWhiteSpace(source.AnotherPhoneNumber2))
                target.AnotherPhoneNumber2 = source.AnotherPhoneNumber2;
        }

        private static List<HealthEntityPhone> BuildHealthEntityPhones(int healthEntityId, ZohoProductDto product)
        {
            if (product == null)
                return new List<HealthEntityPhone>();

            var candidates = new List<(string Number, string Name, string NameAr)>
            {
                (product.PhoneNumber, "Primary", "أساسي"),
                (product.AnotherPhoneNumber, "Secondary", "ثانوي"),
                (product.AnotherPhoneNumber2, "Tertiary", "ثالث")
            };

            var result = new List<HealthEntityPhone>();

            foreach (var candidate in candidates)
            {
                var normalized = NormalizePhone(candidate.Number);
                if (string.IsNullOrWhiteSpace(normalized))
                    continue;

                result.Add(new HealthEntityPhone
                {
                    HealthEntityId = healthEntityId,
                    Phone = normalized,
                    Name = candidate.Name,
                    NameAr = candidate.NameAr
                });
            }

            return result;
        }

        private static string NormalizePhone(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            var normalized = value.Trim();
            if (normalized.Length > 50)
                normalized = normalized.Substring(0, 50);

            return string.IsNullOrWhiteSpace(normalized) ? null : normalized;
        }

        public async Task<bool> UpdateProductAsync(string productId, ZohoProductByIdDto product)
        {
            return await UpdateProductAsync(productId, ToZohoProductDto(product));
        }

        public async Task<bool> UpdateProductAsync(string productId, ZohoProductDto product)
        {
            if (string.IsNullOrWhiteSpace(productId) || product == null)
            {
                _logger.LogWarning("UpdateProductAsync called with invalid parameters");
                return false;
            }

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                product.Id = productId;
                var payload = new { data = new[] { product } };
                var jsonContent = JsonSerializer.Serialize(payload);

                var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var url = BuildApiUrl($"{ProductsEndpoint}/{productId}");

                _logger.LogInformation("Updating product in Zoho. ProductId: {ProductId}", productId);

                var response = await client.PutAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to update product. Status: {Status}", response.StatusCode);
                    return false;
                }

                _logger.LogInformation("Product updated successfully. ProductId: {ProductId}", productId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product in Zoho");
                return false;
            }
        }

        // ===================== DELETE Operations =====================
        public async Task<bool> DeleteProductAsync(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
            {
                _logger.LogWarning("DeleteProductAsync called with empty productId");
                return false;
            }

            return await DeleteProductsBulkAsync(new[] { productId });
        }

        private sealed class ZohoBulkDeleteResult
        {
            public bool Success { get; set; }
            public int? StatusCode { get; set; }
            public string Body { get; set; }
        }

        private async Task<ZohoBulkDeleteResult> DeleteProductsBulkWithDetailsAsync(IReadOnlyCollection<string> productIds)
        {
            if (productIds == null || productIds.Count == 0)
                return new ZohoBulkDeleteResult { Success = true };
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var ids = productIds.Where(id => !string.IsNullOrWhiteSpace(id)).ToList();
                var url = BuildApiUrl($"{ProductsEndpoint}?ids={string.Join(",", ids)}");

                var response = await client.DeleteAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                return new ZohoBulkDeleteResult
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode,
                    Body = responseContent
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting products from Zoho (with details)");
                return new ZohoBulkDeleteResult
                {
                    Success = false,
                    StatusCode = null,
                    Body = ex.ToString()
                };
            }
        }

        public async Task<bool> DeleteProductsBulkAsync(IEnumerable<string> productIds)
        {
            if (productIds == null || !productIds.Any())
            {
                _logger.LogWarning("DeleteProductsBulkAsync called with empty productIds");
                return true;
            }

            try
            {
                var ids = productIds.Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim()).ToList();
                _logger.LogInformation("Deleting {Count} products from Zoho", ids.Count);

                var result = await DeleteProductsBulkWithDetailsAsync(ids);
                if (!result.Success)
                {
                    var shortBody = string.IsNullOrWhiteSpace(result.Body)
                        ? "<empty>"
                        : (result.Body.Length > 800 ? result.Body.Substring(0, 800) + "..." : result.Body);

                    _logger.LogError("Failed to delete products from Zoho. Status: {Status}. Body: {Body}",
                        result.StatusCode.HasValue ? result.StatusCode.Value : 0,
                        shortBody);

                    if (result.StatusCode == 429)
                        _logger.LogWarning("Zoho rate limit hit (HTTP 429). Consider increasing delayMsBetweenBatches (e.g. 300-1000ms).");

                    return false;
                }

                _logger.LogInformation("Successfully deleted {Count} products from Zoho", ids.Count);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting products from Zoho");
                return false;
            }
        }

        public async Task<bool> DeleteHealthEntitiesFromZohoBulkAsync(IEnumerable<string> zohoProductIds, int batchSize = 100, int delayMsBetweenBatches = 1000)
        {
            if (zohoProductIds == null)
            {
                _logger.LogWarning("DeleteHealthEntitiesFromZohoBulkAsync called with null zohoProductIds");
                return true;
            }

            var ids = zohoProductIds
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (ids.Count == 0)
            {
                _logger.LogWarning("DeleteHealthEntitiesFromZohoBulkAsync called with empty zohoProductIds");
                return true;
            }

            batchSize = batchSize <= 0 ? 100 : batchSize;
            batchSize = Math.Min(batchSize, 100);
            delayMsBetweenBatches = delayMsBetweenBatches < 0 ? 0 : delayMsBetweenBatches;

            var success = true;
            var totalBatches = (int)Math.Ceiling(ids.Count / (double)batchSize);
            var currentBatch = 0;

            foreach (var batch in ids.Batch(batchSize))
            {
                currentBatch++;
                var batchList = batch
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (batchList.Count == 0)
                    continue;

                try
                {
                    var result = await DeleteProductsBulkWithDetailsAsync(batchList);
                    if (!result.Success)
                    {
                        _logger.LogError("Zoho delete (Products) request failed. Batch {Current}/{Total}. StatusCode={Status}. Body={Body}",
                            currentBatch, totalBatches, result.StatusCode,
                            string.IsNullOrWhiteSpace(result.Body) ? "<empty>" : (result.Body.Length > 800 ? result.Body.Substring(0, 800) + "..." : result.Body));
                        success = false;
                        continue;
                    }

                    // Validate Zoho response per record (same idea as DeleteDoctorsBulkAsync)
                    var deleteResponse = JsonSerializer.Deserialize<ZohoDeleteResponse>(result.Body ?? string.Empty,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (deleteResponse?.Data == null || deleteResponse.Data.Count == 0)
                    {
                        _logger.LogError("Zoho delete (Products) returned unexpected response. Body={Body}",
                            string.IsNullOrWhiteSpace(result.Body) ? "<empty>" : (result.Body.Length > 800 ? result.Body.Substring(0, 800) + "..." : result.Body));
                        success = false;
                        continue;
                    }

                    var failed = deleteResponse.Data.Where(d => !string.Equals(d.Status, "success", StringComparison.OrdinalIgnoreCase)).ToList();
                    if (failed.Count > 0)
                    {
                        var sample = JsonSerializer.Serialize(failed.Take(5));
                        _logger.LogWarning("Zoho delete (Products) had failures in batch {Current}/{Total}. FailedCount={FailedCount}. Sample={Sample}",
                            currentBatch, totalBatches, failed.Count, sample);
                        success = false;
                        continue;
                    }

                    _logger.LogInformation("Successfully deleted {Count} Zoho Products (batch {Current}/{Total})", batchList.Count, currentBatch, totalBatches);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Exception while deleting Zoho Products batch {Current}/{Total}", currentBatch, totalBatches);
                    success = false;
                }

                if (delayMsBetweenBatches > 0 && currentBatch < totalBatches)
                    await Task.Delay(delayMsBetweenBatches);
            }

            return success;
        }

        public async Task<bool> DeleteHealthEntitiesFromZohoByLocalIdsBulkAsync(IEnumerable<int> healthEntityIds, int batchSize = 100, int delayMsBetweenBatches = 1000)
        {
            if (healthEntityIds == null)
            {
                _logger.LogWarning("DeleteHealthEntitiesFromZohoByLocalIdsBulkAsync called with null healthEntityIds");
                return true;
            }

            var localIds = healthEntityIds.Where(id => id > 0).Distinct().ToList();
            if (localIds.Count == 0)
            {
                _logger.LogWarning("DeleteHealthEntitiesFromZohoByLocalIdsBulkAsync called with empty healthEntityIds");
                return true;
            }

            var zohoIds = await _healthEntityRepository
                .GetAllAsNoTracking()
                .Where(h => h.HealthEntityTypeId == 1 && localIds.Contains(h.Id) && !string.IsNullOrWhiteSpace(h.ZohoRecordId))
                .Select(h => h.ZohoRecordId)
                .Distinct()
                .ToListAsync();

            return await DeleteHealthEntitiesFromZohoBulkAsync(zohoIds, batchSize, delayMsBetweenBatches);
        }

        private async Task<List<string>> GetProductIdsFromZohoAsync(int takeCount)
        {
            takeCount = takeCount <= 0 ? 0 : takeCount;
            var ids = new List<string>();
            if (takeCount == 0)
                return ids;

            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            string pageToken = null;
            bool moreRecords = true;
            var fields = "id";

            while (moreRecords && ids.Count < takeCount)
            {
                var url = BuildApiUrl($"{ProductsEndpoint}?per_page=200&fields={fields}" +
                                      (pageToken != null ? $"&page_token={pageToken}" : ""));

                _logger.LogInformation("Fetching product ids from Zoho - PageToken: {PageToken}", pageToken);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Zoho API Error (Products list) - Status: {StatusCode}, Response: {Response}",
                        response.StatusCode, responseContent);
                    throw new HttpRequestException($"Zoho Products list request failed with status code {response.StatusCode}: {responseContent}");
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);

                if (result?.Data != null && result.Data.Any())
                {
                    foreach (var p in result.Data)
                    {
                        if (!string.IsNullOrWhiteSpace(p?.Id))
                            ids.Add(p.Id);
                        if (ids.Count >= takeCount)
                            break;
                    }

                    pageToken = result.Info?.NextPageToken;
                    moreRecords = result.Info?.MoreRecords ?? false;
                }
                else
                {
                    moreRecords = false;
                }
            }

            return ids;
        }

        public async Task<bool> DeleteFirstNHealthEntitiesFromZohoAsync(int count)
        {
            if (count <= 0)
            {
                _logger.LogWarning("Invalid count provided for health entity deletion");
                return false;
            }

            try
            {
                _logger.LogInformation("Starting to delete first {Count} health entities (Products) from Zoho CRM", count);

                var ids = await GetProductIdsFromZohoAsync(count);
                if (ids == null || ids.Count == 0)
                {
                    _logger.LogInformation("No Zoho Products found to delete");
                    return true;
                }

                var ok = await DeleteHealthEntitiesFromZohoBulkAsync(ids, batchSize: 100, delayMsBetweenBatches: 1000);
                return ok;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting first {Count} health entities from Zoho", count);
                throw;
            }
        }

        public async Task<bool> DeleteAllHealthEntitiesFromZohoAsync(int batchSize = 100, int delayMsBetweenBatches = 1000)
        {
            try
            {
                var zohoIds = await _healthEntityRepository
                    .GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == 1 && !string.IsNullOrWhiteSpace(h.ZohoRecordId))
                    .Select(h => h.ZohoRecordId)
                    .Distinct()
                    .ToListAsync();

                return await DeleteHealthEntitiesFromZohoBulkAsync(zohoIds, batchSize, delayMsBetweenBatches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ALL HealthEntities from Zoho");
                return false;
            }
        }

        public async Task<ZohoDeleteReportDto> DeleteAllHealthEntitiesFromZohoWithReportAsync(int batchSize = 100, int delayMsBetweenBatches = 1000)
        {
            batchSize = batchSize <= 0 ? 100 : batchSize;
            batchSize = Math.Min(batchSize, 100);
            delayMsBetweenBatches = delayMsBetweenBatches < 0 ? 0 : delayMsBetweenBatches;

            var report = new ZohoDeleteReportDto();

            try
            {
                var zohoIds = await _healthEntityRepository
                    .GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == 1 && !string.IsNullOrWhiteSpace(h.ZohoRecordId))
                    .Select(h => h.ZohoRecordId)
                    .Distinct()
                    .ToListAsync();

                var ids = zohoIds
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .Select(id => id.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                report.TotalIds = ids.Count;
                report.TotalBatches = ids.Count == 0 ? 0 : (int)Math.Ceiling(ids.Count / (double)batchSize);

                if (ids.Count == 0)
                    return report;

                var deletedBestEffort = 0;
                var currentBatch = 0;

                foreach (var batch in ids.Batch(batchSize))
                {
                    currentBatch++;
                    var batchList = batch
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    if (batchList.Count == 0)
                        continue;

                    var result = await DeleteProductsBulkWithDetailsAsync(batchList);
                    if (!result.Success)
                    {
                        report.FailedBatches++;
                        var body = result.Body ?? string.Empty;
                        var snippet = body.Length > 1200 ? body.Substring(0, 1200) + "..." : body;

                        var note = result.StatusCode == 429 ? "Rate limit (HTTP 429)"
                            : result.StatusCode == 401 ? "Unauthorized (token/scopes)"
                            : result.StatusCode == 403 ? "Forbidden (token/scopes/permissions)"
                            : result.StatusCode == 400 ? "Bad request (invalid IDs / already deleted / invalid module)"
                            : (!result.StatusCode.HasValue ? "Exception before/while calling Zoho" : null);

                        report.Failures.Add(new ZohoDeleteBatchFailureDto
                        {
                            BatchNumber = currentBatch,
                            BatchSize = batchList.Count,
                            StatusCode = result.StatusCode,
                            BodySnippet = string.IsNullOrWhiteSpace(snippet) ? null : snippet,
                            Note = note
                        });
                    }
                    else
                    {
                        var deleteResponse = JsonSerializer.Deserialize<ZohoDeleteResponse>(result.Body ?? string.Empty,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        if (deleteResponse?.Data == null || deleteResponse.Data.Count == 0)
                        {
                            report.FailedBatches++;
                            report.Failures.Add(new ZohoDeleteBatchFailureDto
                            {
                                BatchNumber = currentBatch,
                                BatchSize = batchList.Count,
                                StatusCode = result.StatusCode,
                                BodySnippet = string.IsNullOrWhiteSpace(result.Body) ? null : (result.Body.Length > 1200 ? result.Body.Substring(0, 1200) + "..." : result.Body),
                                Note = "Unexpected delete response shape"
                            });
                        }
                        else
                        {
                            var failed = deleteResponse.Data.Where(d => !string.Equals(d.Status, "success", StringComparison.OrdinalIgnoreCase)).ToList();
                            if (failed.Count > 0)
                            {
                                report.FailedBatches++;
                                var sample = JsonSerializer.Serialize(failed.Take(10));
                                report.Failures.Add(new ZohoDeleteBatchFailureDto
                                {
                                    BatchNumber = currentBatch,
                                    BatchSize = batchList.Count,
                                    StatusCode = result.StatusCode,
                                    BodySnippet = sample.Length > 1200 ? sample.Substring(0, 1200) + "..." : sample,
                                    Note = "Zoho reported per-record delete failures"
                                });
                            }
                            else
                            {
                                deletedBestEffort += batchList.Count;
                            }
                        }
                    }

                    if (delayMsBetweenBatches > 0 && currentBatch < report.TotalBatches)
                        await Task.Delay(delayMsBetweenBatches);
                }

                report.DeletedCountBestEffort = deletedBestEffort;
                return report;
            }
            catch (Exception ex)
            {
                report.Error = $"{ex.GetType().Name}: {ex.Message}";
                _logger.LogError(ex, "Error deleting ALL HealthEntities from Zoho (report)");
                return report;
            }
        }

        /// <summary>
        /// DANGEROUS: Deletes ALL Zoho Product records that are linked to local HealthEntities (TypeId=1) via ZohoRecordId.
        /// This does NOT delete local HealthEntities; it only deletes Zoho-side records.
        /// </summary>
        public async Task<int> TruncateAllHealthEntitiesFromZohoAsync(int batchSize = 100, int delayMsBetweenBatches = 1000)
        {
            try
            {
                var report = await TruncateAllHealthEntitiesFromZohoWithReportAsync(batchSize, delayMsBetweenBatches);
                return report?.DeletedCountBestEffort ?? 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error truncating HealthEntities from Zoho");
                return 0;
            }
        }

        public async Task<ZohoTruncateReportDto> TruncateAllHealthEntitiesFromZohoWithReportAsync(int batchSize = 100, int delayMsBetweenBatches = 1000)
        {
            batchSize = batchSize <= 0 ? 100 : batchSize;
            delayMsBetweenBatches = delayMsBetweenBatches < 0 ? 0 : delayMsBetweenBatches;

            var report = new ZohoTruncateReportDto();

            if (batchSize <= 5 && delayMsBetweenBatches > 0 && delayMsBetweenBatches < 250)
                _logger.LogWarning("Very aggressive delete settings detected (batchSize={BatchSize}, delayMsBetweenBatches={Delay}ms). This may trigger Zoho rate limiting (HTTP 429).", batchSize, delayMsBetweenBatches);

            try
            {
                var zohoIds = await _healthEntityRepository
                    .GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == 1 && !string.IsNullOrWhiteSpace(h.ZohoRecordId))
                    .Select(h => h.ZohoRecordId)
                    .Distinct()
                    .ToListAsync();

                if (zohoIds == null || zohoIds.Count == 0)
                {
                    _logger.LogInformation("No linked HealthEntities found to delete from Zoho (ZohoRecordId is empty)");
                    return report;
                }

                report.TotalLocalZohoIds = zohoIds.Count;
                var totalBatches = (int)Math.Ceiling(zohoIds.Count / (double)batchSize);
                report.TotalBatches = totalBatches;

                var deletedCount = 0;
                var currentBatch = 0;

                //   _logger.LogWarning("🧹 Starting TRUNCATE of HealthEntities from Zoho. Total Zoho IDs to delete: {Total}", zohoIds.Count);

                foreach (var batch in zohoIds.Batch(batchSize))
                {
                    currentBatch++;
                    var batchIds = batch
                        .Where(id => !string.IsNullOrWhiteSpace(id))
                        .Select(id => id.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    //if (batchIds.Count == 0)
                    //    continue;

                    //   _logger.LogInformation("🗑️ Deleting Zoho Products batch {Current}/{TotalBatches} (Count={Count})", currentBatch, totalBatches, batchIds.Count);

                    var result = await DeleteProductsBulkWithDetailsAsync(batchIds);
                    if (result.Success)
                    {
                        deletedCount += batchIds.Count;
                    }
                    else
                    {
                        report.FailedBatches++;

                        var body = result.Body ?? string.Empty;
                        var snippet = body.Length > 1200 ? body.Substring(0, 1200) + "..." : body;

                        var note = string.Empty;
                        if (result.StatusCode == 429) note = "Rate limit (HTTP 429)";
                        else if (result.StatusCode == 401) note = "Unauthorized (token/scopes)";
                        else if (result.StatusCode == 403) note = "Forbidden (token/scopes/permissions)";
                        else if (result.StatusCode == 400) note = "Bad request (invalid IDs / already deleted / invalid module)";
                        else if (!result.StatusCode.HasValue) note = "Exception before/while calling Zoho (auth/token/network/config)";

                        report.Failures.Add(new ZohoTruncateBatchFailureDto
                        {
                            BatchNumber = currentBatch,
                            BatchSize = batchIds.Count,
                            StatusCode = result.StatusCode,
                            BodySnippet = string.IsNullOrWhiteSpace(snippet) ? null : snippet,
                            Note = string.IsNullOrWhiteSpace(note) ? null : note
                        });

                        _logger.LogWarning("⚠️ Batch {Current}/{TotalBatches} failed to delete from Zoho. StatusCode={Status}", currentBatch, totalBatches, result.StatusCode);
                    }

                    if (delayMsBetweenBatches > 0 && currentBatch < totalBatches)
                        await Task.Delay(delayMsBetweenBatches);
                }

                report.DeletedCountBestEffort = deletedCount;
                _logger.LogWarning("✅ Truncate from Zoho finished. Deleted (best-effort): {Deleted}/{Total}", deletedCount, zohoIds.Count);
                return report;
            }
            catch (Exception ex)
            {
                report.Error = $"{ex.GetType().Name}: {ex.Message}";
                _logger.LogError(ex, "Error truncating HealthEntities from Zoho (report)");
                return report;
            }
        }

        public async Task<int> CountZohoHealthEntityTruncateCandidatesAsync()
        {
            try
            {
                return await _healthEntityRepository
                    .GetAllAsNoTracking()
                    .Where(h => h.HealthEntityTypeId == 1 && !string.IsNullOrWhiteSpace(h.ZohoRecordId))
                    .Select(h => h.ZohoRecordId)
                    .Distinct()
                    .CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error counting Zoho truncate candidates");
                return 0;
            }
        }

        public async Task<bool> ZohoProductExistsAsync(string zohoProductId)
        {
            if (string.IsNullOrWhiteSpace(zohoProductId))
                return false;

            try
            {
                var product = await GetProductByIdAsync(zohoProductId.Trim());
                return product != null && !string.IsNullOrWhiteSpace(product.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking Zoho product existence for id={ZohoProductId}", zohoProductId);
                return false;
            }
        }

        public async Task<int> ClearZohoRecordIdsForClinicsAsync(bool dryRun = true)
        {
            try
            {
                var entities = await _healthEntityRepository
                    .GetAll()
                    .Where(h => h.HealthEntityTypeId == 1 && !string.IsNullOrWhiteSpace(h.ZohoRecordId))
                    .ToListAsync();

                if (dryRun)
                    return entities.Count;

                foreach (var entity in entities)
                {
                    entity.ZohoRecordId = null;
                    _healthEntityRepository.Update(entity);
                }

                _unitOfWork.Commit();
                return entities.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error clearing local ZohoRecordId for clinics");
                return 0;
            }
        }

        // ===================== UTILITY Operations =====================
        public async Task<IEnumerable<string>> GetAllCategoriesAsync()
        {
            var products = await GetAllProductsAsync();
            return products
                .Select(ToZohoProductDto)
                .Where(p => p != null && !string.IsNullOrWhiteSpace(p.ProductCategory))
                .Select(p => p.ProductCategory)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }

        public async Task<IEnumerable<string>> GetAllManufacturersAsync()
        {
            var products = await GetAllProductsAsync();
            return products
                .Select(ToZohoProductDto)
                .Where(p => p != null && !string.IsNullOrWhiteSpace(p.Manufacturer))
                .Select(p => p.Manufacturer)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(m => m)
                .ToList();
        }

        public async Task<IEnumerable<string>> GetAllServicesAsync()
        {
            var products = await GetAllProductsAsync();
            return products
                .Where(p => p.Service != null && p.Service.Any())
                .SelectMany(p => p.Service)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(s => s)
                .ToList();
        }

        public async Task<IEnumerable<string>> GetAllFeaturesAsync()
        {
            var products = await GetAllProductsAsync();
            return products
                .Where(p => p.Feature != null && p.Feature.Any())
                .SelectMany(p => p.Feature)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(f => f)
                .ToList();
        }

        public async Task<bool> UpdateProductQuantityAsync(string productId, decimal newQuantity)
        {
            if (string.IsNullOrWhiteSpace(productId) || newQuantity < 0)
            {
                _logger.LogWarning("UpdateProductQuantityAsync called with invalid parameters");
                return false;
            }

            var product = await GetProductByIdAsync(productId);
            if (product == null) return false;

            var mapped = ToZohoProductDto(product);
            mapped.QuantityInStock = newQuantity;
            return await UpdateProductAsync(productId, mapped);
        }

        public async Task<int> ImportProductsFromZohoAsync()
        {
            _logger.LogInformation("Starting import of products from Zoho");
            var products = await GetAllProductsAsync();

            if (!products.Any())
            {
                _logger.LogWarning("No products found in Zoho");
                return 0;
            }

            _logger.LogInformation("Successfully imported {Count} products from Zoho", products.Count());
            return products.Count();
        }

        public async Task<bool> SyncProductsToLocalAsync()
        {
            _logger.LogInformation("Syncing products from Zoho to local database");
            var products = await GetAllProductsAsync();

            if (!products.Any())
            {
                _logger.LogWarning("No products to sync");
                return false;
            }

            _logger.LogInformation("Synced {Count} products from Zoho", products.Count());
            return true;
        }

        public async Task<string> RefreshAccessTokenAsync()
        {
            if (_sharedZohoTokenService != null)
                return _lastSharedZohoToken = await _sharedZohoTokenService.RefreshAfterRejectionAsync(_lastSharedZohoToken);

            try
            {
                _sharedAccessToken = null;
                _sharedTokenExpiryTime = DateTime.MinValue;
                var token = await GetAccessTokenAsync();
                _logger.LogInformation("Access token refreshed successfully");
                return token;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing access token");
                throw;
            }
        }


        public async Task<int?> UpsertHealthEntityFromProductAsync(string zohoProductId, string Code = "")
        {
            if (string.IsNullOrWhiteSpace(zohoProductId))
            {
                _logger.LogWarning("UpsertHealthEntityFromProductAsync called with empty zohoProductId");
                return null;
            }

            try
            {

                var all = await GetAllProductsAsync(zohoProductId, Code);
                //var product = all.FirstOrDefault(p => string.Equals(p.Id, zohoProductId, StringComparison.OrdinalIgnoreCase));

                if (all == null)
                {
                    _logger.LogWarning("Zoho Product not found. ZohoId: {ZohoId}", zohoProductId);
                    return null;
                }

                var allDto = ToZohoProductDto(all);
                ApplyPhoneFallbackFromByIdDto(allDto, all);

                var polyClinicZohoId = all?.PolyClinic?.Id?.Trim();
                if (!string.IsNullOrWhiteSpace(polyClinicZohoId))
                {
                    _logger.LogInformation("Resolved PolyClinic lookup ZohoId: {ZohoId}", polyClinicZohoId);
                }

                Guid? codeGuid = null;
                var returnedCode = !string.IsNullOrWhiteSpace(all?.Code) ? all.Code.Trim() : null;
                var codeToResolve = !string.IsNullOrWhiteSpace(Code) ? Code.Trim() : returnedCode;
                if (!string.IsNullOrWhiteSpace(codeToResolve) && Guid.TryParse(codeToResolve, out var parsedCode))
                {
                    codeGuid = parsedCode;
                }

                int? polyInfoId = null;
                Poly_info polyInfo = null;

                if (codeGuid.HasValue)
                {
                    polyInfo = _polyInfoRepository
                        .GetAllAsNoTracking()
                        .FirstOrDefault(x => x.Code == codeGuid.Value);
                }

                if (polyInfo == null)
                {
                    var polyZohoId = !string.IsNullOrWhiteSpace(polyClinicZohoId)
                        ? polyClinicZohoId
                        : (!string.IsNullOrWhiteSpace(all?.Id) ? all.Id.Trim()
                            : (!string.IsNullOrWhiteSpace(zohoProductId) ? zohoProductId.Trim() : null));

                    if (!string.IsNullOrWhiteSpace(polyZohoId))
                    {
                        polyInfo = _polyInfoRepository
                            .GetAllAsNoTracking()
                            .FirstOrDefault(x => x.ZohoId == polyZohoId);
                    }
                }

                if (polyInfo != null)
                {
                    polyInfoId = polyInfo.Id;
                    _logger.LogInformation("Resolved Poly_infoID {PolyInfoId} using returned Code/PolyClinic.ZohoId. Product ZohoId: {ZohoProductId}", polyInfoId, allDto.Id ?? zohoProductId);
                }


                var existing = _healthEntityRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefault(h =>
                        (!string.IsNullOrWhiteSpace(all.Id) && h.ZohoRecordId == all.Id)
                        || (!string.IsNullOrWhiteSpace(allDto.Id) && h.ZohoRecordId == allDto.Id)
                        || (codeGuid.HasValue && h.Code == codeGuid.Value));


                int? areaId = null, cityId = null, subAreaId = null;
                if (!string.IsNullOrWhiteSpace(allDto.Area))
                {
                    var area = _area.GetAllAsNoTracking().FirstOrDefault(a => a.Name == allDto.Area || a.NameAr == allDto.Area);
                    if (area != null) areaId = area.Id;
                }
                if (!string.IsNullOrWhiteSpace(allDto.City))
                {
                    var city = _city.GetAllAsNoTracking().FirstOrDefault(c => c.Name == allDto.City || c.NameAr == allDto.City);
                    if (city != null) cityId = city.Id;
                }
                if (!string.IsNullOrWhiteSpace(allDto.SubArea))
                {
                    var subArea = _subArea.GetAllAsNoTracking().FirstOrDefault(sa => sa.NameEn == allDto.SubArea || sa.NameAr == allDto.SubArea);
                    if (subArea != null) subAreaId = subArea.Id;
                }

                if (existing == null)
                {
                    var entity = new HealthEntity
                    {
                        HealthEntityTypeId = 6,
                        Name = allDto.ProductName,
                        NameAr = allDto.ProductNameArabic,
                        Email = allDto.Email,
                        Address = allDto.Address,
                        Street = allDto.Street,
                        BlockNo = allDto.BuildingNumber?.ToString(),
                        FloorNo = allDto.FloorNumber,
                        ApartmentNo = allDto.ApartmentNumber,
                        FixedFee = allDto.FixedFee != null ? (decimal.TryParse(allDto.FixedFee, out var fee) ? fee : (decimal?)null) : null,
                        Inactive = !allDto.IsActive,
                        IsApproved = true,
                        CreatedDate = DateTime.Now,
                        AreaId = areaId,
                        CityId = cityId,
                        SubAreaID = subAreaId,
                        Poly_infoID = polyInfoId,
                        ZohoRecordId = allDto.Id
                    };


                    if (allDto.RecordImage != null)
                    {
                        var logoPath = await TryDownloadProductImageAsync(allDto.Id, allDto.RecordImage);
                        if (!string.IsNullOrWhiteSpace(logoPath))
                        {
                            entity.Logo = logoPath;
                            _logger.LogInformation("Logo saved for HealthEntity: {LogoPath}", logoPath);
                        }
                    }

                    await _healthEntityRepository.AddAsync(entity);
                    _unitOfWork.Commit();

                    _logger.LogInformation("Created HealthEntity from Zoho Product. HealthEntityId: {Id}", entity.Id);

                    if (!string.IsNullOrWhiteSpace(allDto.DoctorNationalId2))
                    {
                        await LinkDoctorByNationalIdAsync(entity.Id, allDto.DoctorNationalId2);
                    }
                    else if (allDto.Doctor != null && !string.IsNullOrWhiteSpace(allDto.Doctor.Id))
                    {
                        await LinkDoctorToHealthEntityAsync(entity.Id, allDto.Doctor.Id);
                    }
                    if (allDto.Service != null && allDto.Service.Any())
                        await LinkServicesToHealthEntityAsync(entity.Id, allDto.Service);
                    if (allDto.Features != null && allDto.Features.Any())
                        await LinkFeaturesToHealthEntityAsync(entity.Id, allDto.Features);
                    await CreateHealthEntityPhonesAsync(entity.Id, allDto);

                    return entity.Id;
                }
                else
                {
                    existing.Email = allDto.Email;
                    existing.Address = allDto.Address;
                    existing.Street = allDto.Street;
                    existing.BlockNo = allDto.BuildingNumber?.ToString();
                    existing.FloorNo = allDto.FloorNumber;
                    existing.ApartmentNo = allDto.ApartmentNumber;
                    existing.FixedFee = allDto.FixedFee != null ? (decimal.TryParse(allDto.FixedFee, out var fee) ? fee : (decimal?)null) : existing.FixedFee;
                    existing.Inactive = !allDto.IsActive;
                    existing.AreaId = areaId;
                    existing.CityId = cityId;
                    existing.SubAreaID = subAreaId;
                    if (polyInfoId.HasValue)
                        existing.Poly_infoID = polyInfoId.Value;
                    existing.ZohoRecordId = allDto.Id;

                    if (allDto.RecordImage != null)
                    {
                        var logoPath = await TryDownloadProductImageAsync(allDto.Id, allDto.RecordImage);
                        if (!string.IsNullOrWhiteSpace(logoPath))
                        {
                            existing.Logo = logoPath;
                            _logger.LogInformation("Logo updated for HealthEntity: {LogoPath}", logoPath);
                        }
                    }

                    _healthEntityRepository.Update(existing);
                    _unitOfWork.Commit();

                    _logger.LogInformation("Updated HealthEntity from Zoho Product. HealthEntityId: {Id}", existing.Id);

                    if (!string.IsNullOrWhiteSpace(allDto.DoctorNationalId2))
                    {
                        await LinkDoctorByNationalIdAsync(existing.Id, allDto.DoctorNationalId2);
                    }

                    else if (allDto.Doctor != null && !string.IsNullOrWhiteSpace(allDto.Id))
                    {
                        await LinkDoctorToHealthEntityAsync(existing.Id, allDto.Doctor.Id);
                    }

                    if (allDto.Service != null && allDto.Service.Any())
                        await LinkServicesToHealthEntityAsync(existing.Id, allDto.Service);
                    if (allDto.Features != null && allDto.Features.Any())
                        await LinkFeaturesToHealthEntityAsync(existing.Id, allDto.Features);

                    await CreateHealthEntityPhonesAsync(existing.Id, allDto);

                    return existing.Id;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting HealthEntity from Zoho Product. ZohoId: {ZohoId}", zohoProductId);
                return null;
            }
        }

        // Creates or updates a local HealthEntity based on a Zoho Product (identified by Product_Code)
        public async Task<int?> UpsertHealthEntityByCodeAsync(string productCode)
        {
            if (string.IsNullOrWhiteSpace(productCode))
            {
                _logger.LogWarning("UpsertHealthEntityByCodeAsync called with empty productCode");
                return null;
            }

            try
            {
                var product = await GetProductByCodeAsync(productCode);

                if (product == null)
                {
                    _logger.LogWarning("Zoho Product not found. ProductCode: {ProductCode}", productCode);
                    return null;
                }

                return await UpsertHealthEntityFromProductAsync(product.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting HealthEntity from Zoho Product by Code. ProductCode: {ProductCode}", productCode);
                return null;
            }
        }

        private async Task<string> GetClinicZohoIdAsync(string clinicCodeOrZohoId)
        {
            if (string.IsNullOrWhiteSpace(clinicCodeOrZohoId))
                return null;

            try
            {
                var key = clinicCodeOrZohoId.Trim();

                var polyByZoho = _polyInfoRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefault(x => x.ZohoId == key);
                if (polyByZoho != null && !string.IsNullOrWhiteSpace(polyByZoho.ZohoId))
                {
                    return polyByZoho.ZohoId;
                }

                if (Guid.TryParse(key, out var codeGuid))
                {
                    var polyByCode = _polyInfoRepository
                        .GetAllAsNoTracking()
                        .FirstOrDefault(x => x.Code == codeGuid);
                    if (polyByCode != null && !string.IsNullOrWhiteSpace(polyByCode.ZohoId))
                    {
                        return polyByCode.ZohoId;
                    }
                }

                var byCode = await GetProductByCodeAsync(key);
                if (byCode != null && !string.IsNullOrWhiteSpace(byCode.Id))
                {
                    return byCode.Id;
                }

                var byId = await GetProductByIdAsync(key);
                if (byId != null && !string.IsNullOrWhiteSpace(byId.Id))
                {
                    return byId.Id;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving Clinic ZohoId from key: {Key}", clinicCodeOrZohoId);
                return null;
            }
        }

        private async Task<string> GetDoctorNationalIdAsync(string doctorZohoId)
        {
            return await GetClinicZohoIdAsync(doctorZohoId);
        }

        private async Task<string> GetFieldIdAsync(string apiName, string module = "Products")
        {
            var url = BuildApiUrl($"settings/fields?module={Uri.EscapeDataString(module)}");

            try
            {
                _logger.LogInformation("Attempting to fetch field '{FieldName}' metadata from Zoho {Module} module. URL: {Url}",
                    apiName, module, url);

                using var client = await GetAuthenticatedHttpClientAsync();
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                _logger.LogDebug("Sending GET request to Zoho Settings API: {Url}", url);

                var response = await client.GetAsync(url);
                var json = await response.Content.ReadAsStringAsync();

                _logger.LogDebug("Zoho Settings API response status: {StatusCode}", response.StatusCode);

                if (!response.IsSuccessStatusCode)
                {
                    // Check for OAuth scope error
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && json.Contains("OAUTH_SCOPE_MISMATCH"))
                    {
                        var errorMsg = "Zoho OAuth scope error: The access token doesn't have the required 'ZohoCRM.settings.fields.READ' scope. " +
                                       "To push subspecialties to Zoho, you need to update your OAuth scopes in Zoho API Console: " +
                                       "1. Go to https://api-console.zoho.com/ " +
                                       "2. Edit your app and add 'ZohoCRM.settings.fields.READ' and 'ZohoCRM.settings.fields.UPDATE' scopes " +
                                       "3. Re-authorize the application to get a new access token with these scopes.";
                        _logger.LogError(errorMsg);
                        throw new Exception(errorMsg);
                    }
                    if (json.Contains("INVALID_MODULE", StringComparison.OrdinalIgnoreCase))
                    {
                        var errorMsg = $"Invalid module name '{module}'. Verify the API Name in Zoho (Setup -> Developer Space -> APIs) and ensure ClinicScheduleModuleName in settings matches it.";
                        _logger.LogError("{ErrorMsg} | Response: {Response}", errorMsg, json);
                        throw new Exception(errorMsg);
                    }
                    throw new Exception($"Failed to fetch fields from Zoho. Status={response.StatusCode}, Body={json}");
                }

                using var doc = JsonDocument.Parse(json);
                foreach (var field in doc.RootElement.GetProperty("fields").EnumerateArray())
                {
                    var fieldApiName = field.GetProperty("api_name").GetString();
                    if (string.Equals(fieldApiName, apiName, StringComparison.OrdinalIgnoreCase))
                    {
                        var fieldId = field.GetProperty("id").GetString()!;
                        _logger.LogInformation("Successfully retrieved field ID '{FieldId}' for field '{FieldName}'", fieldId, apiName);
                        return fieldId;
                    }
                }

                throw new Exception($"Field '{apiName}' not found in Zoho {module} fields.");
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx,
                    "❌ NETWORK ERROR: Cannot reach Zoho API at {Url}\n" +
                    "Possible causes:\n" +
                    "  1. Internet connection is not active\n" +
                    "  2. Firewall/proxy is blocking access to www.zohoapis.com\n" +
                    "  3. DNS cannot resolve www.zohoapis.com\n" +
                    "  4. Zoho API service is temporarily unavailable\n" +
                    "Please verify your network settings and try again.", url);
                throw new Exception($"❌ Failed to connect to Zoho API at {url}. Please check your internet connection and firewall settings.", httpEx);
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogError(timeoutEx, "❌ TIMEOUT: Zoho API at {Url} did not respond within 30 seconds", url);
                throw new Exception($"❌ Timeout connecting to Zoho API. The service is not responding. Please try again later.", timeoutEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting field ID from Zoho for field: {ApiName} in module: {Module}", apiName, module);
                throw;
            }
        }
        // Method to get the existing picklist values from Zoho (Optional for deduplication)
        private async Task<List<string>> GetExistingPickListValuesAsync(string fieldId)
        {
            try
            {
                // Zoho يتطلب module parameter في الـ URL
                var url = $"https://www.zohoapis.com/crm/v2/settings/fields/{fieldId}?module={Uri.EscapeDataString(_clinicScheduleModule)}";
                using var client = await GetAuthenticatedHttpClientAsync();

                _logger.LogInformation("Fetching existing picklist values from Zoho for field: {FieldId}", fieldId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // Check for OAuth scope error
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && responseContent.Contains("OAUTH_SCOPE_MISMATCH"))
                    {
                        _logger.LogError(
                            "OAuth scope error: Cannot access Zoho field settings. Status: {Status}, Body: {Body}",
                            response.StatusCode,
                            responseContent);
                        throw new Exception("Missing required OAuth scope 'ZohoCRM.settings.fields.READ'. Please update your Zoho API scopes.");
                    }

                    _logger.LogError(
                        "Failed to retrieve existing picklist values. Status: {Status}, Body: {Body}",
                        response.StatusCode,
                        responseContent);
                    return new List<string>();
                }

                // Parse the Zoho response to extract existing picklist values
                _logger.LogDebug("Zoho picklist response: {Response}", responseContent.Length > 500 ? responseContent.Substring(0, 500) + "..." : responseContent);

                using var doc = JsonDocument.Parse(responseContent);
                var values = new List<string>();

                if (doc.RootElement.TryGetProperty("fields", out var fieldsArray) && fieldsArray.ValueKind == JsonValueKind.Array)
                {
                    foreach (var field in fieldsArray.EnumerateArray())
                    {
                        if (field.TryGetProperty("pick_list_values", out var pickListValues) && pickListValues.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in pickListValues.EnumerateArray())
                            {
                                if (item.TryGetProperty("display_value", out var displayValue) && displayValue.ValueKind == JsonValueKind.String)
                                {
                                    var val = displayValue.GetString();
                                    if (!string.IsNullOrWhiteSpace(val))
                                        values.Add(val);
                                }
                                else if (item.TryGetProperty("actual_value", out var actualValue) && actualValue.ValueKind == JsonValueKind.String)
                                {
                                    var val = actualValue.GetString();
                                    if (!string.IsNullOrWhiteSpace(val))
                                        values.Add(val);
                                }
                            }
                        }
                    }
                }

                _logger.LogInformation("Found {Count} existing picklist values in Zoho", values.Count);

                return values;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "Network error while fetching picklist values from Zoho for field: {FieldId}. " +
                    "Please check your internet connection and firewall settings.", fieldId);
                throw new Exception($"Failed to connect to Zoho API. Error: {httpEx.Message}", httpEx);
            }
            catch (TaskCanceledException timeoutEx)
            {
                _logger.LogError(timeoutEx, "Request timeout while fetching picklist values from Zoho. The API took too long to respond (>30 seconds)");
                throw new Exception("Request timeout. Zoho API is not responding. Please try again later.", timeoutEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting existing picklist values from Zoho for field: {FieldId}", fieldId);
                throw;
            }
        }
        public async Task<IEnumerable<string>> GetAllAreaNameAsync()
        {
            var cities = await _featuresRepository
                .GetAllAsNoTracking()
                .ToListAsync();

            return cities
                .Select(c => c.Name)
                .OrderBy(n => n);
        }
        public async Task<bool> PushSubspecialtiesToZohoAsync()
        {
            try
            {
                var names = await GetAllAreaNameAsync();
                if (names == null || !names.Any())
                {
                    _logger.LogWarning("No specialist names found in database to push to Zoho");
                    return false;
                }

                var distinctNames = names
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Select(n => n.Trim())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(n => n)
                    .ToList();

                if (!distinctNames.Any())
                {
                    _logger.LogWarning("No valid specialist names to push to Zoho after filtering");
                    return false;
                }

                _logger.LogInformation("Found {Count} distinct specialist names to push to Zoho", distinctNames.Count);

                string fieldId;
                try
                {
                    // Use Clinic Schedule custom module (CustomModule2)
                    fieldId = await GetFieldIdAsync("Feature", _clinicScheduleModule);
                    _logger.LogInformation("Retrieved Zoho field ID: {FieldId} for City", fieldId);
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("OAUTH_SCOPE_MISMATCH") || ex.Message.Contains("ZohoCRM.settings.fields.READ"))
                    {
                        _logger.LogWarning("Cannot push subspecialties to Zoho: Missing required OAuth scopes (ZohoCRM.settings.fields.READ and ZohoCRM.settings.fields.UPDATE). " +
                                          "To enable this feature, update your Zoho OAuth scopes at https://api-console.zoho.com/ and re-authorize. " +
                                          "Subspecialty names to add manually in Zoho: {Names}",
                                          string.Join(", ", distinctNames.Take(10)) + (distinctNames.Count > 10 ? $" ... and {distinctNames.Count - 10} more" : ""));
                        return false;
                    }
                    throw;
                }

                var existingValues = await GetExistingPickListValuesAsync(fieldId);

                var newPickListValues = distinctNames
                    .Where(n => !existingValues.Contains(n, StringComparer.OrdinalIgnoreCase))
                    .Select(n => new
                    {
                        display_value = n,
                        actual_value = n
                    })
                    .ToList();

                if (!newPickListValues.Any())
                {
                    _logger.LogInformation("No new Subspecialties to push to Zoho.");
                    return true;
                }

                var fieldObject = new
                {
                    id = fieldId,
                    pick_list_values = newPickListValues
                };

                var payload = new
                {
                    fields = new[] { fieldObject }
                };

                // Zoho يتطلب module parameter في الـ URL
                var url = BuildApiUrl($"settings/fields/{fieldId}?module={Uri.EscapeDataString(_clinicScheduleModule)}");

                using var client = await GetAuthenticatedHttpClientAsync();

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json");

                _logger.LogInformation(
                    "Zoho request: PATCH {Url}", url);

                // استخدام PATCH لتحديث picklist values في Zoho
                var response = await client.PatchAsync(url, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError(
                        "Zoho picklist update failed. Status: {Status}, Body: {Body}",
                        response.StatusCode,
                        responseContent);

                    return false;
                }

                _logger.LogInformation(
                    "Successfully pushed {Count} new Subspecialties to Zoho picklist",
                    newPickListValues.Count);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing subspecialties to Zoho CRM");
                return false;
            }
        }

        // ===================== Image Download/Save Methods =====================
        /// <summary>
        /// Download and save Record_Image from Zoho Product using the same fallback strategy as ZohoCrmService.
        /// Order: fields_attachment_id -> file_id -> /Products/{id}/photo -> direct URL (download_url or raw string).
        /// </summary>
        private async Task<string> TryDownloadProductImageAsync(string productId, object imageField)
        {
            if (string.IsNullOrWhiteSpace(productId) || imageField == null)
                return null;

            try
            {
                var (fieldsAttachmentId, fileId, downloadUrl) = ExtractZohoImageIds(imageField);

                // 1) fields_attachment_id
                if (!string.IsNullOrWhiteSpace(fieldsAttachmentId))
                {
                    var path = await DownloadAndSaveProductFieldAttachmentAsync(productId, fieldsAttachmentId);
                    if (!string.IsNullOrWhiteSpace(path))
                        return path;
                }

                // 2) file_id
                if (!string.IsNullOrWhiteSpace(fileId))
                {
                    var path = await DownloadAndSaveProductFileByIdAsync(fileId);
                    if (!string.IsNullOrWhiteSpace(path))
                        return path;
                }

                // 3) module photo endpoint
                {
                    var path = await DownloadProductPhotoAsync(productId);
                    if (!string.IsNullOrWhiteSpace(path))
                        return path;
                }

                // 4) direct download_url
                if (!string.IsNullOrWhiteSpace(downloadUrl) && LooksLikeHttpUrl(downloadUrl))
                {
                    var path = await DownloadAndSaveProductImageFromUrlAsync(downloadUrl, productId);
                    if (!string.IsNullOrWhiteSpace(path))
                        return path;
                }

                // 5) raw string URL fallback
                if (imageField is string rawUrl && LooksLikeHttpUrl(rawUrl))
                {
                    var path = await DownloadAndSaveProductImageFromUrlAsync(rawUrl, productId);
                    if (!string.IsNullOrWhiteSpace(path))
                        return path;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading product image for ProductId {ProductId}", productId);
                return null;
            }
        }

        /// <summary>
        /// Download image from direct URL and save it
        /// </summary>
        private async Task<string> DownloadAndSaveProductImageFromUrlAsync(string imageUrl, string productId)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) || !LooksLikeHttpUrl(imageUrl))
                return null;

            try
            {
                using var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var response = await client.GetAsync(imageUrl, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to download product image from URL. Status: {Status}", response.StatusCode);
                    return null;
                }

                var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                if (string.IsNullOrWhiteSpace(mediaType) || !mediaType.StartsWith("image/") || mediaType.Contains("svg"))
                {
                    _logger.LogWarning("Downloaded content is not a valid raster image. MediaType: {MediaType}", mediaType ?? "null");
                    return null;
                }

                await using var stream = await response.Content.ReadAsStreamAsync();
                Image image;
                try { image = Image.Load(stream); }
                catch { return null; }

                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var ext = GuessImageExtension(mediaType);
                var webRootPath = ResolveProductImageBasePath();
                Directory.CreateDirectory(webRootPath);

                var fileName = $"{Guid.NewGuid()}{ext}";
                var fullPath = Path.Combine(webRootPath, fileName);
                var relativePath = $"/Images/HealthEntity/Logo/{fileName}";

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase))
                        image.SaveAsPng(fs);
                    else
                        image.SaveAsJpeg(fs);
                }

                return ImagePathHelper.ToBlobImageUrl(relativePath.Replace("\\", "/"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading product image from URL");
                return null;
            }
        }

        /// <summary>
        /// Download product image from field attachment
        /// </summary>
        private async Task<string> DownloadAndSaveProductFieldAttachmentAsync(string productId, string fieldsAttachmentId)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"{ProductsEndpoint}/{productId}/actions/download_fields_attachment?fields_attachment_id={Uri.EscapeDataString(fieldsAttachmentId)}");

                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to download product field attachment. Status: {Status}", response.StatusCode);
                    return null;
                }

                var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                var isBinary = string.IsNullOrWhiteSpace(mediaType) || mediaType == "application/octet-stream" || mediaType == "binary/octet-stream";
                if (!isBinary && (!mediaType.StartsWith("image/") || mediaType.Contains("svg")))
                {
                    _logger.LogWarning("Field attachment is not a valid image. MediaType: {MediaType}", mediaType ?? "null");
                    return null;
                }

                var ext = GuessImageExtension(mediaType);
                await using var stream = await response.Content.ReadAsStreamAsync();
                Image image;
                try { image = Image.Load(stream); } catch { return null; }

                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var webRootPath = ResolveProductImageBasePath();
                Directory.CreateDirectory(webRootPath);

                var fileName = $"{Guid.NewGuid()}{ext}";
                var fullPath = Path.Combine(webRootPath, fileName);
                var relativePath = $"/Images/HealthEntity/Logo/{fileName}";

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase))
                        image.SaveAsPng(fs);
                    else
                        image.SaveAsJpeg(fs);
                }

                return ImagePathHelper.ToBlobImageUrl(relativePath.Replace("\\", "/"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading product field attachment");
                return null;
            }
        }

        /// <summary>
        /// Download product image using file ID
        /// </summary>
        private async Task<string> DownloadAndSaveProductFileByIdAsync(string fileId)
        {
            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"files?id={Uri.EscapeDataString(fileId)}");

                var response = await client.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to download product file. Status: {Status}", response.StatusCode);
                    return null;
                }

                var mediaType = response.Content.Headers.ContentType?.MediaType?.ToLowerInvariant();
                var isBinary = string.IsNullOrWhiteSpace(mediaType) || mediaType == "application/octet-stream" || mediaType == "binary/octet-stream";
                if (!isBinary && (!mediaType.StartsWith("image/") || mediaType.Contains("svg")))
                {
                    _logger.LogWarning("File is not a valid image. MediaType: {MediaType}", mediaType ?? "null");
                    return null;
                }

                var ext = GuessImageExtension(mediaType);
                await using var stream = await response.Content.ReadAsStreamAsync();
                Image image;
                try { image = Image.Load(stream); } catch { return null; }

                image.Mutate(x => x.Resize(new ResizeOptions { Mode = ResizeMode.Max, Size = new Size(700, 700) }));

                var webRootPath = ResolveProductImageBasePath();
                Directory.CreateDirectory(webRootPath);

                var fileName = $"{Guid.NewGuid()}{ext}";
                var fullPath = Path.Combine(webRootPath, fileName);
                var relativePath = $"/Images/HealthEntity/Logo/{fileName}";

                await using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase))
                        image.SaveAsPng(fs);
                    else
                        image.SaveAsJpeg(fs);
                }

                return ImagePathHelper.ToBlobImageUrl(relativePath.Replace("\\", "/"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading product file");
                return null;
            }
        }

        /// <summary>
        /// Download product photo via Zoho photo endpoint (analogous to Contacts/{id}/photo).
        /// </summary>
        private async Task<string> DownloadProductPhotoAsync(string productId)
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            var url = BuildApiUrl($"{ProductsEndpoint}/{productId}/photo");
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

            var webRootPath = ResolveProductImageBasePath();
            Directory.CreateDirectory(webRootPath);

            var fileName = $"{Guid.NewGuid()}.jpg";
            var fullPath = Path.Combine(webRootPath, fileName);
            var relativePath = $"/Images/HealthEntity/Logo/{fileName}";

            await using (var fs = new FileStream(fullPath, FileMode.Create))
            {
                image.SaveAsJpeg(fs);
            }

            return ImagePathHelper.ToBlobImageUrl(relativePath.Replace("\\", "/"));
        }

        /// <summary>
        /// Extract image IDs and download URL from Zoho image field (handles Array/Object formats)
        /// Returns tuple: (fieldsAttachmentId, fileId, downloadUrl)
        /// </summary>
        private static (string fieldsAttachmentId, string fileId, string downloadUrl) ExtractZohoImageIds(object imageField)
        {
            try
            {
                if (imageField == null)
                    return (null, null, null);

                using var doc = JsonDocument.Parse(JsonSerializer.Serialize(imageField));
                return ExtractFromJsonElement(doc.RootElement);

                (string fieldsAttachmentId, string fileId, string downloadUrl) ExtractFromJsonElement(JsonElement root)
                {
                    if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                    {
                        var firstItem = root[0];
                        return (
                            GetJsonStringProp(firstItem, "fields_attachment_id", "attachment_Id"),
                            GetJsonStringProp(firstItem, "file_id", "fileId"),
                            GetJsonStringProp(firstItem, "download_url", "downloadUrl")
                        );
                    }

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        return (
                            GetJsonStringProp(root, "fields_attachment_id", "attachment_Id"),
                            GetJsonStringProp(root, "file_id", "fileId"),
                            GetJsonStringProp(root, "download_url", "downloadUrl")
                        );
                    }

                    return (null, null, null);
                }
            }
            catch
            {
                return (null, null, null);
            }
        }

        private static string GetJsonStringProp(JsonElement obj, params string[] names)
        {
            if (obj.ValueKind != JsonValueKind.Object)
                return null;

            foreach (var name in names)
            {
                if (obj.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String)
                    return prop.GetString();
            }

            return null;
        }

        private static string GuessImageExtension(string mediaType)
        {
            if (string.IsNullOrWhiteSpace(mediaType))
                return ".jpg";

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

        private static bool LooksLikeHttpUrl(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            return Uri.TryCreate(s, UriKind.Absolute, out var uri) &&
                   (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        private string ResolveProductImageBasePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "HealthEntity", "Logo");
        }

        public async Task<IEnumerable<ZohoProductByIdDto>> GetAllProductsAsync()
        {
            using var client = await GetAuthenticatedHttpClientAsync();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var fields = "id,Address,Another_Phone_Number,Another_Phone_Number2,ApartmentNo,AreaName,Area,SubArea,Building_Number,City,Record_Image,Owner,Code,Connected_To__s,Created_By,E_mail,Email,Email_Opt_Out,Feature,FixedFee,Floor_Number,HealthEntity_Name_Arabic,Name,Insurance_Companies,Phone_Number,PolyClinic,Service,Street,Product_Active,Doctor,Doctor.National_ID2";
                var url = BuildApiUrl($"{ProductsEndpoint}?per_page=200&fields={Uri.EscapeDataString(fields)}");

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch products. Status: {Status}", response.StatusCode);
                    return new List<ZohoProductByIdDto>();
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductByIdDto>>(responseContent, options);

                return result?.Data?.Select(MapZohoProductByIdToProductDto).ToList() ?? new List<ZohoProductByIdDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all products");
                return new List<ZohoProductByIdDto>();
            }
        }

        public async Task<ZohoProductByIdDto> GetProductAsync(string zohoId = null, string code = null)
        {
            return await GetAllProductsAsync(zohoId, code);
        }

        // ===================== UPLOAD TO ZOHO Operations =====================

        /// <summary>
        /// Upload a single HealthEntity to Zoho Products module
        /// </summary>
        public async Task<string> UploadHealthEntityToZohoAsync(int healthEntityId)
        {
            try
            {
                var healthEntity = await _healthEntityRepository
                    .GetAll()
                    .AsSplitQuery()
                    .Include(h => h.Area)
                    .Include(h => h.City)
                    .Include(h => h.SubArea)
                    .Include(h => h.HealthEntityDoctors).ThenInclude(d => d.Doctor)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityFeatures).ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityPhones)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(h => h.Id == healthEntityId);

                if (healthEntity == null)
                {
                    _logger.LogWarning("HealthEntity not found with ID: {HealthEntityId}", healthEntityId);
                    return null;
                }

                var zohoProduct = await MapHealthEntityToZohoProductAsync(healthEntity);

                var success = await UpsertProductAsync(zohoProduct);

                if (success && !string.IsNullOrWhiteSpace(zohoProduct.Id))
                {
                    // Update local ZohoRecordId if not set
                    if (string.IsNullOrWhiteSpace(healthEntity.ZohoRecordId))
                    {
                        healthEntity.ZohoRecordId = zohoProduct.Id;
                        _healthEntityRepository.Update(healthEntity);
                        _unitOfWork.Commit();
                    }

                    _logger.LogInformation("✅ Successfully uploaded HealthEntity {HealthEntityId} to Zoho Product {ZohoId}",
                        healthEntityId, zohoProduct.Id);
                    return zohoProduct.Id;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading HealthEntity {HealthEntityId} to Zoho", healthEntityId);
                return null;
            }
        }

        /// <summary>
        /// Upload multiple HealthEntities to Zoho Products module in bulk
        /// </summary>
        public async Task<int> UploadHealthEntitiesToZohoBulkAsync(IEnumerable<int> healthEntityIds)
        {
            if (healthEntityIds == null || !healthEntityIds.Any())
            {
                _logger.LogWarning("No HealthEntity IDs provided for bulk upload");
                return 0;
            }

            var ids = healthEntityIds.ToList();
            int successCount = 0;

            try
            {
                var healthEntities = await _healthEntityRepository
                    .GetAll()
                    .AsSplitQuery()
                    .Include(h => h.Area)
                    .Include(h => h.City)
                    .Include(h => h.SubArea)
                    .Include(h => h.HealthEntityDoctors).ThenInclude(d => d.Doctor)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityFeatures).ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityPhones)
                    .Where(h => ids.Contains(h.Id))
                    .AsNoTracking()
                    .ToListAsync();

                if (!healthEntities.Any())
                {
                    _logger.LogWarning("No HealthEntities found with provided IDs");
                    return 0;
                }

                // Map all entities to Zoho products
                var zohoProducts = new List<ZohoProductDto>();
                foreach (var entity in healthEntities)
                {
                    var product = await MapHealthEntityToZohoProductAsync(entity);
                    zohoProducts.Add(product);
                }

                // Upload in batches of 100 (Zoho limit)
                int batchSize = 100;
                var batches = zohoProducts.Batch(batchSize);

                foreach (var batch in batches)
                {
                    var batchList = batch.ToList();
                    var success = await UpsertProductsBulkAsync(batchList);

                    if (success)
                    {
                        successCount += batchList.Count;
                        _logger.LogInformation("✅ Uploaded batch of {Count} HealthEntities to Zoho", batchList.Count);
                    }
                    else
                    {
                        _logger.LogWarning("⚠️ Failed to upload batch of {Count} HealthEntities", batchList.Count);
                    }

                    // Small delay between batches to avoid rate limiting
                    await Task.Delay(TimeSpan.FromSeconds(2));
                }

                _logger.LogInformation("Bulk upload completed. Success: {SuccessCount}/{TotalCount}",
                    successCount, healthEntities.Count);

                return successCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading HealthEntities to Zoho in bulk");
                return successCount;
            }
        }

        /// <summary>
        /// Sync all HealthEntities of type 1 (Clinics) to Zoho Products
        /// </summary>
        public async Task<int> SyncAllHealthEntitiesToZohoAsync(int Skip, int take)
        {
            try
            {
                _logger.LogInformation("🔄 Starting sync of all HealthEntities to Zoho Products");

                var healthEntities = await _healthEntityRepository
                    .GetAll()
                    .Where(h => h.HealthEntityTypeId == 1)
                    .AsSplitQuery()
                    .Include(h => h.Area)
                    .Include(h => h.City)
                    .Include(h => h.SubArea)
                    .Include(h => h.HealthEntityDoctors).ThenInclude(d => d.Doctor)
                    .Include(h => h.HealthEntityServices).ThenInclude(s => s.ClinicService)
                    .Include(h => h.HealthEntityFeatures).ThenInclude(f => f.Feature)
                    .Include(h => h.HealthEntityPhones)
                    .Skip(Skip)
                    .Take(take)
                    .AsNoTracking()
                    .ToListAsync();

                _logger.LogInformation("Found {Count} HealthEntities to sync", healthEntities.Count);

                if (!healthEntities.Any())
                    return 0;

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
                    var product = await MapHealthEntityToZohoProductAsync(entity);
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

                return successCount;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fatal error during HealthEntity sync to Zoho");
                return 0;
            }
        }
        private async Task<string> SearchZohoContactByNationalIdAsync(string nationalId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(nationalId))
                    return null;

                // Check cache first to avoid duplicate API calls
                if (_doctorZohoIdCache.TryGetValue(nationalId, out var cachedZohoId))
                {
                    _logger.LogDebug("✅ Using cached ZohoId for NationalId: {NationalId}", nationalId);
                    return cachedZohoId;
                }

                // ⏱️ Rate limiting: wait if needed
                var timeSinceLastCall = DateTime.UtcNow - _lastApiCallTime;
                if (timeSinceLastCall < _minTimeBetweenCalls)
                {
                    var delay = _minTimeBetweenCalls - timeSinceLastCall;
                    _logger.LogDebug("⏱️ Rate limiting: waiting {Delay}ms before API call", delay.TotalMilliseconds);
                    await Task.Delay(delay);
                }

                _lastApiCallTime = DateTime.UtcNow;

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

                        // ✅ Cache the successful result
                        _doctorZohoIdCache[nationalId] = contactId;

                        _logger.LogInformation("✅ Found Zoho Contact ID: {ContactId} (cached for future use)", contactId);
                        return contactId;
                    }
                }

                // ❌ Cache null result to avoid repeated failed searches
                _doctorZohoIdCache[nationalId] = null;

                _logger.LogInformation("ℹ️ No Zoho Contact found for NationalId: {NationalId} (cached)", nationalId);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error searching Zoho by NationalId: {NationalId}", nationalId);
                return null;
            }
        }
        /// <summary>
        /// Map HealthEntity to ZohoProductDto
        /// </summary>
        private async Task<ZohoProductDto> MapHealthEntityToZohoProductAsync(HealthEntity healthEntity)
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

        /// <summary>
        /// Sanitize email address - returns null if invalid
        /// </summary>
        private string SanitizeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address;
            }
            catch
            {
                _logger.LogWarning("Invalid email format: {Email}", email);
                return null;
            }
        }

        /// <summary>
        /// Validate email format
        /// </summary>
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
    }
}

