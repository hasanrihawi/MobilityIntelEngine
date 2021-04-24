using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.Audit
{
    public class UsageRequest
    {
        public string UserName { get; set; }
        public Guid CorrelationId { get; set; }
        public string RequestHttpStatus { get; set; }
        public string ResponseHttpStatus { get; set; }
        public string Description { get; set; }
        public string AccessedServiceName { get; set; }
        public string AccessedFunction { get; set; }
        public List<ApiPayload> Payload { get; set; } = new List<ApiPayload>();
    }

    public class ApiPayload
    {
        public ApiPayload(string name, string value)
        {
            Name = name;
            Value = value;
        }

        public string Name { get; set; }

        public string Value { get; set; }
    }
}
