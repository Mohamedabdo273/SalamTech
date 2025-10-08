//using System;
//using System.Threading;
//using System.Threading.Tasks;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using Microsoft.Extensions.Logging;
//using SalamTech.BLL.Interfaces;

//namespace SalamTech.API.Background
//{
//    public class ZohoUsersImportWorker : BackgroundService
//    {
//        private readonly ILogger<ZohoUsersImportWorker> _logger;
//        private readonly IServiceProvider _serviceProvider;
//        private readonly TimeSpan _interval;

//        public ZohoUsersImportWorker(ILogger<ZohoUsersImportWorker> logger, IServiceProvider serviceProvider)
//        {
//            _logger = logger;
//            _serviceProvider = serviceProvider;
//            _interval = TimeSpan.FromMinutes(1);
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            _logger.LogInformation("ZohoUsersImportWorker started. Interval: {Interval} minutes", _interval.TotalMinutes);

//            while (!stoppingToken.IsCancellationRequested)
//            {
//                try
//                {
//                    using (var scope = _serviceProvider.CreateScope())
//                    {
//                        var zohoService = scope.ServiceProvider.GetRequiredService<IZohoCrmService>();
//                        var added = await zohoService.ImportUsersFromZohoAsync();
//                        _logger.LogInformation("Zoho users import cycle completed. Added: {Added}", added);
//                    }
//                }
//                catch (Exception ex)
//                {
//                    _logger.LogError(ex, "Error during Zoho users import cycle");
//                }

//                try
//                {
//                    await Task.Delay(_interval, stoppingToken);
//                }
//                catch (TaskCanceledException)
//                {
//                    // graceful shutdown
//                }
//            }

//            _logger.LogInformation("ZohoUsersImportWorker stopping.");
//        }
//    }
//}
