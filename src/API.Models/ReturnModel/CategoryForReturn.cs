using System.Collections.Generic;

namespace com.API.Models
{
    public class CategoryForReturn
    {
        public string ReferenceId { get; set; }
        public string Name { get; set; }
        public List<CategoryAttributeForReturn> Attributes { get; set; }

    }
}