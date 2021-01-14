using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.SearchModel
{
    public class EditionSearch
    {
        public string ProvidedName { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }

        public List<EditionAttributeForSearch> Attributes { get; set; }

        public bool IsMatched()
        {
            return !string.IsNullOrEmpty(ProductName);
        }

        public EditionSearch()
        {
            Attributes = new List<EditionAttributeForSearch>();
        }
    }

    public class EditionAttributeForSearch
    {
        public string AttributeName { get; set; }
        public string AttributeValue { get; set; }

        public override string ToString()
        {
            return $@"{AttributeName} {AttributeValue}";
        }
    }
}
