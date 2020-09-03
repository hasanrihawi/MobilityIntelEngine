using FluentValidation;

namespace com.API.Models
{
    public class CommandForExecute
    {
        public string Code { get; set; }
        public string CommandText { get; set; }
    }

    public class CommandForExecuteValidator : AbstractValidator<CommandForExecute>
    {
        public CommandForExecuteValidator()
        {
            RuleFor(x => x.CommandText).MinimumLength(6);
        }
    }


}
