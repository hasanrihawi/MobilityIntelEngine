using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace com.Shared.Core
{
    public class ValidationResultModel
    {
        public int ErrorCode { get; }
        public string Message { get; }
        public string Action { get; }

        [JsonProperty(ReferenceLoopHandling = ReferenceLoopHandling.Ignore)]
        public Exception Exception { get; set; }
        public List<FiledValidationError> Errors { get; }

        private readonly ErrorsInformation errorsInformation = new ErrorsInformation();

        //public ValidationResultModel(int errorCode, ErrorsInformation errorsInformation, Exception ex = null)
        //{
        //    var errorDetails = errorsInformation.GetErrorCatalogByCode(errorCode);
        //    ErrorCode = errorDetails.Code;
        //    Message = errorDetails.Problem;
        //    Action = errorDetails.Action;
        //    Exception = ex;
        //    this.errorsInformation = errorsInformation;
        //}

        public ValidationResultModel(ModelStateDictionary modelState)
        {
            var errorDetails = errorsInformation.GetErrorCatalogByCode(ErrorCodes.ContractValidation);
            ErrorCode = errorDetails.Code;
            Message = errorDetails.Problem;
            Action = errorDetails.Action;
            Errors = modelState.Keys
                .SelectMany(key => modelState[key].Errors.Select(x => new FiledValidationError(key, string.IsNullOrEmpty(x.ErrorMessage) ? "Invalid value" : x.ErrorMessage)))
                .ToList();
        }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore, ContractResolver = new CamelCasePropertyNamesContractResolver(), ReferenceLoopHandling = ReferenceLoopHandling.Ignore, });
        }
    }
}
