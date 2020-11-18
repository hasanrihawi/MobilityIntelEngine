using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class HeadphoneRow : BaseRow
    {
        [Name("Year"), Optional]
        public string Year { get; set; }

        [Name("Style"), Optional]
        public string Style { get; set; }

        [Name("Headphone Connection")]
        public string Headphone_Connection { get; set; }

        [Name("Bluetooth Ver")]
        public string Bluetooth { get; set; }

        [Name("Charging Case")]
        public string Charging_Case { get; set; }

        [Name("Color")]
        public string Color { get; set; }

        [Name("Grade")]
        public string Grade { get; set; }

        public override string ToString()
        {
            return base.ToString() + $" {Year}-{Charging_Case}-{Color}-{Bluetooth}";
        }

        public override List<SpecificationAttributeForAdd> GenerateAttributes()
        {
            List<SpecificationAttributeForAdd> spec = new List<SpecificationAttributeForAdd>();

            if (!string.IsNullOrEmpty(Year))
                spec.Add(new API.Models.SpecificationAttributeForAdd()
                {
                    AttributeName = "Year",
                    AttributeValue = GetAttributeValue(Year, "Year")
                });

            if (!string.IsNullOrEmpty(Style))
                spec.Add(new API.Models.SpecificationAttributeForAdd()
                {
                    AttributeName = "Style",
                    AttributeValue = GetAttributeValue(Style, "Style")
                });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Headphone Connection",
                AttributeValue = GetAttributeValue(Headphone_Connection, "Headphone Connection")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Bluetooth Ver",
                AttributeValue = GetAttributeValue(Bluetooth, "Bluetooth Ver")
            });


            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Charging Case",
                AttributeValue = GetAttributeValue(Charging_Case, "Charging Case")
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
