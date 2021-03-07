using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class InitialUserProfileForUpdate
    {
        public string FullName { get; set; }
        public string BusinessName { get; set; }
        public string PhoneNumber { get; set; }
    }

    public class InitialUserProfileForUpdateValidator : AbstractValidator<InitialUserProfileForUpdate>
    {
        public InitialUserProfileForUpdateValidator()
        {
            RuleFor(x => x.FullName).MinimumLength(3);
            RuleFor(x => x.BusinessName).MinimumLength(3);
            RuleFor(x => x.PhoneNumber).MinimumLength(3);
        }
    }
}
