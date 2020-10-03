using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class SpecificationForReturn
    {
        public string ProductReferenceId { get; set; }
        public string EditionReferenceId { get; set; }
        public Guid ReferenceId { get; set; }
        public string Name { get; set; }
        public List<SpecificationAttributeForReturn> Attributes { get; set; }
    }

    public class SpecificationAttributeForReturn
    {
        public string AttributeName { get; set; }
        public string AttributeValue { get; set; }
        public bool IsEditionAttribute { get; set; }
    }


}
