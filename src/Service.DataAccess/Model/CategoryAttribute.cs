using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class CategoryAttribute : BaseEntity
    {
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public int AttributeNameId { get; set; }

        public AttributeName AttributeName { get; set; }

        public bool IsEditionAttribute { get; set; }
    }
}
