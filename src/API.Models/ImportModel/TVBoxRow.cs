using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class TVBoxRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Storage")]
        public string Storage { get; set; }

        [Name("Display Resolution")]
        public string Resolution { get; set; }

        [Name("CPU")]
        public string CPU { get; set; }

        [Name("Bluetooth Ver")]
        public string Bluetooth { get; set; }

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
                AttributeName = "Storage",
                AttributeValue = GetAttributeValue(Storage, "Storage")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Display Resolution",
                AttributeValue = GetAttributeValue(Resolution, "Display Resolution")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "CPU",
                AttributeValue = GetAttributeValue(CPU, "CPU")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Bluetooth Ver",
                AttributeValue = GetAttributeValue(Bluetooth, "Bluetooth Ver")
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
