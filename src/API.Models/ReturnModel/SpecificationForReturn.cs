using System;
using System.Collections.Generic;

namespace com.API.Models
{
    public class SpecificationForReturn
    {
        public string ProductReferenceId { get; set; }
        public string EditionReferenceId { get; set; }
        public Guid ReferenceId { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Name { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }
        public List<SpecificationAttributeForReturn> Attributes { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    public class SpecificationAttributeForReturn
    {
        public string AttributeName { get; set; }
        public string AttributeValue { get; set; }
        public bool IsEditionAttribute { get; set; }

        public override string ToString()
        {
            return $"{AttributeName}: {AttributeValue}";
        }
    }
}
