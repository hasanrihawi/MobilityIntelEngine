using System;
using System.Collections.Generic;
using System.Text;

namespace SqlGeneratorApp
{
    public class CategoriesWithAttributesAndValues
	{
        public string categoryId { get; set; }
        public string categoryName { get; set; }
        public string IsEditionAttribute { get; set; }
        public string attributeNameId { get; set; }
        public string attributeName { get; set; }
        public string attributeValueId { get; set; }
        public string attributeValue { get; set; }
    }
}
