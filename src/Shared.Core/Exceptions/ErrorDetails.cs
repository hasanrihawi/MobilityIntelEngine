using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace com.Shared.Core
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class ErrorSummary
    {
        public ErrorSummary()
        {
            Errors = new List<ErrorDetails>();
        }
        public string CorrelationId { get; set; }
        public string Response { get; set; }
        public List<ErrorDetails> Errors { get; set; }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings()
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });
        }

    }

    public class ErrorDetails
    {
        /// <summary>
        /// The location of the issue which could be a JSON path, URI parameter, http-header or a query parameter
        /// </summary>
        public string Location { get; set; }
        /// <summary>
        /// A unique code for this API that can be used to automate the handling of the issue
        /// </summary>
        public int Code { get; set; }
        /// <summary>
        /// Describes the problem such as  a missing element or a malformed one
        /// </summary>
        public string Problem { get; set; }
        /// <summary>
        /// Possible action that could be undertaken to resolve the issue
        /// </summary>
        public string Action { get; set; }
    }
}
