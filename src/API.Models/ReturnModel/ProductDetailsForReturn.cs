using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class ProductDetailsForReturn
    {
        public List<AttributeNameForReturn> AttributesNames { get; set; }
        public List<ProductDetailsForReturnItem> Specifications { get; set; } = new List<ProductDetailsForReturnItem>();
        
    }

    public class AttributeNameForReturn
    {
        public string AttributeName { get; set; }
        public bool IsEditionAttribute { get; set; }

    }

    public class ProductDetailsForReturnItem
    {
        public Guid ReferenceId { get; set; }
        //public string BrandName { get; set; }
        //public string CategoryName { get; set; }
        public Guid EditionReferenceId { get; set; }
        public string EditionName { get; set; }
        public double EditionAveragePrice { get; set; }
        public Guid SpecificationReferenceId { get; set; }
        public string SpecificationName { get; set; }
        public double SpecificationAveragePrice { get; set; }
        public int LinksCount { get; set; }
        public int SuccessLinksCount { get; set; }
        public List<SpecificationAttributeForReturn> Attributes { get; set; }

    }
}
