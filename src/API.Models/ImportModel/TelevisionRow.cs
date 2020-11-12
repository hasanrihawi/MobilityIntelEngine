using System;
using System.Collections.Generic;
using CsvHelper.Configuration.Attributes;

namespace com.API.Models.ImportModel
{
    public class TelevisionRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Design")]
        public string Design { get; set; }

        [Name("Smart")]
        public string Smart { get; set; }

        [Name("Technology")]
        public string Technology { get; set; }

        [Name("Resolution")]
        public string Resolution { get; set; }

        [Name("Size")]
        public string Size { get; set; }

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
                AttributeName = "TVDesign",
                AttributeValue = GetAttributeValue(Design, "TVDesign")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Smart",
                AttributeValue = GetAttributeValue(Smart, "Smart")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "TVTechnology",
                AttributeValue = GetAttributeValue(Technology, "TVTechnology")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Resolution",
                AttributeValue = GetAttributeValue(normalizeResolution(Resolution), "Resolution")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "TVSize",
                AttributeValue = GetAttributeValue(Size, "TVSize")
            });

            return spec;
        }
    }
}
