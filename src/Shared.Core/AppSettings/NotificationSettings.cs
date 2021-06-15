using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.AppSettings
{
    public class NotificationSettings : IHttpClientSettings
    {
        public string BaseUrl { get; set; }
        public int RetryInterval { get; set; }
        public int RetryAttempts { get; set; }
        public int RequestTimeout { get; set; }
    }
}
