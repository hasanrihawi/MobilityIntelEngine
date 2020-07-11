using com.Shared.Core;
using com.Shared.Core.AppSettings;
using com.Shared.Core.Consts;
using IdentityServer4.AccessTokenValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Threading.Tasks;

namespace com.Service.Authentication
{
    public static class AddAuthenticationClient
    {
        private static ErrorsInformation errorInfo;
        public static IServiceCollection AddAuthentication(this IServiceCollection builder,
            AuthenticationSettings settings)
        {
            string env = Environment.GetEnvironmentVariable(EnvironmentVariableConsts.ASPNETCORE_ENVIRONMENT);
            builder.AddAuthenticationServiceClient(settings);
            var httpClientFactory = builder.BuildServiceProvider().GetService<IHttpClientFactory>();
            errorInfo = builder.BuildServiceProvider().GetService<ErrorsInformation>();

			builder.AddSingleton<IAuthorizationHandler, AuthorizationHandler>();

			var httpClient = httpClientFactory.CreateClient(StringsConsts.HttpClientServices.AuthenticationService);
            builder.AddAuthentication(IdentityServerAuthenticationDefaults.AuthenticationScheme)
              .AddIdentityServerAuthentication(opt =>
              {
                  opt.JwtBackChannelHandler = httpClient.GetHandler();
                  opt.JwtBearerEvents = new JwtBearerEvents()
                  {
                      OnAuthenticationFailed = onAuthenticationFailed,
                      OnChallenge = onChallenge
                  };
                  opt.JwtValidationClockSkew = TimeSpan.Zero;
                  opt.SupportedTokens = SupportedTokens.Jwt;
                  opt.Authority = settings.Authority;
                  opt.ApiName = settings.ApiResourceName;
                  opt.LegacyAudienceValidation = false;
                  if (env == EnvironmentVariableConsts.DevelopmentEnvironment)
                    opt.RequireHttpsMetadata = false;
#if DEBUG
                  opt.RequireHttpsMetadata = false;
#endif


              });
            return builder;
        }

        private static Task onChallenge(JwtBearerChallengeContext arg)
        {
            typeof(AddAuthenticationClient).Name.Log().LogInformation($"Authentication {arg.Scheme.DisplayName} challenge.");
            if (!arg.Request.Headers.Keys.Contains(HttpRequestHeader.Authorization.ToString()))
                throw new AuthenticationException(StringsConsts.Locations.Authorization, ErrorCodes.HeaderNotProvided, "", new Exception());

            switch (arg.AuthenticateFailure)
            {
                case AuthenticationException ex:
                    return Task.CompletedTask;
                default:
                    throw new AuthenticationException(StringsConsts.Locations.Authorization, ErrorCodes.TokenIsInvalid, "", arg.AuthenticateFailure);
            }
        }

        private static Task onAuthenticationFailed(AuthenticationFailedContext arg)
        {
            typeof(AddAuthenticationClient).Name.Log().LogInformation(arg.Exception, "Authentication failed with multiple exceptions", $"Authentication {arg.Scheme.DisplayName} challenge.");
            switch (arg.Exception)
            {
                case InvalidOperationException _:
                    throw new ServiceNotAvailableException(StringsConsts.Locations.AuthenticationService, ErrorCodes.RecoverableTechnicalIssue, "", arg.Exception);
            }
            return Task.CompletedTask;
        }

        static readonly FieldInfo HandlerFieldInfo = typeof(HttpMessageInvoker)
            .GetField("_handler", BindingFlags.NonPublic | BindingFlags.Instance);
        internal static HttpMessageHandler GetHandler(this HttpClient httpClient) =>
            (HttpMessageHandler)HandlerFieldInfo.GetValue(httpClient);
    }
}