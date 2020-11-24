using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class LinkForAdd
    {
        public Guid SpecificationReferenceId { get; set; }
        //public Guid ProviderReferenceId { get; set; }
        public List<string> Urls { get; set; }

        //public long CreatedById { get; set; }

        //public User CreatedBy { get; set; }

        //public DateTime NextTime { get; set; } = DateTime.UtcNow;
    }
}
