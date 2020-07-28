using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess.Model
{
    public class AttributeName : BaseModel
    {
        public string Name { get; set; }

        public List<AttributeValue> AttributeValues { get; set; }

        public override string ToString()
        {
            return this.Name;
        }
    }
}
