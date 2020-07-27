using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Category : BaseModel
    {
        [Required]
        public string Name { get; set; }

        public List<CategoryAttribute> CategoryAttributes { get; set; }
        public override string ToString()
        {
            return this.Name;
        }
    }
}
