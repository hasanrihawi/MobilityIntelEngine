using CsvHelper.Configuration.Attributes;
using System.Collections.Generic;

namespace com.API.Models.ImportModel
{
    public class GamingConsoleRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Display Resolution")]
        public string Resolution { get; set; }

        [Name("Storage")]
        public string Storage { get; set; }

        [Name("Edition")]
        public string Edition { get; set; }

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
                AttributeName = "Display Resolution",
                AttributeValue = GetAttributeValue(Resolution, "Display Resolution")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Storage",
                AttributeValue = GetAttributeValue(Storage, "Storage")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Edition",
                AttributeValue = GetAttributeValue(Edition, "Edition")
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
