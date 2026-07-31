

using ContactManager.Application.DTOs.Auth;
using FluentValidation;

namespace ContactManager.Application.Validators.Auth
{
    public class RefreshTokenValidator : AbstractValidator<RefreshTokenDto>
    {
        public RefreshTokenValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty();
        }
    }
}
