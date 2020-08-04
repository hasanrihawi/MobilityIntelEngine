using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Product : BaseEntity, IBaseAudit
    {
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public int BrandId { get; set; }

        public Brand Brand { get; set; }

        [Index(IsUnique = true)]
        [Required]
        public string Name { get; set; }

        public bool IsActive { get; set; }

        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }

        public List<Edition> Editions { get; set; }


        public override string ToString()
        {
            return this.Name;
        }

    }
}
