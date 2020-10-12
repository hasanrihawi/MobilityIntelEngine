using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class ProviderForReturn
    {
        public Guid ReferenceId { get; set; }

        public string Name { get; set; }

        public List<ProcessingTemplateForAgent> Templates { get; set; }

        public ProviderForReturn()
        {
            Templates = new List<ProcessingTemplateForAgent>();
        }
    }
}
