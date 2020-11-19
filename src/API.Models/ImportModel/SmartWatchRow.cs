using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class SmartWatchRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Capacity"), Optional]
        public string Capacity { get; set; }

        [Name("Display Size")]
        public string Size { get; set; }

        [Name("Connection")]
        public string Connection { get; set; }

        [Name("Bluetooth Ver")]
        public string Bluetooth { get; set; }

        [Name("GPS")]
        public string GPS { get; set; }

        [Name("Spec")]
        public string Spec { get; set; }

        [Name("Color")]
        public string Color { get; set; }

        [Name("Grade")]
        public string Grade { get; set; }
        public override string ToString()
        {
            return base.ToString() + $" {Year}-{Capacity}-{Bluetooth}-{Size}-{GPS}-{Spec}";
        }

        public override List<SpecificationAttributeForAdd> GenerateAttributes()
        {
            List<SpecificationAttributeForAdd> spec = new List<SpecificationAttributeForAdd>();

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Year",
                AttributeValue = GetAttributeValue(Year, "Year")
            });

            if (!string.IsNullOrEmpty(Capacity))
                spec.Add(new API.Models.SpecificationAttributeForAdd()
                {
                    AttributeName = "Capacity",
                    AttributeValue = GetAttributeValue(Capacity.Replace(" ", ""), "Capacity")
                });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Display Size",
                AttributeValue = GetAttributeValue(Size, "Display Size")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Bluetooth Ver",
                AttributeValue = GetAttributeValue(Bluetooth, "Bluetooth Ver")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Connection",
                AttributeValue = GetAttributeValue(Connection, "Connection")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "GPS",
                AttributeValue = GetAttributeValue(GPS, "GPS")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Spec",
                AttributeValue = GetAttributeValue(Spec, "Spec")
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
