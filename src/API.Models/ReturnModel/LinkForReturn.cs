using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class LinkForReturn
    {
        public Guid ReferenceId { get; set; }
        public Guid SpecificationReferenceId { get; set; }
        public string SpecificationName { get; set; }
        public Guid ProviderReferenceId { get; set; }
        public string ProviderName { get; set; }
        public string Url { get; set; }
        
        //public long CreatedById { get; set; }

        //public User CreatedBy { get; set; }

        //public DateTime NextTime { get; set; } = DateTime.UtcNow;
    }
}
