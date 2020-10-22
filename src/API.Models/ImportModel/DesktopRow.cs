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

        [Name("GEN")]
        public string GEN { get; set; }

        [Name("Screen Size")]
        public string Screen_Size { get; set; }

        [Name("Touch Screen")]
        public string Touch_Screen { get; set; }

        [Name("Graphic")]
        public string Graphic { get; set; }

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
                AttributeValue = GetAttributeValue(normalizeGen(CPU), "CPU")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "GEN",
                AttributeValue = GetAttributeValue(normalizeGen(GEN), "GEN")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Screen",
                AttributeValue = GetAttributeValue(Screen_Size, "Screen Size")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Touch Screen",
                AttributeValue = GetAttributeValue(Touch_Screen, "Touch Screen")
            });

            spec.Add(new API.Models.SpecificationAttributeForAdd()
            {
                AttributeName = "Graphic",
                AttributeValue = GetAttributeValue(Graphic, "Graphic")
            });

            return spec;
        }
    }
}
