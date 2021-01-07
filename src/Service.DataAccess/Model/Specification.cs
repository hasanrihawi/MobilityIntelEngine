using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Specification : BaseEntity
    {
        public long EditionId { get; set; }
        public Edition Edition { get; set; }
        public string Name { get; set; }
        public double Open { get; set; }
        public double Close { get; set; }
        public double Highest { get; set; }
        public double Lowest { get; set; }
        public double CurrentAverage { get; set; }
        public double Ratio { get; set; }
        public bool IsActive { get; set; } = false;
        public List<Link> Links { get; set; }
        public List<SpecificationAttribute> Attributes { get; set; } = new List<SpecificationAttribute>();

        public void CalcRatio()
        {
            double ratio = ((CurrentAverage - Open) / Open) * 100;
            this.Ratio = double.IsInfinity(ratio) || double.IsNaN(ratio) ? 0 : Math.Round(ratio, 2);
        }

        public static Specification Create(Product product, List<AttributeItem> attributesForAdd_Edition, List<AttributeItem> attributesForAdd_Specification, Edition existEdtion = null)
        {
            var specification = new Specification()
            {
                Name = GetName(product, attributesForAdd_Edition, attributesForAdd_Specification),
                Edition = existEdtion,
            };
            specification.Attributes.AddRange(attributesForAdd_Edition.Select(x => new SpecificationAttribute()
            {
                AttributeName = x.AttributeName,
                AttributeValue = x.AttributeValue,
                IsEditionAttribute = true
            }).ToList());
            specification.Attributes.AddRange(attributesForAdd_Specification.Select(x => new SpecificationAttribute()
            {
                AttributeName = x.AttributeName,
                AttributeValue = x.AttributeValue,
                IsEditionAttribute = false
            }).ToList());
            return specification;
        }

        public static string GetName(Product product, List<AttributeItem> attributesForAdd_Edition, List<AttributeItem> attributesForAdd_Specification)
        {
            return $"{product.Name}: {string.Join(' ', attributesForAdd_Edition.Select(x => x.AttributeValue.Value))} {string.Join(' ', attributesForAdd_Specification.Select(x => x.AttributeValue.Value))}";
        }

        public override string ToString()
        {
            return Name;
        }
    }
    public class AttributeItem
    {
        public AttributeName AttributeName { get; set; }
        public AttributeValue AttributeValue { get; set; }
    }
}
