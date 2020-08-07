using System;

namespace com.Shared.Core
{
    public interface ICurrentRequestData
    {
        string ServiceId { get; }
        Guid CorrelationId { get; }
        DateTime RequestStartDate { get; }
        string Authorization { get; set; }
    
        int UserId { get; set; }

        void Set(string authorization, string correlationId);

    }
}
