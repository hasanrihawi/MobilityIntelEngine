using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace com.Shared.Core
{
    public interface ILogWrapper

    {
        ILogger GetLogger(object obj);

        ILogger GetLogger<T>();

        void SetContextValue(params KeyValuePair<string, object>[] values);

        void SetContextValue(string key, object value);
        void UnsetContextValue(string key);

        void SetLogLevel(string logLevel);
    }
}
