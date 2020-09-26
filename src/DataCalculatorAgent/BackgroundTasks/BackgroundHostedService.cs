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
using com.Shared.Core;

namespace com.API.BackgroundTasks
{
    internal class BackgroundHostedService : IHostedService, IDisposable
    {
        private readonly IServiceProvider _services;
        private System.Timers.Timer _timer;

        public BackgroundHostedService(IServiceProvider services)
        {
            _services = services;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var appSettings = _services.GetRequiredService<IOptions<AppSettings>>().Value;

            this.Log().LogInformation("Timed Background Service is starting.");
            _timer = new System.Timers.Timer(TimeSpan.FromMinutes(appSettings.DataCalculatorAgentSettings.SchedulerByMinutes).TotalMilliseconds);
            _timer.Elapsed += async (sender, e) => await DoWorkAsync();
            _timer.Start();


            await DoWorkAsync();

            //return Task.CompletedTask;
        }

        private async Task DoWorkAsync()
        {
            _timer.Stop();
            this.Log().LogInformation("Background Service is working.");

            using var scope = _services.CreateScope();

            try
            {

                var dataCollectorAgentService = scope.ServiceProvider.GetRequiredService<IDataCalculatorAgentService>();

                if (dataCollectorAgentService.CanRunNow())
                {
                    var errors = await dataCollectorAgentService.Process();
                }
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "BackgroundHostedService");
            }
            finally
            {
                _timer.Start();
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            this.Log().LogInformation("Timed Background Service is stopping.");

            _timer?.Stop();

            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}
