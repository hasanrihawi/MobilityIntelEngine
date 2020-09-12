using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class SpecificationForAdd
    {
        public Guid ProductReferenceId { get; set; }
        public string Name { get; set; }
        public List<SpecificationAttributeForAdd> Attributes { get; set; }
    }

    public class SpecificationAttributeForAdd
    {
        public Guid AttributeNameReferenceId { get; set; }

        public Guid AttributeValueReferenceId { get; set; }
    }
}
