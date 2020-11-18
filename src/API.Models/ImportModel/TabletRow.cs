using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class TabletRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Capacity")]
        public string Capacity { get; set; }

        [Name("Display Size")]
        public string Size { get; set; }

        [Name("Pen")]
        public string Pen { get; set; }

        [Name("Keyboard")]
        public string Keyboard { get; set; }

        [Name("Connection")]
        public string Connection { get; set; }

        [Name("Network Tech")]
        public string NetworkTech { get; set; }

        [Name("Spec")]
        public string Spec { get; set; }

        [Name("Colors")]
        public string Colors { get; set; }

        [Name("Network Status")]
        public string Network_Status { get; set; }

        [Name("Carrier")]
        public string Carrier { get; set; }

        [Name("Grade")]
        public string Grade { get; set; }
        public override List<SpecificationAttributeForAdd> GenerateAttributes()
        {
            List<SpecificationAttributeForAdd> spec = new List<SpecificationAttributeForAdd>();

            if (!string.IsNullOrEmpty(Year))
                spec.Add(new API.Models.SpecificationAttributeForAdd()
                {
                    AttributeName = "Year",
                    AttributeValue = GetAttributeValue(Year, "Year")
                });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Capacity",
                AttributeValue = GetAttributeValue(Capacity, "Capacity")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Display Size",
                AttributeValue = GetAttributeValue(Size, "Display Size")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Pen",
                AttributeValue = GetAttributeValue(Pen, "Pen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Keyboard",
                AttributeValue = GetAttributeValue(Keyboard, "Keyboard")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Connection",
                AttributeValue = GetAttributeValue(Connection, "Connection")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Network Tech",
                AttributeValue = GetAttributeValue(NetworkTech, "Network Tech")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Spec",
                AttributeValue = GetAttributeValue(Spec, "Spec")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Color",
                AttributeValue = GetAttributeValue(Colors, "Color")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Network Status",
                AttributeValue = GetAttributeValue(Network_Status, "Network Status")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Carrier",
                AttributeValue = GetAttributeValue(Carrier, "Carrier")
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
