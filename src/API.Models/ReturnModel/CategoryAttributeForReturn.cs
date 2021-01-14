using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class CategoryAttributeForReturn
    {
        public string Name { get; set; }

        public string[] Values { get; set; }

        public bool IsEditionAttribute { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
