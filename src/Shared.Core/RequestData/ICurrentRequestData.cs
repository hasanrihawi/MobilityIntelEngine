using System;

namespace com.Shared.Core
{
    public interface ICurrentRequestData
    {
        string ServiceId { get; }
        Guid CorrelationId { get; }
        DateTime RequestStartDate { get; }
        string Authorization { get; set; }
    
        long? UserId { get; set; }
        Guid? UserReferenceId { get; set; }
        string UserExternalReferenceId { get; set; }

        string FullName { get; set; }
        string UserName { get; set; }
        string Email { get; set; }

        void Set(string authorization, string correlationId = null);

    }
}
