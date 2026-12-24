using Microsoft.Extensions.Logging;
using SalamTech.BLL.Interfaces;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace SalamTech.BLL.Services
{
    /// <summary>
    /// Retries a Zoho API call once when Zoho answers 401 INVALID_TOKEN.
    /// Several services mint their own access tokens from the same refresh token, and Zoho revokes the oldest
    /// access tokens when too many are issued — so a cached token can die before its expiry time.
    /// On INVALID_TOKEN this handler gets a fresh token from <see cref="IZohoTokenService"/> and resends the request.
    /// Only requests to *.zohoapis.* hosts are touched.
    /// </summary>
    public class ZohoInvalidTokenRetryHandler : DelegatingHandler
    {
        private readonly IZohoTokenService _zohoTokenService;
        private readonly ILogger<ZohoInvalidTokenRetryHandler> _logger;

        public ZohoInvalidTokenRetryHandler(IZohoTokenService zohoTokenService, ILogger<ZohoInvalidTokenRetryHandler> logger)
        {
            _zohoTokenService = zohoTokenService;
            _logger = logger;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!IsZohoApi(request.RequestUri))
                return await base.SendAsync(request, cancellationToken);

            // Buffer the body so it can be sent a second time
            if (request.Content != null)
                await request.Content.LoadIntoBufferAsync();

            var response = await base.SendAsync(request, cancellationToken);
            if (response.StatusCode != HttpStatusCode.Unauthorized || !await IsInvalidTokenAsync(response))
                return response;

            var rejectedToken = request.Headers.Authorization?.Parameter;
            _logger.LogWarning("Zoho rejected the access token (INVALID_TOKEN) for {Method} {Url} — refreshing and retrying once",
                request.Method, request.RequestUri);

            string newToken;
            try
            {
                newToken = await _zohoTokenService.RefreshAfterRejectionAsync(rejectedToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not refresh the Zoho access token after INVALID_TOKEN");
                return response;
            }

            if (string.IsNullOrWhiteSpace(newToken))
                return response;

            var retry = await CloneAsync(request);
            retry.Headers.Authorization = new AuthenticationHeaderValue("Zoho-oauthtoken", newToken);

            response.Dispose();
            return await base.SendAsync(retry, cancellationToken);
        }

        private static bool IsZohoApi(Uri uri) =>
            uri != null && uri.Host.Contains("zohoapis.", StringComparison.OrdinalIgnoreCase);

        private static async Task<bool> IsInvalidTokenAsync(HttpResponseMessage response)
        {
            if (response.Content == null)
                return false;

            await response.Content.LoadIntoBufferAsync();
            var body = await response.Content.ReadAsStringAsync();
            return body != null && body.Contains("INVALID_TOKEN", StringComparison.OrdinalIgnoreCase);
        }

        private static async Task<HttpRequestMessage> CloneAsync(HttpRequestMessage request)
        {
            var clone = new HttpRequestMessage(request.Method, request.RequestUri) { Version = request.Version };

            foreach (var header in request.Headers)
                clone.Headers.TryAddWithoutValidation(header.Key, header.Value);

            if (request.Content != null)
            {
                var bytes = await request.Content.ReadAsByteArrayAsync();
                var content = new ByteArrayContent(bytes);
                foreach (var header in request.Content.Headers)
                    content.Headers.TryAddWithoutValidation(header.Key, header.Value);
                clone.Content = content;
            }

            foreach (var option in request.Options)
                ((System.Collections.Generic.IDictionary<string, object>)clone.Options)[option.Key] = option.Value;

            return clone;
        }
    }
}
