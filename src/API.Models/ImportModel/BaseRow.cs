using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class BaseRow
    {
        [Index(0)]
        public string ID { get; set; }


        [Name("Brand")]
        public string Brand { get; set; }

        [Name("Category")]
        public string Category { get; set; }

        [Name("Model")]
        public string Product { get; set; }


        public override string ToString()
        {
            return $"{Brand} {Category} {Product}";
        }

        public virtual List<SpecificationAttributeForAdd> GenerateAttributes()
        {
            throw new NotImplementedException();
        }

        protected string GetAttributeValue(string value, string name)
        {
            string attributeValue_Value = value.Trim();

            if (attributeValue_Value == "N/A" || string.IsNullOrEmpty(attributeValue_Value))
                attributeValue_Value = $"{name}(N/A)";

            return attributeValue_Value;
        }


        public void FixCommonIssues()
        {
            if (Category == "HeadPhone")
                Category = "Headphone";
        }


        protected string normalizeGen(string value)
        {
            if (value.Contains("1st generation", StringComparison.InvariantCultureIgnoreCase))
                return "1st";
            else if (value.Contains("2nd generation", StringComparison.InvariantCultureIgnoreCase))
                return "2nd";
            else if (value.Contains("3rd generation", StringComparison.InvariantCultureIgnoreCase))
                return "3rd";
            else if (value.Contains("4th Generation", StringComparison.InvariantCultureIgnoreCase))
                return "4th";
            else if (value.Contains("5th Generation", StringComparison.InvariantCultureIgnoreCase))
                return "5th";


            return value;
        }

        protected string normalizeResolution(string value)
        {
            if (value.Contains("4K UHD", StringComparison.InvariantCultureIgnoreCase))
                return "4K";
            else if (value.Contains("FHD", StringComparison.InvariantCultureIgnoreCase))
                return "FULL HD";
            return value;
        }
    }
}
