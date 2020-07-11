using System;
namespace com.Shared.Core
{
    public class ResourceNotFoundException : DetailedException
    {
        public ResourceNotFoundException(string location, int code, string jsonData, Exception originalException) : base(location, code, jsonData, originalException)
        {
        }
    }
}
