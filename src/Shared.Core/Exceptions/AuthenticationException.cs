using System;

namespace com.Shared.Core
{
    public class AuthenticationException : DetailedException
    {
        public AuthenticationException(string location, int code, string jsonData, Exception originalException)
            : base(location, code, jsonData, originalException)
        {
        }
    }
}
