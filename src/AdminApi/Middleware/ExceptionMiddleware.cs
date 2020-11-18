using com.Shared.Core;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace com.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ErrorsInformation errorsInformation;
        private ICurrentRequestData currentRequestData;

    

        public ExceptionMiddleware(RequestDelegate next, ErrorsInformation errorsInformation)
        {
            _next = next;
            this.errorsInformation = errorsInformation;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                //httpContext.Request.EnableBuffering();
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                var exception = cheekAggregateException(ex);
                

                this.Log().LogError(exception, $"ExceptionMiddleware caught exception.");
                await HandleExceptionAsync(httpContext, exception);
                
            }
        }
        private Exception cheekAggregateException(Exception exception)
        {
            return exception is AggregateException ? cheekAggregateException(exception.InnerException) : exception;
        }
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            currentRequestData = (ICurrentRequestData)context.RequestServices.GetService(typeof(ICurrentRequestData));
            LogHelper.SetContextValue(LogAdditionalKeys.UserId, currentRequestData.UserId ?? 0);

            var errorDetails = prepareErrorDetails(exception);

            context.Response.StatusCode = errorDetails.httpStatusCode ?? setSuitableStatusCode(exception);
            await context.Response.WriteAsync(errorDetails.errorSummary.ToString());
        }


        private int setSuitableStatusCode(Exception exception)
        {
            switch (exception)
            {
                case AuthenticationException _:
                    {
                        return (int)HttpStatusCode.Unauthorized;
                    }
             
                case ServiceNotAvailableException exc:
                    {
                        return (int)HttpStatusCode.ServiceUnavailable;
                    }
                case ResourceNotFoundException exc:
                    {
                        return (int)HttpStatusCode.NotFound;
                    }
                case DetailedException _:
                    {
                        return (int)HttpStatusCode.InternalServerError;
                    }
                default:
                    {
                        return (int)HttpStatusCode.InternalServerError;
                    }
            }
        }

	

        private (ErrorSummary errorSummary, int? httpStatusCode) prepareErrorDetails(Exception exception)
        {

            var res = new ErrorSummary { CorrelationId = currentRequestData.CorrelationId.ToString() };
            switch (exception)
            {
                case DetailedException detailedException:
                    {
                        var currentErrorCatalog = errorsInformation.GetErrorCatalogByCode(detailedException.LocationCodePairs.Value);
                        res.Errors = new List<ErrorDetails>
                    {
                        new ErrorDetails()
                        {
                            Location = detailedException.LocationCodePairs.Key,
                            Code = detailedException.LocationCodePairs.Value,
                            Problem = currentErrorCatalog.Problem,
                            Action = currentErrorCatalog.Action
                        }
                    };
                        if (!string.IsNullOrEmpty(detailedException.JsonData))
                            res.Response = detailedException.JsonData;
                        return (res, currentErrorCatalog.HttpResponseCode);
                    }

             
                default:
                    {
                        var currentErrorCatalog = errorsInformation.GetErrorCatalogByCode(ErrorCodes.UnrecoverableTechnicalIssue);
                        var errorDetails = new ErrorDetails()
                        {
                            Location = "Service",
                            Code = currentErrorCatalog.Code,
                            Problem = currentErrorCatalog.Problem,
                            Action = currentErrorCatalog.Action
                        };
                        res.Errors.Add(errorDetails);
                        return (res, currentErrorCatalog.HttpResponseCode);
                    }
            }
        }
    }
}
