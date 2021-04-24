using com.Shared.Core.AppSettings;
using com.Shared.Core.Audit;
using com.Shared.Core.Consts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Polly;
using Refit;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace com.Shared.Core
{
    public static class AppHttpClient
    {
        private static readonly JsonSerializerSettings settings = new JsonSerializerSettings
        {
            Converters = new List<JsonConverter>
            {
                new StringEnumConverter { AllowIntegerValues = false, NamingStrategy = new CamelCaseNamingStrategy()},
                new IsoDateTimeConverter()
                {
                    DateTimeFormat = "yyyy-MM-ddTHH:mm:ssZ",
                    DateTimeStyles = DateTimeStyles.AssumeUniversal
                }
            },
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };

        public static IServiceCollection AddAppHttpClient<T>(this IServiceCollection builder, string profileName,
          IHttpClientSettings httpClientSettings) where T : class
        {
            builder.AddHttpClient(profileName, client =>
            {
                client.BaseAddress = new Uri(httpClientSettings.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(httpClientSettings.RequestTimeout);
            })
                .AddTypedClient((client, provider) => RestService.For<T>(client, new RefitSettings
                {
                    //not supported with last refit version 
                    //JsonSerializerSettings = settings 
                }))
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
    }


}
