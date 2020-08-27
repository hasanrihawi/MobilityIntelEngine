using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core
{
    public class FiledValidationError
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; }

        public string Message { get; }

        public FiledValidationError(string field, string message)
        {
            Field = field != string.Empty ? field : null;
            Message = message;
        }
    }
}
