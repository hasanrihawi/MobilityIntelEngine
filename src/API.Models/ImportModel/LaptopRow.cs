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

        [Name("CPU Generation")]
        public string CPU_GEN { get; set; }

        [Name("Screen Size")]
        public string Screen { get; set; }

        [Name("Graphic Memory")]
        public string Graphic { get; set; }

        [Name("Pen")]
        public string Pen { get; set; }

        [Name("Touch Screen")]
        public string Touch_Screen { get; set; }

        [Name("Connection")]
        public string Connection { get; set; }

        [Name("Network Tech")]
        public string NetworkTech { get; set; }

        [Name("Spec")]
        public string Spec { get; set; }

        [Name("Operating System")]
        public string OperatingSystem { get; set; }

        [Name("HDD")]
        public string HDD { get; set; }

        [Name("Memory")]
        public string Memory { get; set; }

        [Name("Color")]
        public string Color { get; set; }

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
                AttributeName = "CPU",
                AttributeValue = GetAttributeValue(CPU, "CPU")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "CPU Generation",
                AttributeValue = GetAttributeValue(CPU_GEN, "CPU Generation")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Screen Size",
                AttributeValue = GetAttributeValue(Screen, "Screen Size")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Graphic Memory",
                AttributeValue = GetAttributeValue(Graphic, "Graphic Memory")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Pen",
                AttributeValue = GetAttributeValue(Pen, "Pen")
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
                AttributeName = "Operating System",
                AttributeValue = GetAttributeValue(OperatingSystem, "Operating System")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "HDD",
                AttributeValue = GetAttributeValue(HDD, "HDD")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Memory",
                AttributeValue = GetAttributeValue(Memory, "Memory")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Color",
                AttributeValue = GetAttributeValue(Color, "Color")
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
