using com.Shared.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace com.API.Middleware
{
    public static class ApplicationLifetimeEvents
    {
        public static void RegisterApplicationLifetimeEvents(this IHostApplicationLifetime applicationLifetime)
        {
            applicationLifetime.ApplicationStarted.Register(OnApplicationStarted);
            applicationLifetime.ApplicationStopping.Register(OnApplicationStopping);
            applicationLifetime.ApplicationStopped.Register(OnApplicationStopped);
        }
        private static void OnApplicationStarted()
        {
            typeof(ApplicationLifetimeEvents).Name.Log().LogInformation("STARTED", "Application is now ready to handle requests.");
        }
        private static void OnApplicationStopping()
        {
            typeof(ApplicationLifetimeEvents).Name.Log().LogInformation("STOPED", "Application is stopping...");
        }

        private static void OnApplicationStopped()
        {
            typeof(ApplicationLifetimeEvents).Name.Log().LogInformation("STOPED", "Application is now stopped.");
        }

    }
}
