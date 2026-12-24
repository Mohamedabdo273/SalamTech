using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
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
    public class ZohoProductService : IZohoProductService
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
        private readonly IRepository<HealthEntity_InsuranceCompanies> _insuranceRepository;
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

        private const string ProductsEndpoint = "CustomModule6";
        /// <summary>The "Doctor_Nme" lookup field on CustomModule6 points to doctor records here (doctor registration module), not Contacts.</summary>
        private const string DoctorLookupModuleApiName = "CustomModule22";
        private readonly string _clinicScheduleModule;

        public ZohoProductService(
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
            IRepository<HealthEntity_InsuranceCompanies> insuranceRepository,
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
            _insuranceRepository = insuranceRepository;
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

        private static ZohoProductDto NormalizeProductImages(ZohoProductDto dto)
        {
            if (dto == null)
                return null;

            dto.RecordImage = ImagePathHelper.ToBlobImageUrl(dto.RecordImage?.ToString());
            return dto;
        }

        private static List<ZohoProductDto> NormalizeProductImages(IEnumerable<ZohoProductDto> dtos)
        {
            return dtos?.Select(NormalizeProductImages).ToList() ?? new List<ZohoProductDto>();
        }

        // ===================== GET Operations =====================
        public async Task<ZohoProductDto> GetAllProductsAsync(string zohoId = null, string code = null)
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

        public async Task<ZohoProductDto> GetProductByIdAsync(string productId)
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
                var url = BuildApiUrl($"{ProductsEndpoint}/{productId}");

                _logger.LogInformation("Fetching product from Zoho. ProductId: {ProductId}", productId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch product. Status: {Status}", response.StatusCode);
                    return null;
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product by ID: {ProductId}", productId);
                return null;
            }
        }

        public async Task<ZohoProductDto> GetProductByNameAsync(string productName)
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
                var searchCriteria = $"(Name:equals:{productName})";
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
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching product by name: {Name}", productName);
                return null;
            }
        }

        public async Task<ZohoProductDto> GetProductByCodeAsync(string productCode)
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
                var searchCriteria = $"(Code:equals:{productCode})";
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
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data?.FirstOrDefault());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching product by code: {Code}", productCode);
                return null;
            }
        }

        public async Task<IEnumerable<ZohoProductDto>> GetProductsByCategoryAsync(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                _logger.LogWarning("GetProductsByCategoryAsync called with empty category");
                return new List<ZohoProductDto>();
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
                    return new List<ZohoProductDto>();
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching products by category: {Category}", category);
                return new List<ZohoProductDto>();
            }
        }

        public async Task<IEnumerable<ZohoProductDto>> GetActiveProductsAsync()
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
                    return new List<ZohoProductDto>();
                }

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = false };
                var result = JsonSerializer.Deserialize<ZohoApiResponse<ZohoProductDto>>(responseContent, options);

                return NormalizeProductImages(result?.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching active products");
                return new List<ZohoProductDto>();
            }
        }

        // ===================== CREATE/UPDATE Operations =====================
        /// <summary>
        /// Validate and sanitize product data before sending to Zoho
        /// Truncates fields that exceed Zoho's maximum length limits
        /// </summary>
        /// <summary>Zoho max length of Land_Line / Land_Line_2 in CustomModule6.</summary>
        private const int MaxLandLineLength = 10;

        /// <summary>
        /// Makes a stored clinic number acceptable to a Zoho "phone" field: Arabic-Indic / Persian digits become 0-9,
        /// spaces, dashes, dots, brackets and any other text are removed (a leading + is kept).
        /// A value with fewer than 5 digits (e.g. "0", "-", "N/A") is not a phone number: it is logged and dropped,
        /// because one invalid phone fails the whole upsert with INVALID_DATA.
        /// </summary>
        private string NormalizeZohoPhone(string raw, string productCode)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            var sb = new System.Text.StringBuilder();
            foreach (var ch in raw.Trim())
            {
                if (ch >= '0' && ch <= '9') sb.Append(ch);
                else if (ch >= '٠' && ch <= '٩') sb.Append((char)('0' + (ch - '٠')));  // Arabic-Indic
                else if (ch >= '۰' && ch <= '۹') sb.Append((char)('0' + (ch - '۰')));  // Persian
                else if (ch == '+' && sb.Length == 0) sb.Append(ch);
            }

            var cleaned = sb.ToString();
            var digitCount = cleaned.Count(char.IsDigit);
            if (digitCount < 5)
            {
                _logger.LogWarning("⚠️ Product {ProductCode}: '{Phone}' is not a valid phone number — not sent to Zoho", productCode, raw);
                return null;
            }

            if (cleaned != raw.Trim())
                _logger.LogInformation("Product {ProductCode}: phone '{Raw}' sent to Zoho as '{Cleaned}'", productCode, raw, cleaned);
            return cleaned;
        }

        /// <summary>Re-assigns the clinic phones so Land_Line / Land_Line_2 only get numbers of ≤ 10 chars
        /// (landlines) and Phone_1 / Phone_Number_2 get the rest (mobiles). Extra numbers that fit no slot are logged and dropped.</summary>
        private void DistributeProductPhones(ZohoProductDto product)
        {
            var phones = new[] { product.PhoneNumber, product.AnotherPhoneNumber, product.AnotherPhoneNumber2, product.LandLine2 }
                .Select(p => NormalizeZohoPhone(p, product.ProductCode))
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct()
                .ToList();

            var landLines = phones.Where(p => p.Length <= MaxLandLineLength).Take(2).ToList();
            var phoneSlots = phones.Where(p => !landLines.Contains(p)).Take(2).ToList();

            // Not enough long numbers for the Phone slots → fill them from the remaining short ones
            if (phoneSlots.Count < 2)
                phoneSlots.AddRange(phones.Where(p => !landLines.Contains(p) && !phoneSlots.Contains(p)).Take(2 - phoneSlots.Count));

            var dropped = phones.Except(landLines).Except(phoneSlots).ToList();
            if (dropped.Any())
                _logger.LogWarning("⚠️ Product {ProductCode}: no Zoho phone field left for {Phones} — not sent",
                    product.ProductCode, string.Join(", ", dropped));

            product.PhoneNumber = phoneSlots.ElementAtOrDefault(0) ?? landLines.ElementAtOrDefault(0);
            if (product.PhoneNumber != null && phoneSlots.Count == 0)
                landLines.RemoveAt(0); // the only number(s) are landlines — keep Phone_1 filled first
            product.AnotherPhoneNumber = phoneSlots.ElementAtOrDefault(1);
            product.AnotherPhoneNumber2 = landLines.ElementAtOrDefault(0);
            product.LandLine2 = landLines.ElementAtOrDefault(1);
        }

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

            // Phones are mapped by position (1st → Phone_1, 2nd → Phone_Number_2, 3rd → Land_Line), but Zoho caps
            // Land_Line / Land_Line_2 at 10 chars — an 11-digit mobile there fails the whole upsert (INVALID_DATA).
            // Put numbers that fit (landlines) in the Land_Line slots and the longer ones (mobiles) in the Phone slots.
            DistributeProductPhones(product);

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

        public async Task<bool> UpsertProductAsync(ZohoProductDto product)
        {
            if (product == null)
            {
                _logger.LogWarning("UpsertProductAsync called with null product");
                return false;
            }

            return await UpsertProductsBulkAsync(new[] { product });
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
                    var zohoProductId = product.Id?.Trim();
                    var jsonContent = BuildProductUpsertPayload(product, zohoProductId);
                    
                    // Log the email value being sent to Zoho
                    _logger.LogInformation("📧 Sending to Zoho - Product {ProductCode}, E_mail in payload: '{Email}', ZohoId: '{ZohoId}'", 
                        product.ProductCode, string.IsNullOrWhiteSpace(product.Email) ? "NULL" : product.Email, zohoProductId ?? "NULL");
                    
                    var url = BuildApiUrl($"{ProductsEndpoint}/upsert");

                    _logger.LogInformation("📤 Upserting product: {ProductCode} - {ProductName}", 
                        product.ProductCode, product.ProductName);

                    var (response, responseContent) = await SendProductUpsertAsync(client, url, jsonContent);

                    if (!response.IsSuccessStatusCode && IsInvalidZohoIdError(responseContent))
                    {
                        _logger.LogWarning("Zoho rejected stale id '{ZohoId}' for product {ProductCode}. Retrying after resolving by product code.",
                            zohoProductId, product.ProductCode);

                        zohoProductId = await ResolveValidProductIdForUpsertAsync(product, zohoProductId);
                        product.Id = zohoProductId;
                        jsonContent = BuildProductUpsertPayload(product, zohoProductId);
                        (response, responseContent) = await SendProductUpsertAsync(client, url, jsonContent);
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

                    var resolvedZohoId = ExtractSuccessfulUpsertId(responseContent);
                    if (!string.IsNullOrWhiteSpace(resolvedZohoId))
                    {
                        product.Id = resolvedZohoId;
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

        /// <summary>Builds the upsert payload for Zoho's "Clinic Registration" module (CustomModule6),
        /// using that module's real field API names (see the field list documented on ZohoProductDto).</summary>
        private string BuildProductUpsertPayload(ZohoProductDto product, string zohoProductId)
        {
            var apartmentNumber = int.TryParse(product.ApartmentNumber, out var aptNo) ? (object)aptNo : null;

            var productData = new Dictionary<string, object>
            {
                ["Code"] = product.ProductCode ?? string.Empty,
                ["Name"] = product.ProductName ?? string.Empty,
                ["Address"] = product.Address ?? string.Empty,
                ["Street"] = product.Street ?? string.Empty,
                ["Building"] = product.BuildingNumber ?? string.Empty,
                ["Floor"] = product.FloorNumber?.ToString() ?? string.Empty,
                ["Appartment_Number"] = apartmentNumber,
                ["Area"] = product.Area ?? string.Empty,
                ["City"] = product.City ?? string.Empty,
                ["Email"] = !string.IsNullOrWhiteSpace(product.Email) && IsValidEmail(product.Email) ? product.Email : null,
                ["Phone_1"] = product.PhoneNumber ?? string.Empty,
                ["Phone_Number_2"] = product.AnotherPhoneNumber ?? string.Empty,
                ["Land_Line"] = product.AnotherPhoneNumber2 ?? string.Empty,
                ["Land_Line_2"] = product.LandLine2 ?? string.Empty,
                ["Land_Mark"] = product.LandMark ?? string.Empty,
                ["Secondary_Email"] = !string.IsNullOrWhiteSpace(product.SecondaryEmail) && IsValidEmail(product.SecondaryEmail) ? product.SecondaryEmail : null,
                ["FixedFee"] = product.FixedFee ?? string.Empty,
                ["Service"] = product.Service ?? new List<string>(),
                ["Feature"] = product.Features ?? new List<string>(),
                ["Insurance_Companies"] = product.InsuranceCompanies ?? new List<string>(),

                // Arabic-labeled duplicate fields (best-guess mapping — see ZohoProductDto)
                ["field6"] = product.ClinicNameArabic ?? string.Empty,
                ["field5"] = product.ServicesArabic ?? new List<string>(),
                ["field3"] = product.FeaturesArabic ?? new List<string>(),
                ["field"] = product.InsuranceCompaniesArabic ?? new List<string>(),
                ["field11"] = product.GovernorateArabic ?? string.Empty,
                ["field10"] = product.CityArabic ?? string.Empty,
                ["field8"] = product.StreetArabic ?? string.Empty,
                ["field9"] = product.FloorArabic ?? string.Empty,
                ["field4"] = product.ApartmentNumberArabic,
                ["field2"] = product.ConsultationFeeArabic ?? string.Empty,
            };

            // Lookup/owner fields: only set them when we actually have a value, so we never
            // send an explicit null that could clear an existing assignment in Zoho.
            if (product.Doctor != null && !string.IsNullOrWhiteSpace(product.Doctor.Id))
            {
                // "Doctor Nme" is the module's real lookup field for the clinic's doctor (not "Doctor").
                productData["Doctor_Nme"] = new { id = product.Doctor.Id };
            }

            if (product.Owner != null && !string.IsNullOrWhiteSpace(product.Owner.Id))
            {
                productData["Owner"] = new { id = product.Owner.Id };
            }

            if (product.ConnectedTo != null && product.ConnectedTo.Any(c => !string.IsNullOrWhiteSpace(c?.Id)))
            {
                productData["Connected_To__s"] = product.ConnectedTo
                    .Where(c => !string.IsNullOrWhiteSpace(c?.Id))
                    .Select(c => new { id = c.Id })
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(zohoProductId))
            {
                productData["id"] = zohoProductId;
            }

            var payload = new
            {
                data = new[] { productData },
                duplicate_check_fields = new[] { "Code" }
            };

            return JsonSerializer.Serialize(payload);
        }

        private async Task<(HttpResponseMessage response, string responseContent)> SendProductUpsertAsync(HttpClient client, string url, string jsonContent)
        {
            using var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            var responseContent = await response.Content.ReadAsStringAsync();
            return (response, responseContent);
        }

        private async Task<string> ResolveValidProductIdForUpsertAsync(ZohoProductDto product, string rejectedZohoId)
        {
            if (!string.IsNullOrWhiteSpace(product?.ProductCode))
            {
                var existingProduct = await GetProductByCodeAsync(product.ProductCode.Trim());
                var foundId = existingProduct?.Id?.Trim();

                // The search can hand back the very id Zoho just rejected (record in the Recycle Bin / stale search index).
                // Sending it again fails the same way — only use a DIFFERENT id, otherwise upsert without id (matched by Code).
                if (!string.IsNullOrWhiteSpace(foundId) && !string.Equals(foundId, rejectedZohoId?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    _logger.LogInformation("Resolved Zoho product id by code for product {ProductCode}. OldId: {OldId}, NewId: {NewId}",
                        product.ProductCode, rejectedZohoId, foundId);
                    return foundId;
                }

                if (!string.IsNullOrWhiteSpace(foundId))
                    _logger.LogWarning("Search by code for product {ProductCode} returned the rejected id {ZohoId} — ignoring it",
                        product.ProductCode, foundId);
            }

            _logger.LogInformation("No valid Zoho product id found for product {ProductCode}. Retrying without id.", product?.ProductCode);
            return null;
        }

        private static bool IsInvalidZohoIdError(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
                return false;

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array)
                    return false;

                foreach (var item in dataArray.EnumerateArray())
                {
                    var code = item.TryGetProperty("code", out var codeProp) && codeProp.ValueKind == JsonValueKind.String
                        ? codeProp.GetString()
                        : null;
                    var message = item.TryGetProperty("message", out var messageProp) && messageProp.ValueKind == JsonValueKind.String
                        ? messageProp.GetString()
                        : null;
                    var apiName = item.TryGetProperty("details", out var detailsProp)
                        && detailsProp.ValueKind == JsonValueKind.Object
                        && detailsProp.TryGetProperty("api_name", out var apiNameProp)
                        && apiNameProp.ValueKind == JsonValueKind.String
                            ? apiNameProp.GetString()
                            : null;

                    if (string.Equals(code, "INVALID_DATA", StringComparison.OrdinalIgnoreCase)
                        && string.Equals(apiName, "id", StringComparison.OrdinalIgnoreCase)
                        && !string.IsNullOrWhiteSpace(message)
                        && message.Contains("id given seems to be invalid", StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            catch
            {
                return responseContent.Contains("id given seems to be invalid", StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        private static string ExtractSuccessfulUpsertId(string responseContent)
        {
            if (string.IsNullOrWhiteSpace(responseContent))
                return null;

            try
            {
                using var doc = JsonDocument.Parse(responseContent);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array || dataArray.GetArrayLength() == 0)
                    return null;

                var firstItem = dataArray[0];
                if (firstItem.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Object)
                {
                    if (details.TryGetProperty("id", out var idProp) && idProp.ValueKind == JsonValueKind.String)
                        return idProp.GetString();
                }

                if (firstItem.TryGetProperty("id", out var directIdProp) && directIdProp.ValueKind == JsonValueKind.String)
                    return directIdProp.GetString();
            }
            catch
            {
                return null;
            }

            return null;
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
                // Remove existing phones for this health entity
                var existingPhones = _healthEntityPhoneRepository.GetAll()
                    .Where(p => p.HealthEntityId == healthEntityId)
                    .ToList();

                foreach (var phone in existingPhones)
                {
                    _healthEntityPhoneRepository.Delete(phone);
                }
                _unitOfWork.Commit();

                // Create new phone entries from Zoho product data
                var phonesToAdd = new List<HealthEntityPhone>();

                if (!string.IsNullOrWhiteSpace(product.PhoneNumber))
                {
                    phonesToAdd.Add(new HealthEntityPhone
                    {
                        HealthEntityId = healthEntityId,
                        Phone = product.PhoneNumber,
                        Name = "Primary",
                        NameAr = "أساسي"
                    });
                }

                if (!string.IsNullOrWhiteSpace(product.AnotherPhoneNumber))
                {
                    phonesToAdd.Add(new HealthEntityPhone
                    {
                        HealthEntityId = healthEntityId,
                        Phone = product.AnotherPhoneNumber,
                        Name = "Secondary",
                        NameAr = "ثانوي"
                    });
                }

                if (!string.IsNullOrWhiteSpace(product.AnotherPhoneNumber2))
                {
                    phonesToAdd.Add(new HealthEntityPhone
                    {
                        HealthEntityId = healthEntityId,
                        Phone = product.AnotherPhoneNumber2,
                        Name = "Tertiary",
                        NameAr = "ثالث"
                    });
                }

                if (phonesToAdd.Any())
                {
                    foreach (var phone in phonesToAdd)
                    {
                        await _healthEntityPhoneRepository.AddAsync(phone);
                    }
                    _unitOfWork.Commit();
                    _logger.LogInformation("Created {Count} HealthEntityPhone records for HealthEntity {HealthEntityId}",
                        phonesToAdd.Count, healthEntityId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating HealthEntityPhone records for HealthEntity {HealthEntityId}", healthEntityId);
            }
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
                        _logger.LogWarning("Zoho rate limit hit (HTTP 429). Consider increasing delayMsBetweenBatches (e.g. 300-1000ms)." );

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
                .Where(p => !string.IsNullOrWhiteSpace(p.ProductCategory))
                .Select(p => p.ProductCategory)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList();
        }

        public async Task<IEnumerable<string>> GetAllManufacturersAsync()
        {
            var products = await GetAllProductsAsync();
            return products
                .Where(p => !string.IsNullOrWhiteSpace(p.Manufacturer))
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
                .Where(p => p.Features != null && p.Features.Any())
                .SelectMany(p => p.Features)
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

            product.QuantityInStock = newQuantity;
            return await UpdateProductAsync(productId, product);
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


                if (all.Doctor != null && !string.IsNullOrWhiteSpace(all.Doctor.Id))
                {
                    all.DoctorNationalId2 = await GetDoctorNationalIdAsync(all.Doctor.Id);
                    _logger.LogInformation("Fetched Doctor National_ID2: {NationalId} for ZohoId: {ZohoId}",
                        all.DoctorNationalId2 ?? "NULL", all.Doctor.Id);
                }

                Guid? codeGuid = null;
                if (!string.IsNullOrWhiteSpace(Code) && Guid.TryParse(Code, out var parsedCode))
                {
                    codeGuid = parsedCode;
                }


                var existing = _healthEntityRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefault(h =>
                        (!string.IsNullOrWhiteSpace(all.Id) && h.ZohoRecordId == all.Id)
                        || (codeGuid.HasValue && h.Code == codeGuid.Value));


                int? areaId = null, cityId = null, subAreaId = null;
                if (!string.IsNullOrWhiteSpace(all.Area))
                {
                    var area = _area.GetAllAsNoTracking().FirstOrDefault(a => a.Name == all.Area || a.NameAr == all.Area);
                    if (area != null) areaId = area.Id;
                }
                if (!string.IsNullOrWhiteSpace(all.City))
                {
                    var city = _city.GetAllAsNoTracking().FirstOrDefault(c => c.Name == all.City || c.NameAr == all.City);
                    if (city != null) cityId = city.Id;
                }
                if (!string.IsNullOrWhiteSpace(all.SubArea))
                {
                    var subArea = _subArea.GetAllAsNoTracking().FirstOrDefault(sa => sa.NameEn == all.SubArea || sa.NameAr == all.SubArea);
                    if (subArea != null) subAreaId = subArea.Id;
                }

                if (existing == null)
                {
                    var entity = new HealthEntity
                    {
                        HealthEntityTypeId = 1,
                        Name = all.ProductName,
                        NameAr = all.ProductNameArabic,
                        Email = all.Email,
                        Address = all.Address,
                        Street = all.Street,
                        BlockNo = all.BuildingNumber?.ToString(),
                        FloorNo = all.FloorNumber,
                        ApartmentNo = all.ApartmentNumber,
                        FixedFee = all.FixedFee != null ? (decimal.TryParse(all.FixedFee, out var fee) ? fee : (decimal?)null) : null,
                        Inactive = !all.IsActive,
                        IsApproved = true,
                        CreatedDate = DateTime.Now,
                        AreaId = areaId,
                        CityId = cityId,
                        SubAreaID = subAreaId,
                        ZohoRecordId = all.Id
                    };


                    if (all.RecordImage != null)
                    {
                        var logoPath = await TryDownloadProductImageAsync(all.Id, all.RecordImage);
                        if (!string.IsNullOrWhiteSpace(logoPath))
                        {
                            entity.Logo = logoPath;
                            _logger.LogInformation("Logo saved for HealthEntity: {LogoPath}", logoPath);
                        }
                    }

                    await _healthEntityRepository.AddAsync(entity);
                    _unitOfWork.Commit();

                    _logger.LogInformation("Created HealthEntity from Zoho Product. HealthEntityId: {Id}", entity.Id);

                    if (!string.IsNullOrWhiteSpace(all.DoctorNationalId2))
                    {
                        await LinkDoctorByNationalIdAsync(entity.Id, all.DoctorNationalId2);
                    }
                    else if (all.Doctor != null && !string.IsNullOrWhiteSpace(all.Doctor.Id))
                    {
                        await LinkDoctorToHealthEntityAsync(entity.Id, all.Doctor.Id);
                    }
                    if (all.Service != null && all.Service.Any())
                        await LinkServicesToHealthEntityAsync(entity.Id, all.Service);
                    if (all.Features != null && all.Features.Any())
                        await LinkFeaturesToHealthEntityAsync(entity.Id, all.Features);
                    await CreateHealthEntityPhonesAsync(entity.Id, all);

                    return entity.Id;
                }
                else
                {
                    existing.Email = all.Email;
                    existing.Address = all.Address;
                    existing.Street = all.Street;
                    existing.BlockNo = all.BuildingNumber?.ToString();
                    existing.FloorNo = all.FloorNumber;
                    existing.ApartmentNo = all.ApartmentNumber;
                    existing.FixedFee = all.FixedFee != null ? (decimal.TryParse(all.FixedFee, out var fee) ? fee : (decimal?)null) : existing.FixedFee;
                    existing.Inactive = !all.IsActive;
                    existing.AreaId = areaId;
                    existing.CityId = cityId;
                    existing.SubAreaID = subAreaId;
                    existing.ZohoRecordId = all.Id;

                    if (all.RecordImage != null)
                    {
                        var logoPath = await TryDownloadProductImageAsync(all.Id, all.RecordImage);
                        if (!string.IsNullOrWhiteSpace(logoPath))
                        {
                            existing.Logo = logoPath;
                            _logger.LogInformation("Logo updated for HealthEntity: {LogoPath}", logoPath);
                        }
                    }

                    _healthEntityRepository.Update(existing);
                    _unitOfWork.Commit();

                    _logger.LogInformation("Updated HealthEntity from Zoho Product. HealthEntityId: {Id}", existing.Id);

                    if (!string.IsNullOrWhiteSpace(all.DoctorNationalId2))
                    {
                        await LinkDoctorByNationalIdAsync(existing.Id, all.DoctorNationalId2);
                    }

                    else if (all.Doctor != null && !string.IsNullOrWhiteSpace(all.Id))
                    {
                        await LinkDoctorToHealthEntityAsync(existing.Id, all.Doctor.Id);
                    }

                    if (all.Service != null && all.Service.Any())
                        await LinkServicesToHealthEntityAsync(existing.Id, all.Service);
                    if (all.Features != null && all.Features.Any())
                        await LinkFeaturesToHealthEntityAsync(existing.Id, all.Features);

                    await CreateHealthEntityPhonesAsync(existing.Id, all);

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

        private async Task<string> GetDoctorNationalIdAsync(string doctorZohoId)
        {
            if (string.IsNullOrWhiteSpace(doctorZohoId))
                return null;

            try
            {
                using var client = await GetAuthenticatedHttpClientAsync();
                var url = BuildApiUrl($"Contacts/{doctorZohoId}?fields=National_ID2");

                _logger.LogInformation("Fetching National_ID2 for Doctor: {DoctorId}", doctorZohoId);

                var response = await client.GetAsync(url);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to fetch doctor details. Status: {Status}", response.StatusCode);
                    return null;
                }

                using var doc = JsonDocument.Parse(responseContent);
                if (doc.RootElement.TryGetProperty("data", out var dataArray) && dataArray.ValueKind == JsonValueKind.Array)
                {
                    var first = dataArray[0];
                    if (first.TryGetProperty("National_ID2", out var nationalId))
                    {
                        return nationalId.GetString();
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching National_ID2 for Doctor: {DoctorId}", doctorZohoId);
                return null;
            }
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

        public Task<IEnumerable<ZohoProductDto>> GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ZohoProductDto> GetProductAsync(string zohoId = null, string code = null)
        {
            throw new NotImplementedException();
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
                    if (!string.Equals(healthEntity.ZohoRecordId, zohoProduct.Id, StringComparison.OrdinalIgnoreCase))
                    {
                        // ⚠️ healthEntity above was loaded with AsNoTracking(). The same DbContext may already be
                        // tracking a different instance of HealthEntity #healthEntityId elsewhere in this request
                        // (e.g. the caller's own update just before firing this off), so Attach()-ing this
                        // AsNoTracking copy would throw "already being tracked". FindAsync resolves to that
                        // same tracked instance (or loads/tracks a fresh one) instead of introducing a duplicate.
                        var trackedEntity = await _healthEntityRepository.GetByIdAsync(healthEntityId);
                        if (trackedEntity != null)
                        {
                            trackedEntity.ZohoRecordId = zohoProduct.Id;
                            _unitOfWork.Commit();
                        }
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
                var uploadItems = new List<(int HealthEntityId, string ExistingZohoRecordId, ZohoProductDto Product)>();
                foreach (var entity in healthEntities)
                {
                    var product = await MapHealthEntityToZohoProductAsync(entity);
                    uploadItems.Add((entity.Id, entity.ZohoRecordId, product));
                }

                // Upload in batches of 100 (Zoho limit)
                int batchSize = 100;
                var batches = uploadItems.Batch(batchSize);

                foreach (var batch in batches)
                {
                    var batchList = batch.ToList();
                    var success = await UpsertProductsBulkAsync(batchList.Select(x => x.Product).ToList());

                    if (success)
                    {
                        successCount += batchList.Count;
                        await PersistResolvedZohoRecordIdsAsync(batchList);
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
        public async Task<int> SyncAllHealthEntitiesToZohoAsync(int Skip,int take)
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
                var uploadItems = new List<(int HealthEntityId, string ExistingZohoRecordId, ZohoProductDto Product)>();
                foreach (var entity in healthEntities)
                {
                    var product = await MapHealthEntityToZohoProductAsync(entity);
                    uploadItems.Add((entity.Id, entity.ZohoRecordId, product));
                }

                // Upload in batches of 100
                int batchSize = 1000;
                int successCount = 0;
                int failCount = 0;
                var batches = uploadItems.Batch(batchSize);
                int totalBatches = (int)Math.Ceiling((double)uploadItems.Count / batchSize);
                int currentBatch = 0;

                foreach (var batch in batches)
                {
                    currentBatch++;
                    var batchList = batch.ToList();

                    try
                    {
                        _logger.LogInformation("📦 Processing batch {Current}/{Total} ({Count} products)", 
                            currentBatch, totalBatches, batchList.Count);

                        var success = await UpsertProductsBulkAsync(batchList.Select(x => x.Product).ToList());

                        if (success)
                        {
                            successCount += batchList.Count;
                            await PersistResolvedZohoRecordIdsAsync(batchList);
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
        /// <summary>
        /// Resolves a doctor's Zoho record id inside CustomModule22 (doctor registration) — the module the
        /// "Doctor_Nme" lookup field on CustomModule6 actually points to (NOT Contacts).
        /// Priority: doc.ZohoId (verified) → search by National_ID in CustomModule22.
        /// </summary>
        private async Task<string> ResolveDoctorZohoIdInCustomModule22Async(Doctor doc)
        {
            if (doc == null)
                return null;

            var nationalId = doc.NationalId?.Trim();

            if (IsLikelyZohoRecordId(doc.ZohoId))
            {
                if (await CheckRecordExistsAsync(DoctorLookupModuleApiName, doc.ZohoId.Trim()))
                    return doc.ZohoId.Trim();

                _logger.LogWarning("⚠️ Doctor {DoctorId} stored ZohoId '{ZohoId}' not found in CustomModule22. Falling back to National_ID search.",
                    doc.Id, doc.ZohoId);
            }

            if (string.IsNullOrWhiteSpace(nationalId))
                return null;

            if (_doctorZohoIdCache.TryGetValue($"cm22:{nationalId}", out var cached))
                return cached;

            var foundId = await SearchRecordIdByFieldAsync(DoctorLookupModuleApiName, "National_ID", nationalId);
            _doctorZohoIdCache[$"cm22:{nationalId}"] = foundId;

            if (!string.IsNullOrWhiteSpace(foundId))
                _logger.LogInformation("✅ Resolved doctor {DoctorId} in CustomModule22 by National_ID → ZohoId {ZohoId}", doc.Id, foundId);
            else
                _logger.LogWarning("⚠️ Could not resolve doctor {DoctorId} (NationalId {NationalId}) in CustomModule22", doc.Id, nationalId);

            return foundId;
        }

        private static bool IsLikelyZohoRecordId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var trimmed = value.Trim();
            return trimmed.Length >= 10 && trimmed.All(char.IsDigit);
        }

        private async Task<bool> CheckRecordExistsAsync(string moduleApiName, string zohoId)
        {
            try
            {
                var url = BuildApiUrl($"{moduleApiName}/{Uri.EscapeDataString(zohoId)}");
                using var client = await GetAuthenticatedHttpClientAsync();
                var response = await client.GetAsync(url);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private async Task<string> SearchRecordIdByFieldAsync(string moduleApiName, string fieldApiName, string value)
        {
            try
            {
                var criteria = $"({fieldApiName}:equals:{value})";
                var url = BuildApiUrl($"{moduleApiName}/search?criteria={Uri.EscapeDataString(criteria)}");

                using var client = await GetAuthenticatedHttpClientAsync();
                var response = await client.GetAsync(url);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return null;

                using var doc = JsonDocument.Parse(body);
                if (!doc.RootElement.TryGetProperty("data", out var dataArray) || dataArray.ValueKind != JsonValueKind.Array || dataArray.GetArrayLength() == 0)
                    return null;

                return dataArray[0].TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
            }
            catch
            {
                return null;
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

        private async Task PersistResolvedZohoRecordIdsAsync(IEnumerable<(int HealthEntityId, string ExistingZohoRecordId, ZohoProductDto Product)> batchItems)
        {
            var resolvedItems = batchItems
                .Where(x => x.Product != null
                    && !string.IsNullOrWhiteSpace(x.Product.Id)
                    && !string.Equals(x.ExistingZohoRecordId, x.Product.Id, StringComparison.OrdinalIgnoreCase))
                .Select(x => new
                {
                    x.HealthEntityId,
                    ZohoRecordId = x.Product.Id.Trim()
                })
                .ToList();

            if (resolvedItems.Count == 0)
                return;

            var entityIds = resolvedItems.Select(x => x.HealthEntityId).Distinct().ToList();
            var entities = await _healthEntityRepository
                .GetAll()
                .Where(h => entityIds.Contains(h.Id))
                .ToListAsync();

            var updatedCount = 0;
            foreach (var entity in entities)
            {
                var resolved = resolvedItems.FirstOrDefault(x => x.HealthEntityId == entity.Id);
                if (resolved == null)
                    continue;

                entity.ZohoRecordId = resolved.ZohoRecordId;
                _healthEntityRepository.Update(entity);
                updatedCount++;
            }

            if (updatedCount > 0)
            {
                _unitOfWork.Commit();
                _logger.LogInformation("Updated local ZohoRecordId for {Count} HealthEntities after Zoho upsert.", updatedCount);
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

                        // "Doctor_Nme" on CustomModule6 is a lookup into CustomModule22 (doctor registration), not Contacts.
                        var zohoId = await ResolveDoctorZohoIdInCustomModule22Async(doc);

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
                var featuresArabic = new List<string>();
                if (healthEntity.HealthEntityFeatures != null)
                {
                    var activeFeatures = healthEntity.HealthEntityFeatures
                        .Where(f => f != null && f.Feature != null)
                        .ToList();
                    features = activeFeatures.Select(f => f.Feature.Name).Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
                    featuresArabic = activeFeatures.Select(f => f.Feature.NameAr).Where(n => !string.IsNullOrWhiteSpace(n)).ToList();
                }

                // Get insurance companies (not part of the entity's .Include() graph, so query directly)
                var insuranceCompanies = (await _insuranceRepository
                    .Where(i => i.HealthEntityID == healthEntity.Id)
                    .ToListAsync())
                    .Select(i => i.InsCompanyID)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .ToList();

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
                    Features = features,
                    InsuranceCompanies = insuranceCompanies,

                    // Arabic-labeled duplicate fields (best-guess mapping — see ZohoProductDto)
                    ClinicNameArabic = healthEntity.NameAr,
                    ServicesArabic = healthEntity.HealthEntityServices?
                        .Where(s => s != null && s.ClinicService != null)
                        .Select(s => s.ClinicService.NameAr)
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .ToList() ?? new List<string>(),
                    FeaturesArabic = featuresArabic,
                    InsuranceCompaniesArabic = insuranceCompanies,
                    GovernorateArabic = healthEntity.City?.NameAr,
                    CityArabic = healthEntity.Area?.NameAr,
                    StreetArabic = healthEntity.Street,
                    FloorArabic = healthEntity.FloorNo?.ToString(),
                    ApartmentNumberArabic = int.TryParse(healthEntity.ApartmentNo, out var aptNoAr) ? aptNoAr : (int?)null,
                    ConsultationFeeArabic = healthEntity.FixedFee?.ToString()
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