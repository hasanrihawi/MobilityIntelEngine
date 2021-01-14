using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.SearchModel
{
    public class SpecificationSearch
    {
        public string ProvidedName { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }

        public List<SpecificationAttributeForSearch> Attributes { get; set; }

        public SpecificationSearch()
        {
            Attributes = new List<SpecificationAttributeForSearch>();
        }
    }

    public class SpecificationAttributeForSearch
    {
        public string AttributeName { get; set; }
        public string AttributeValue { get; set; }

        public override string ToString()
        {
            return $@"{AttributeName} {AttributeValue}";
        }
    }
}
