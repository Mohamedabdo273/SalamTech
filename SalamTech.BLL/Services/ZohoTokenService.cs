using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Singleton service that manages the Zoho access token and shares it across all Zoho services.
    /// Registered as Singleton so the token is cached in memory across all requests.
    /// </summary>
    public class ZohoTokenService : IZohoTokenService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ZohoSettings _zohoSettings;
        private readonly ILogger<ZohoTokenService> _logger;

        private string _accessToken;
        private DateTime _tokenExpiryTime;
        // After Zoho answers "too many requests", stop calling it for a while: every extra call extends the block.
        private DateTime _rateLimitedUntil = DateTime.MinValue;
        private static readonly TimeSpan RateLimitCooldown = TimeSpan.FromMinutes(2);
        private readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);

        public ZohoTokenService(
            IHttpClientFactory httpClientFactory,
            IOptions<ZohoSettings> zohoOptions,
            ILogger<ZohoTokenService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _zohoSettings = zohoOptions?.Value ?? new ZohoSettings();
            _logger = logger;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiryTime)
                return _accessToken;

            return await GetOrRefreshAsync();
        }

        public Task<string> ForceRefreshAsync() => RefreshAsync(rejectedToken: null, force: true);

        public Task<string> RefreshAfterRejectionAsync(string rejectedToken) => RefreshAsync(rejectedToken, force: false);

        private async Task<string> GetOrRefreshAsync() => await RefreshAsync(rejectedToken: null, force: false);

        /// <summary>
        /// force = true: always mint a new token.
        /// rejectedToken set: mint a new one only if the cache still holds that rejected token
        /// (Zoho revokes the oldest access tokens when too many are issued for the same refresh token,
        /// so a cached token can die before its expiry time).
        /// </summary>
        private async Task<string> RefreshAsync(string rejectedToken, bool force)
        {
            await _lock.WaitAsync();
            try
            {
                // Double-check after acquiring lock — reuse the cached token unless it is the rejected one
                var cachedValid = !string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _tokenExpiryTime;
                var cachedIsRejected = rejectedToken != null && string.Equals(_accessToken, rejectedToken, StringComparison.Ordinal);
                if (!force && cachedValid && !cachedIsRejected)
                    return _accessToken;

                if (DateTime.UtcNow < _rateLimitedUntil)
                {
                    // A token that has not expired yet is still usable (only a rejected one is not).
                    if (cachedValid && !cachedIsRejected)
                        return _accessToken;
                    throw new HttpRequestException(
                        $"Zoho auth is rate-limited; not calling Zoho again until {_rateLimitedUntil:HH:mm:ss} UTC.");
                }

                var authUrl = GetEffectiveAuthUrl();
                _logger.LogInformation("Refreshing Zoho access token from {AuthUrl}", authUrl);

                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(60);

                var formData = new Dictionary<string, string>
                {
                    { "grant_type",    "refresh_token" },
                    { "client_id",     _zohoSettings.ClientId },
                    { "client_secret", _zohoSettings.ClientSecret },
                    { "refresh_token", _zohoSettings.RefreshToken }
                };

                var request = new HttpRequestMessage(HttpMethod.Post, authUrl)
                {
                    Content = new FormUrlEncodedContent(formData)
                };

                HttpResponseMessage response = null;
                string responseContent = null;

                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    var req = new HttpRequestMessage(HttpMethod.Post, authUrl)
                    {
                        Content = new FormUrlEncodedContent(formData)
                    };
                    response = await client.SendAsync(req);
                    responseContent = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode) break;

                    // Rate-limited — wait before retry
                    if ((int)response.StatusCode == 400 && responseContent.Contains("too many requests") && attempt < 3)
                    {
                        _logger.LogWarning("Zoho auth rate-limited. Retrying in {Delay}s (attempt {Attempt}/3)...", attempt * 5, attempt);
                        await Task.Delay(TimeSpan.FromSeconds(attempt * 5));
                    }
                    else break;
                }

                if (!response.IsSuccessStatusCode)
                {
                    if (responseContent?.Contains("too many requests") == true)
                    {
                        _rateLimitedUntil = DateTime.UtcNow.Add(RateLimitCooldown);
                        _logger.LogError("Zoho auth rate-limited; pausing token refresh until {Until} UTC", _rateLimitedUntil);
                    }
                    throw new HttpRequestException($"Zoho auth failed ({(int)response.StatusCode}): {responseContent}");
                }

                var tokenResponse = JsonSerializer.Deserialize<ZohoTokenResponse>(responseContent);
                if (string.IsNullOrEmpty(tokenResponse?.AccessToken))
                    throw new InvalidOperationException($"Failed to parse Zoho access token. Raw: {responseContent}");

                _accessToken = tokenResponse.AccessToken;
                _tokenExpiryTime = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn - 60);

                _logger.LogInformation("Zoho token refreshed. Expires at {Expiry}", _tokenExpiryTime);
                return _accessToken;
            }
            finally
            {
                _lock.Release();
            }
        }

        private string GetEffectiveAuthUrl()
        {
            var configured = _zohoSettings?.AuthUrl;
            if (string.IsNullOrWhiteSpace(configured))
                configured = "https://accounts.zoho.com/oauth/v2/token";

            if (string.IsNullOrWhiteSpace(_zohoSettings?.ApiBaseUrl) ||
                !Uri.TryCreate(_zohoSettings.ApiBaseUrl, UriKind.Absolute, out var apiUri))
                return configured;

            var apiHost = apiUri.Host.ToLowerInvariant();
            string preferredAuthHost = null;

            if      (apiHost.Contains("zohoapis.eu"))     preferredAuthHost = "accounts.zoho.eu";
            else if (apiHost.Contains("zohoapis.in"))     preferredAuthHost = "accounts.zoho.in";
            else if (apiHost.Contains("zohoapis.com.au")) preferredAuthHost = "accounts.zoho.com.au";
            else if (apiHost.Contains("zohoapis.jp"))     preferredAuthHost = "accounts.zoho.jp";
            else if (apiHost.Contains("zohoapis.com.cn")) preferredAuthHost = "accounts.zoho.com.cn";
            else if (apiHost.Contains("zohoapis.sa"))     preferredAuthHost = "accounts.zoho.sa";
            else if (apiHost.Contains("zohoapis.com"))    preferredAuthHost = "accounts.zoho.com";

            if (string.IsNullOrWhiteSpace(preferredAuthHost))
                return configured;

            return $"https://{preferredAuthHost}/oauth/v2/token";
        }

        private sealed class ZohoTokenResponse
        {
            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }
            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }
        }
    }
}
