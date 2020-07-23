using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Product : BaseModel
    {
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int BrandId { get; set; }
        public Brand Brand { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return this.Name;
        }

    }
}
