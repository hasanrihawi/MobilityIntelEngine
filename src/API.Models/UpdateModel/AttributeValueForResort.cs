using FluentValidation;
using System;

namespace com.API.Models
{
    public class AttributeValueForResort
    {
        public Guid ReferenceId { get; set; }
        public int Sort { get; set; }
    }
}
