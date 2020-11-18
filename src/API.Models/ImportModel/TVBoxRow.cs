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

        [Name("Resolution")]
        public string Resolution { get; set; }

        [Name("CPU")]
        public string CPU { get; set; }

        [Name("Bluetooth")]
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
                AttributeName = "Resolution",
                AttributeValue = GetAttributeValue(Resolution, "Resolution")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "CPU",
                AttributeValue = GetAttributeValue(CPU, "CPU")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Bluetooth",
                AttributeValue = GetAttributeValue(Bluetooth, "Bluetooth")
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
