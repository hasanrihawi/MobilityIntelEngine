using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class PhoneRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("Capacity")]
        public string Capacity { get; set; }

        [Name("Connection")]
        public string Connection { get; set; }

        [Name("Network Tech")]
        public string NetworkTech { get; set; }

        [Name("Spec")]
        public string Spec { get; set; }

        [Name("Pen")]
        public string Pen { get; set; }

        public override string ToString()
        {
            return base.ToString() + $" {Year}-{Capacity}-{Connection}-{NetworkTech}-{Spec}-{Pen}";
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

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Capacity",
                AttributeValue = GetAttributeValue(Capacity, "Capacity")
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
                AttributeName = "Pen",
                AttributeValue = GetAttributeValue(Pen, "Pen")
            });

            return spec;
        }

    }
}
