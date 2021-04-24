using Refit;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Shared.Core.Audit
{
    public interface IAuditService
    {
        [Post("/AddUsage")]
        Task Audit(UsageRequest request);
    }
}
