using CsvHelper.Configuration.Attributes;
using System.Collections.Generic;

namespace com.API.Models.ImportModel
{
    public class PhotocopierRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Connectivity")]
        public string Connectivity { get; set; }

        [Name("Device Type")]
        public string Type { get; set; }

        [Name("Color")]
        public string Color { get; set; }

        [Name("Grade")]
        public string Grade { get; set; }

        public override List<SpecificationAttributeForAdd> GenerateAttributes()
        {
            List<SpecificationAttributeForAdd> spec = new List<SpecificationAttributeForAdd>();

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Year",
                AttributeValue = GetAttributeValue(Year, "Year")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Connectivity",
                AttributeValue = GetAttributeValue(Connectivity, "Connectivity")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Device Type",
                AttributeValue = GetAttributeValue(Type, "Device Type")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Color",
                AttributeValue = GetAttributeValue(Color, "Color")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Grade",
                AttributeValue = GetAttributeValue(Grade, "Grade")
            });

            return spec;
        }
    }
}
