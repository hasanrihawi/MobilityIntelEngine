using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class Category : BaseModel
    {
        public string Name { get; set; }

        public override string ToString()
        {
            return this.Name;
        }
    }
}
