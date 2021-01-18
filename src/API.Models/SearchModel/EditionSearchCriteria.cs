using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace com.API.Models.SearchModel
{
    public class EditionSearchCriteria
    {
        /// <summary>
        /// Input - required
        /// </summary>
        public string ProvidedName { get; set; }

        /// <summary>
        /// Input or calculated
        /// </summary>
        public string BrandName { get; set; }

        /// <summary>
        /// Input or calculated
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// calculated
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// calculated
        /// </summary>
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

        /// <summary>
        /// calculated
        /// </summary>
        public List<CategoryAttributeForReturn> CategoryAttributes { get; set; }

        /// <summary>
        /// Input or calculated
        /// </summary>
        public List<EditionAttributeForSearch> MatchedAttributes { get; set; }

        public bool IsProductNameMatched()
        {
            return !string.IsNullOrEmpty(ProductName);
        }


        public EditionSearchCriteria()
        {
            MatchedAttributes = new List<EditionAttributeForSearch>();
            CategoryAttributes = new List<CategoryAttributeForReturn>();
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
