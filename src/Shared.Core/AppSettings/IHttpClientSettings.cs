using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core
{
    public interface IHttpClientSettings
    {
        int RetryInterval { get; set; }
        string BaseUrl { get; set; }
        int RetryAttempts { get; set; }
        int RequestTimeout { get; set; }
    }
}
