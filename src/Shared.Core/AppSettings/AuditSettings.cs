using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.AppSettings
{
    public class AuditSettings : IHttpClientSettings
    {
        public int RetryInterval { get; set; }
        public string BaseUrl { get; set; }
        public int RetryAttempts { get; set; }
        public int RequestTimeout { get; set; }
    }
}
