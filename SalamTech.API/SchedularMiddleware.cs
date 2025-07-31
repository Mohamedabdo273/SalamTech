using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SalamTech.BLL;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SalamTech.API
{
    public class MyScheduler : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        public MyScheduler(IServiceScopeFactory serviceScopeFactory) => _serviceScopeFactory = serviceScopeFactory;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Option 1
            while (!stoppingToken.IsCancellationRequested)
            {
                // do async work
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var notifyService = scope.ServiceProvider.GetRequiredService<IAppointmentBLL>();
                    await notifyService.SendPatientAppointmentesForNotifications();
                }
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }

           
        }
    }
}
