using System;
using System.Collections.Generic;
using System.Text;

namespace com.Shared.Core.DomainEvent
{
    public class IncidentOccurred : IDomainEvent
    {
        public string OriginalPayload { get; set; }
         public Guid CorrelationId { get; set; }
         public string ServiceId { get; set; }
        public Exception Exception { get; set; }
        public List<ErrorDetails> Data { get; set; }
        public string AuthenticationToken { get; set; }
    }
}