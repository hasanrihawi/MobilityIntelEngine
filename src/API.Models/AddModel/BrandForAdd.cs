using FluentValidation;

namespace com.API.Models
{
    public class BrandForAdd
    {
        public string Name { get; set; }
    }
	public class BrandValidator : AbstractValidator<BrandForAdd>
	{
		public BrandValidator()
		{
			RuleFor(x => x.Name).MinimumLength(6);
		}
	}
}
