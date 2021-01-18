using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models.SearchModel
{
    public class EditionSearchCriteria
    {
        public string ProvidedName { get; set; }
        public string ProductName { get; set; }
        public string BrandName { get; set; }
        public string CategoryName { get; set; }

        public int Confidence
        {
            get
            {
                if (CategoryAttributes.Any())
                    return (MatchedAttributes.Count * 100) / CategoryAttributes.Count;
                else
                    return 0;
            }
        }

        public List<CategoryAttributeForReturn> CategoryAttributes { get; set; }

        public List<EditionAttributeForSearch> MatchedAttributes { get; set; }


        public bool IsProductNameMatched()
        {
            return !string.IsNullOrEmpty(ProductName);
        }


        public EditionSearchCriteria()
        {
            MatchedAttributes = new List<EditionAttributeForSearch>();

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
