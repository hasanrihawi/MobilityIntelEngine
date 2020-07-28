using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Product : BaseModel
    {
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public int BrandId { get; set; }

        public Brand Brand { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsActive { get; set; }

        public List<Edition> Editions { get; set; }

        public override string ToString()
        {
            return this.Name;
        }

    }
}
