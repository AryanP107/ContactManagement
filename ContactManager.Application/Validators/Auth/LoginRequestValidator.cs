using ContactManager.Application.DTOs.Auth;
using FluentValidation;

namespace ContactManager.Application.Validators.Auth
{
    public class LoginRequestValidator : AbstractValidator<LoginRequestDto>     
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress();

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
