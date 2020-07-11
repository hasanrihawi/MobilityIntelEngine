using Microsoft.Extensions.DependencyInjection;
using com.Shared.Core;


namespace com.Shared.Core.IOC
{
    public static class SharedInstaller
    {
        public static void RegisterAppComponents(this IServiceCollection services)
        {
            /*
              * ErrorsInformation IoC
              */
            services.AddSingleton<ErrorsInformation>();
            services.AddScoped<FriendlyErrorResponseFactory>();

            /*
           * CurrentRequestData IoC
           */
            services.AddScoped<ICurrentRequestData, CurrentRequestData>();
          
        }
    }
}
