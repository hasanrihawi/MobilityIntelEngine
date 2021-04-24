using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

namespace com.Shared.Core.Audit
{
    public static class Extensions
    {
        public static UsageRequest GenerateRequest(this HttpContext httpContext, ICurrentRequestData currentRequestData, string serviceName, string bodyAsText)
        {
            UsageRequest request = new UsageRequest();
            request.CorrelationId = currentRequestData.CorrelationId;
            request.UserName = currentRequestData.UserId?.ToString() ?? "*Anonymous*";

            request.RequestHttpStatus = httpContext.Request.Method;
            request.ResponseHttpStatus = httpContext.Response.StatusCode.ToString();
            request.AccessedServiceName = serviceName;
            request.AccessedFunction = httpContext.Request.Host + httpContext.Request.Path;

            if (httpContext.Request.Method == HttpMethods.Get)
            {
                foreach (var query in httpContext.Request.Query)
                {
                    request.Payload.Add(new ApiPayload(query.Key, query.Value));
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(bodyAsText))
                {
                    dynamic stuff = JsonConvert.DeserializeObject(bodyAsText);

                    foreach (var item in stuff)
                        request.Payload.Add(new ApiPayload(item.Name, item.Value.ToString()));

                }

            }

            return request;
        }
    }
}
