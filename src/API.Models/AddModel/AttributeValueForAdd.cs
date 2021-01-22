using FluentValidation;

namespace com.API.Models
{
    public class AttributeValueForAdd
    {
        public string Value { get; set; }

        public int? Sort { get; set; }
    }

    public class AttributeValueValidator : AbstractValidator<AttributeValueForAdd>
    {
        public AttributeValueValidator()
        {
            RuleFor(x => x.Value).MinimumLength(6);
        }
    }
}
