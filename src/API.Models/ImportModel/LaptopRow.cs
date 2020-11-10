using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class LaptopRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("CPU")]
        public string CPU { get; set; }

        [Name("CPU GEN")]
        public string CPU_GEN { get; set; }

        [Name("Screen")]
        public string Screen { get; set; }

        [Name("Graphic")]
        public string Graphic { get; set; }

        [Name("Touch Screen")]
        public string Touch_Screen { get; set; }

        [Name("Connection")]
        public string Connection { get; set; }

        [Name("Network")]
        public string Network { get; set; }

        [Name("Spec")]
        public string Spec { get; set; }

        [Name("OS")]
        public string OS { get; set; }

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
                AttributeName = "CPU",
                AttributeValue = GetAttributeValue(CPU, "CPU")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "GEN",
                AttributeValue = GetAttributeValue(CPU_GEN, "GEN")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Screen",
                AttributeValue = GetAttributeValue(Screen, "Screen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Graphic",
                AttributeValue = GetAttributeValue(Graphic, "Graphic")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Touch Screen",
                AttributeValue = GetAttributeValue(Touch_Screen, "Touch Screen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Connection",
                AttributeValue = GetAttributeValue(Connection, "Connection")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Network",
                AttributeValue = GetAttributeValue(Network, "Network")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Spec",
                AttributeValue = GetAttributeValue(Spec, "Spec")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "OS",
                AttributeValue = GetAttributeValue(OS, "OS")
            });

            return spec;
        }
    }
}
