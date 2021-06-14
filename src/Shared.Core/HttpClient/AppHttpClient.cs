using com.Shared.Core.AppSettings;
using com.Shared.Core.Audit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Polly;
using Refit;
using System;

namespace com.Shared.Core
{
    public static class AppHttpClient
    {
        public static IServiceCollection AddAppHttpClient<T>(this IServiceCollection builder, string profileName,
          IHttpClientSettings httpClientSettings) where T : class
        {
            builder.AddHttpClient(profileName, client =>
            {
                client.BaseAddress = new Uri(httpClientSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(httpClientSettings.RequestTimeout);
            })
                .AddTypedClient((client, provider) => RestService.For<T>(client))
                .AddTransientHttpErrorPolicy(opt =>
                    opt.WaitAndRetryAsync(httpClientSettings.RetryAttempts,
                        i => TimeSpan.FromMilliseconds(httpClientSettings.RetryInterval),
                        (result, span, index, context) =>
                        {
                            typeof(AppHttpClient).Name.Log().LogDebug(result.Exception,
                                $"Retry number {index} out of {httpClientSettings.RetryAttempts} for sending to {profileName}");
                        }
                    )
                );
            return builder;
        }

        public static IServiceCollection AddAuthenticationServiceClient(this IServiceCollection builder,
         AuthenticationSettings settings)
        {
            builder.AddHttpClient(StringsConsts.HttpClientServices.AuthenticationService)
                .AddTransientHttpErrorPolicy(opt =>
                    opt.WaitAndRetryAsync(settings.RetryAttempts,
                        i => TimeSpan.FromMilliseconds(settings.RetryInterval),
                        (result, span, index, context) =>
                        {
                            typeof(AppHttpClient).Name.Log().LogDebug(result.Exception,
                                $"Retry number {index} out of {settings.RetryAttempts} for Getting from Authentication service");
                        }
                    )
                );
            return builder;
        }

        public static IServiceCollection AddAuditClient(this IServiceCollection builder, AppSettings.AppSettings settings)
        {
            return builder.AddAppHttpClient<IAuditService>(StringsConsts.HttpClientServices.AuditService, settings.AuditSettings);
        }

        public static IServiceCollection AddNotificationClient(this IServiceCollection builder, AppSettings.AppSettings settings)
        {
            return builder.AddAppHttpClient<INotificationService>(StringsConsts.HttpClientServices.NotificationService, settings.NotificationSettings);
        }
    }
}