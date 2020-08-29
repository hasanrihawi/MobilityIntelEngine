using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.API.Models
{
    public class UserForAdd
    {
        public string Code { get; set; }
        public string ExternalReferenceId { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
    }

    public class UserValidator : AbstractValidator<UserForAdd>
    {
        public UserValidator()
        {
            RuleFor(x => x.ExternalReferenceId).MinimumLength(6);
            RuleFor(x => x.FullName).MinimumLength(6);
            RuleFor(x => x.UserName).MinimumLength(6);
            RuleFor(x => x.Email).EmailAddress();
        }
    }
}
