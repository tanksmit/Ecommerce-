using FluentValidation;
using Identity.API.Models;

namespace Identity.API.Validation
{
    public class Val_RefreshToken : AbstractValidator<RefreshToken>
    {
        public Val_RefreshToken()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be a valid user ID.");

            RuleFor(x => x.Token)
                .NotEmpty().WithMessage("Refresh token is required.")
                .MaximumLength(256).WithMessage("Refresh token cannot exceed 256 characters.");

            RuleFor(x => x.ExpiresAt)
                .NotEmpty().WithMessage("Expiration timestamp is required.");
        }
    }
}
