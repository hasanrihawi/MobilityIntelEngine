using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class TVBoxProductRow : ProductRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Generation")]
        public string Generation { get; set; }

        [Name("Capacity")]
        public string Capacity { get; set; }

        [Name("Resolution")]
        public string Resolution { get; set; }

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
                AttributeName = "Gen",
                AttributeValue = GetAttributeValue(normalizeGen(Generation), "Gen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Storage",
                AttributeValue = GetAttributeValue(Capacity, "Capacity")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Resolution",
                AttributeValue = GetAttributeValue(Resolution, "Resolution")
            });

            return spec;
        }
    }
}
