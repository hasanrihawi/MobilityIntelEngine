using com.API.Utilities;
using com.Service.Interfaces;
using com.Shared.Core;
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
        private readonly IServiceProvider _services;
        private System.Timers.Timer _timer;
        private AppSettings appSettings;
        public BackgroundHostedService(IServiceProvider services)
        {
            _services = services;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            appSettings = _services.GetRequiredService<IOptions<AppSettings>>().Value;

            this.Log().LogInformation("Background Service is starting.");
            var solt = new Random().Next(0, 60);

            if (appSettings.DataCollectorAgentSettings.SchedulerByMinutes > 0)
                _timer = new System.Timers.Timer(TimeSpan.FromMinutes(appSettings.DataCollectorAgentSettings.SchedulerByMinutes)
                                            .Add(TimeSpan.FromSeconds(solt)).TotalMilliseconds);
            else
                _timer = new System.Timers.Timer(TimeSpan.FromSeconds(5)
                                        .Add(TimeSpan.FromSeconds(solt)).TotalMilliseconds);

            _timer.Elapsed += async (sender, e) => await DoWorkAsync();
            _timer.Start();


#if DEBUG
            DoWorkAsync();
#endif

            return Task.CompletedTask;
        }

        private async Task DoWorkAsync()
        {
            _timer.Stop();

            using var scope = _services.CreateScope();

            try
            {

                var dataCollectorAgentService = scope.ServiceProvider.GetRequiredService<IDataCollectorAgentService>();

                if (dataCollectorAgentService.CanRunNow())
                {
                    this.Log().LogInformation("Timed Background Service is working.");

                    var agentResult = await dataCollectorAgentService.Process();

                    Statistics.SetNewBlocks(agentResult.ProviderBlocked);
                    Statistics.SetSuccess(agentResult.ProviderSuccess);
                    Statistics.IncrementHitDataAgent();
                }
            }
            catch (Exception ex)
            {
                this.Log().LogError(ex, "BackgroundHostedService");
            }
            finally
            {
                _timer.Start();

                //if (Statistics.IsHealthy(appSettings))
                //{
                //    _timer.Start();
                //}
                //else
                //{
                //    this.Log().LogInformation("Background Service won't work again due to the agent is unhealthy.");
                //}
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
