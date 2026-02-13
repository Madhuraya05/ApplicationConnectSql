using ApplicationConnectSql.DTOs;
using FluentValidation;

namespace ApplicationConnectSql.Validation
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
    {
        public RegisterRequestValidator() 
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6)
                .Matches("[A-Z]").WithMessage("Password must contain UpperCase")
                .Matches("[a-z]").WithMessage("Password must contain lower case")
                .Matches("[0-9]").WithMessage("Password must contain number");
        }
    }
}
