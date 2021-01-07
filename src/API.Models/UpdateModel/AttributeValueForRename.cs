using FluentValidation;

namespace com.API.Models
{
    public class AttributeValueForRename
    {
        public string Value { get; set; }

        //public int Sort { get; set; }
    }

	public class AttributeValueRenameValidator : AbstractValidator<AttributeValueForRename>
	{
		public AttributeValueRenameValidator()
		{
			RuleFor(x => x.Value).MinimumLength(6);
		}
	}
}
