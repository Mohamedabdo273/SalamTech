using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.Interfaces;

namespace SalamTech.API.Background
{
    /// <summary>
    /// Background service that refreshes Zoho access token daily
    /// </summary>
    public class ZohoTokenRefreshWorker : BackgroundService
    {
        private readonly ILogger<ZohoTokenRefreshWorker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly TimeSpan _refreshInterval = TimeSpan.FromHours(23); // Refresh every 23 hours to be safe

        public ZohoTokenRefreshWorker(
            ILogger<ZohoTokenRefreshWorker> logger, 
            IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ZohoTokenRefreshWorker started. Will refresh token every {Hours} hours", _refreshInterval.TotalHours);

            // Wait 1 minute before first execution to allow app to fully start
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    _logger.LogInformation("Starting Zoho token refresh cycle at {Time}", DateTime.UtcNow);

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var zohoService = scope.ServiceProvider.GetRequiredService<IZohoCrmService>();
                        var newToken = await zohoService.RefreshAccessTokenAsync();
                        
                        _logger.LogInformation("✅ Zoho token refreshed successfully. Token starts with: {TokenPrefix}...", 
                            newToken?.Substring(0, Math.Min(20, newToken?.Length ?? 0)));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "❌ Error during Zoho token refresh cycle");
                }

                try
                {
                    _logger.LogInformation("Next Zoho token refresh scheduled at {NextRefresh}", 
                        DateTime.UtcNow.Add(_refreshInterval));
                    
                    await Task.Delay(_refreshInterval, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    _logger.LogInformation("Zoho token refresh cancelled - graceful shutdown");
                }
            }

            _logger.LogInformation("ZohoTokenRefreshWorker stopping.");
        }
    }
}
