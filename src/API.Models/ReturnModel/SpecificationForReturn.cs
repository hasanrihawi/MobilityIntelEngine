using System.Collections.Generic;

namespace com.API.Models
{
    public class SpecificationForReturn
    {
        public string ProductReferenceId { get; set; }
        public string Name { get; set; }
        public List<SpecificationAttributeForAdd> Attributes { get; set; }
    }
}
