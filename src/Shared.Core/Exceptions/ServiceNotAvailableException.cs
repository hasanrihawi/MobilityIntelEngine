using System;
namespace com.Shared.Core
{
    public class ServiceNotAvailableException : DetailedException
    {
        public ServiceNotAvailableException(string location, int code, string jsonData, Exception originalException) : base(location, code, jsonData, originalException)
        {
        }
    }
}
