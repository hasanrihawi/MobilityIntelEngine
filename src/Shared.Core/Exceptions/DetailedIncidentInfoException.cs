using System;
using System.Collections.Generic;
namespace com.Shared.Core
{
    public class DetailedIncidentInfoException : DetailedException
    {
        public DetailedIncidentInfoException(string location, int code, string jsonData, Exception originalException, string request, string response) : base(location, code, jsonData, originalException)
        {
            LocationCodePairs = new KeyValuePair<string, int>(location, code);
            JsonData = jsonData;
            OriginalException = originalException;
            Response = response;
            Request = request;
        }
        public string JsonData { get; }
        public KeyValuePair<string, int> LocationCodePairs { get; set; }
        public Exception OriginalException { get; }
        public string Request { get; set; }
        public string Response { get; set; }
    }
}
