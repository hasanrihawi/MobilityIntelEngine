using com.Shared.Core;
using com.Shared.Core.AppSettings;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System.IO;
using System.Text;
using System.Linq;
using com.Shared.Core.Audit;
using Microsoft.AspNetCore.Hosting;

namespace com.API.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate next;
        public LoggingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        public class LogOperation
        {
            public string Path;
            public string Verb;
            public long UserId;
        }
        public async Task InvokeAsync(HttpContext httpContext, IOptionsSnapshot<AppSettings> logSettings, ICurrentRequestData currentRequestData, IAuditService auditService, IWebHostEnvironment env)
        {
            httpContext.Request.EnableBuffering();
            var bodyAsText = string.Empty;
            try
            {
                bodyAsText = new StreamReader(httpContext.Request.Body).ReadToEndAsync().Result;
            }
            catch { }

            var minLogLevel = logSettings.Value.LogSettings.MinLogLevel;
            LogHelper.SetLogLevel(minLogLevel);

            DateTime start = DateTime.UtcNow;

            registerContextValue(httpContext, start, logSettings, currentRequestData);


            try
            {
                await next(httpContext);
            }
            finally
            {
                DateTime end = DateTime.UtcNow;
                var timeTaken = (end - start).Milliseconds;
                LogHelper.SetContextValue(LogAdditionalKeys.TimeTaken, timeTaken);

                string userid = currentRequestData.UserId?.ToString() ?? "Anonymous";

                if (!httpContext.Request.Path.Value.Contains("/health", StringComparison.InvariantCultureIgnoreCase) &&
                    !httpContext.Request.Path.Value.Contains("/import", StringComparison.InvariantCultureIgnoreCase))
                {
                    this.Log().LogTrace($"UserId {userid}, TimeTaken(ms):{timeTaken}, Path:{httpContext.Request.Method} {httpContext.Request.Path} ");

                    var audit = httpContext.GenerateRequest(currentRequestData, $"{env.EnvironmentName}-{StringsConsts.Services.AdminApi}", bodyAsText);
                    await auditService.Audit(currentRequestData.Authorization, audit);
                }
            }
        }


        private void registerContextValue(HttpContext httpContext, DateTime start, IOptionsSnapshot<AppSettings> logSettings, ICurrentRequestData currentRequestData)
        {
            var requestHeaders = httpContext.Request.Headers;

            if (httpContext.User.Identity.IsAuthenticated)
            {
                LogHelper.SetContextValue(LogAdditionalKeys.UserName, httpContext.User.Identity.Name);
            }

            if (string.IsNullOrEmpty(currentRequestData.Authorization))
            {
                requestHeaders.TryGetValue("authorization", out StringValues authorization);
                var auth = authorization.FirstOrDefault();

                if (auth != null)
                    currentRequestData.Set(auth);
            }

            var operation = new LogOperation() { Path = httpContext.Request.Path, Verb = httpContext.Request.Method };
            LogHelper.SetContextValue(LogAdditionalKeys.Operation, JsonConvert.SerializeObject(operation));

            LogHelper.SetContextValue(LogAdditionalKeys.UserId, currentRequestData.UserId ?? 0);

            if (!httpContext.Request.Path.Value.Contains("/import", StringComparison.InvariantCultureIgnoreCase))
            {
                var buffer = new byte[Convert.ToInt32(httpContext.Request.ContentLength)];
                httpContext.Request.Body.ReadAsync(buffer, 0, buffer.Length);
                var bodyAsText = Encoding.UTF8.GetString(buffer);

                httpContext.Request.Body.Position = 0;
                LogHelper.SetContextValue(LogAdditionalKeys.Payload, bodyAsText);
            }

            // correlation-id
            requestHeaders.TryGetValue("correlation-id", out StringValues correlationIdValues);
            if (correlationIdValues.Count > 0)
            {
                var valueString = correlationIdValues[0]?.Trim();
                if (!string.IsNullOrEmpty(valueString) && Guid.TryParse(valueString, out var correlationId))
                {
                    LogHelper.SetContextValue(LogAdditionalKeys.CorrelationId, correlationId);
                }
            }
            else
            {
                LogHelper.SetContextValue(LogAdditionalKeys.CorrelationId, currentRequestData.CorrelationId);
            }
        }
    }

}
