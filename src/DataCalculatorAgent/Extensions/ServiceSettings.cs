using com.Shared.Core.AppSettings;
using com.Shared.Core.Consts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;

namespace com.API.Extensions
{
    public static class ServiceSettings
    {
        public static void AddCorsPolicy(this IServiceCollection service) {
            service.AddCors(p => p.AddPolicy(PoliciesConsts.AllowAll, builder =>
            {
                builder.AllowAnyOrigin();
                builder.AllowAnyMethod();
                builder.AllowAnyHeader();
                builder.SetPreflightMaxAge(TimeSpan.FromSeconds(30));
            }));
        }
        public static void AddJsonSettings(this IServiceCollection service)
        {
            var settings = new JsonSerializerSettings();
            settings.Converters.Add(new StringEnumConverter { AllowIntegerValues = false, NamingStrategy = new CamelCaseNamingStrategy() });
            JsonConvert.DefaultSettings = () => settings;
        }
        public static void AddAppSettings(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddOptions();
            service.Configure<AppSettings>(configuration);
        }
        public static void AddFilters(this IServiceCollection service)
        {

		}
    }
}
