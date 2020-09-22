using com.API.Utilities;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;

namespace com.API.Controllers
{
    public class ApiHealthCheck : IHealthCheck
    {
        private readonly AppSettings appSettings;
        public ApiHealthCheck(IOptions<AppSettings> options)
        {
            this.appSettings = options.Value;
        }

        public Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,

            CancellationToken cancellationToken = new CancellationToken())
        {
            foreach (var item in Statistics.OverviewBlocks)
            {
                if (item.Value >= appSettings.DataCollectorAgentSettings.MaxErrorsByProvider)
                {
                    return Task.FromResult(HealthCheckResult.Unhealthy("Data Agent API is NOT Healthy!"));
                }
            }

            return Task.FromResult(HealthCheckResult.Healthy("Data Agent API is Alive!"));

        }
    }
}
