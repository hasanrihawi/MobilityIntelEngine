using FluentValidation;

namespace com.API.Models
{
    public class AttributeValueForAdd
    {
        public string Name { get; set; }
    }
	public class AttributeValueValidator : AbstractValidator<AttributeValueForAdd>
	{
		public AttributeValueValidator()
		{
			RuleFor(x => x.Name).MinimumLength(6);
		}
	}
}
