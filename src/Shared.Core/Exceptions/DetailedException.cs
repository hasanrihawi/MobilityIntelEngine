using System;
using System.Collections.Generic;

namespace com.Shared.Core
{
    public class DetailedException : Exception
    {
        public DetailedException(string location, int code, string jsonData = null, Exception originalException = null)
        {
            LocationCodePairs = new KeyValuePair<string, int>(location, code);
            JsonData = jsonData;
            OriginalException = originalException;
        }
     
        public string JsonData { get; }
        public KeyValuePair<string, int> LocationCodePairs { get; set; }
        public Exception OriginalException { get; }
    }
}
