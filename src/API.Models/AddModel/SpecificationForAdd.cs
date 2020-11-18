using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class SpecificationForAdd
    {
        public Guid ProductReferenceId { get; set; }
        public List<SpecificationAttributeForAdd> Attributes { get; set; }


    }

    public class SpecificationAttributeForAdd
    {
        public string AttributeName { get; set; }

        public string AttributeValue { get; set; }

        public override string ToString()
        {
            return $"{AttributeName} : {AttributeValue}";
        }
    }
}
