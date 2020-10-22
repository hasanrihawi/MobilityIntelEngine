using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class HeadphoneProductRow : ProductRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Generation")]
        public string Generation { get; set; }

        [Name("Charging Case")]
        public string Charging_Case { get; set; }

        [Name("Bluetooth")]
        public string Bluetooth { get; set; }

        public override string ToString()
        {
            return base.ToString() + $" {Year}-{Charging_Case}-{Generation}-{Bluetooth}";
        }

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
                AttributeName = "GEN",
                AttributeValue = GetAttributeValue(normalizeGen(Generation), "GEN")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Charging Case",
                AttributeValue = GetAttributeValue(Charging_Case, "Charging Case")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Bluetooth",
                AttributeValue = GetAttributeValue(Bluetooth, "Bluetooth")
            });

            return spec;
        }


       
    }
}
