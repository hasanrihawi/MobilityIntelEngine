using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class CategoryForAdd
    {
        public string Name { get; set; }
    }

	public class CategoryValidator : AbstractValidator<CategoryForAdd>
	{
		public CategoryValidator()
		{
			RuleFor(x => x.Name).MinimumLength(6);
		}
	}

}
