using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class ProductRow
    {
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
            string attributeValue_Name = value.Trim();

            if (attributeValue_Name == "N/A")
                attributeValue_Name = $"{name}(N/A)";

            return attributeValue_Name;
        }
    }
}
