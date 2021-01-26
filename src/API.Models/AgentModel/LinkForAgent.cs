using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class LinkForAgent
    {
        public int Id { get; set; }
        public string ReferenceId { get; set; }
        public int SpecificationId { get; set; }

        public int ProviderId { get; set; }

        public string ProviderName { get; set; }
        //public string ProviderStartText { get; set; }
        //public string ProviderEndText { get; set; }
        //public string ProviderPriceExpressions { get; set; }
        public bool ProviderIsMixedIterations { get; set; }
        public int ProviderIterationPeriodByMinutes { get; set; }

        public List<ProcessingTemplateForAgent> ProviderTemplates { get; set; }

        public bool IsActive { get; set; }

        public string URL { get; set; }

        public DateTime NextTime { get; set; }

        public DateTime OriginalNextTime { get; set; }

        public DateTime Timestamp { get; set; }

        public DateTime? LastCall { get; set; }
        public int LastStatus { get; set; }
        public string LastActivityDescription { get; set; }

        public TimeSpan Latency { get { return DateTime.UtcNow - OriginalNextTime; } }
    }
}