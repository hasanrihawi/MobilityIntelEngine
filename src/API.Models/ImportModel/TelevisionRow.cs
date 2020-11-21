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

        [Name("Remote Control")]
        public string RemoteControl { get; set; }

        [Name("Display Technology")]
        public string Technology { get; set; }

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
                AttributeName = "Smart",
                AttributeValue = GetAttributeValue(Smart, "Smart")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Remote Control",
                AttributeValue = GetAttributeValue(RemoteControl, "Remote Control")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Display Technology",
                AttributeValue = GetAttributeValue(Technology, "Display Technology")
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
