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

        [Name("Size")]
        public string Size { get; set; }

        [Name("Connection")]
        public string Connection { get; set; }

        [Name("GPS")]
        public string GPS { get; set; }

        [Name("Spec")]
        public string Spec { get; set; }

        public override string ToString()
        {
            return base.ToString() + $" {Year}-{Capacity}-{Connection}-{Size}-{GPS}-{Spec}";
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
                AttributeName = "Size",
                AttributeValue = GetAttributeValue(Size, "Size")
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

            return spec;
        }

    }
}
