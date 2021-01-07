using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Edition : BaseEntity, IBaseAudit
    {
        public Product Product { get; set; }

        public long ProductId { get; set; }

        public string Name { get; set; }

        public double Open { get; set; }

        public double Close { get; set; }

        public double Highest { get; set; }

        public double Lowest { get; set; }

        public double CurrentAverage { get; set; }

        public double Ratio { get; set; }

        public long CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public bool IsActive { get; set; } = false;

        [NotMapped]
        public bool IsExistInWatchList { get; set; }

        public List<EditionAttribute> Attributes { get; set; }

        public List<Specification> Specifications { get; set; }

        public static Edition Create(Product product, List<AttributeItem> attributesForAdd_Edition, List<AttributeItem> attributesForAdd_Specification)
        {
            var newEdtion = new Edition()
            {
                Product = product,
                Attributes = attributesForAdd_Edition.Select(x => new EditionAttribute()
                {
                    AttributeName = x.AttributeName,
                    AttributeValue = x.AttributeValue,
                }).ToList(),
                Name = GetName(product, attributesForAdd_Edition),
                Specifications = new List<Specification>()
                    {
                        Specification.Create(product, attributesForAdd_Edition, attributesForAdd_Specification)
                    }
            };
            return newEdtion;
        }

        public static string GetName(Product product, List<AttributeItem> attributesForAdd_Edition)
        {
            return $"{product.Name}: {string.Join(' ', attributesForAdd_Edition.Select(x => x.AttributeValue.Value))}";
        }

        public void CalcRatio()
        {
            double ratio = ((CurrentAverage - Open) / Open) * 100;
            this.Ratio = double.IsInfinity(ratio) || double.IsNaN(ratio) ? 0 : Math.Round(ratio, 2);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
