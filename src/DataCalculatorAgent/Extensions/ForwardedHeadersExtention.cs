using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.API.Extensions
{
    public static class ForwardedHeadersExtention
    {
        public static IApplicationBuilder UseApplicationForwardedHeaders(this IApplicationBuilder app)
        {
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.All,
                ForwardedForHeaderName = "X-Forwarded-For",
                ForwardedHostHeaderName = "X-Forwarded-Host",
                ForwardedProtoHeaderName = "X-Forwarded-Proto"
            });
            app.Use((context, next) =>
            {
                if (context.Request.Headers.TryGetValue("X-Forwarded-PathBase", out var pathBase))
                    context.Request.PathBase = new PathString(pathBase).Value;
                if (context.Request.Headers.TryGetValue("X-Forwarded-Proto", out var scheme))
                    context.Request.Scheme = scheme;
                return next();
            });
            return app;
        }
    }
}
