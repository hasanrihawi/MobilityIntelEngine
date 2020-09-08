using com.Service.Interfaces;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace com.API.BackgroundTasks
{
    internal class BackgroundHostedService : IHostedService, IDisposable
    {
        private readonly ILogger _logger;
        private readonly IServiceProvider _services;
        private System.Timers.Timer _timer;

        public BackgroundHostedService(ILogger<BackgroundHostedService> logger, IServiceProvider services)
        {
            _logger = logger;
            _services = services;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var appSettings = _services.GetRequiredService<IOptions<AppSettings>>().Value;

            _logger.LogInformation("Timed Background Service is starting.");
            _timer = new System.Timers.Timer(TimeSpan.FromMinutes(appSettings.DataCalculatorAgentSettings.SchedulerByMinutes).TotalMilliseconds);
            _timer.Elapsed += async (sender, e) => await DoWorkAsync();
            _timer.Start();


            await DoWorkAsync();

            //return Task.CompletedTask;
        }

        private async Task DoWorkAsync()
        {
            _timer.Stop();
            _logger.LogInformation("Background Service is working.");

            using var scope = _services.CreateScope();

            try
            {

                var dataCollectorAgentService = scope.ServiceProvider.GetRequiredService<IDataCalculatorAgentService>();

                var errors = await dataCollectorAgentService.Process();

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "BackgroundHostedService");
            }
            finally
            {
                _timer.Start();
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Timed Background Service is stopping.");

            _timer?.Stop();

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
