using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models.ImportModel
{
    public class DesktopRow : BaseRow
    {
        [Name("Year")]
        public string Year { get; set; }

        [Name("CPU")]
        public string CPU { get; set; }

        [Name("CPU Generation")]
        public string GEN { get; set; }

        [Name("Screen Size")]
        public string Screen_Size { get; set; }

        [Name("Touch Screen")]
        public string Touch_Screen { get; set; }

        [Name("Graphic Memory")]
        public string Graphic { get; set; }

        [Name("Operating System")]
        public string OperatingSystem { get; set; }

        [Name("Pen")]
        public string Pen { get; set; }

        [Name("HDD")]
        public string HDD { get; set; }

        [Name("Memory")]
        public string Memory { get; set; }

        [Name("Grade")]
        public string Grade { get; set; }
        public override string ToString()
        {
            return base.ToString() + $" {Year}-{CPU}-{GEN}-{Screen_Size}-{Graphic}";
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
                AttributeName = "CPU",
                AttributeValue = GetAttributeValue(CPU, "CPU")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "CPU Generation",
                AttributeValue = GetAttributeValue(normalizeGen(GEN), "CPU Generation")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Screen Size",
                AttributeValue = GetAttributeValue(Screen_Size, "Screen Size")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Touch Screen",
                AttributeValue = GetAttributeValue(Touch_Screen, "Touch Screen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Graphic Memory",
                AttributeValue = GetAttributeValue(Graphic, "Graphic Memory")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Operating System",
                AttributeValue = GetAttributeValue(OperatingSystem, "Operating System")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Pen",
                AttributeValue = GetAttributeValue(Pen, "Pen")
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
                AttributeName = "Grade",
                AttributeValue = GetAttributeValue(Grade, "Grade")
            });

            return spec;
        }
    }
}
