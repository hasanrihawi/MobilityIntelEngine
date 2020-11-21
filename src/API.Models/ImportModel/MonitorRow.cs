using CsvHelper.Configuration.Attributes;
using System.Collections.Generic;

namespace com.API.Models.ImportModel
{
    public class MonitorRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Design")]
        public string Design { get; set; }

        [Name("Display Technology")]
        public string Technology { get; set; }

        [Name("Touchscreen")]
        public string Touch_Screen { get; set; }

        [Name("Display Resolution")]
        public string Resolution { get; set; }

        [Name("Screen Size")]
        public string Size { get; set; }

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
                AttributeName = "Design",
                AttributeValue = GetAttributeValue(Design, "Design")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Display Technology",
                AttributeValue = GetAttributeValue(Technology, "Display Technology")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Touchscreen",
                AttributeValue = GetAttributeValue(Touch_Screen, "Touchscreen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Display Resolution",
                AttributeValue = GetAttributeValue(normalizeResolution(Resolution), "Display Resolution")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Screen Size",
                AttributeValue = GetAttributeValue(Size, "Screen Size")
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
