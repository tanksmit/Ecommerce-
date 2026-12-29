using FluentValidation;
using Identity.API.Models;

namespace Identity.API.Validation
{
    public class Val_User : AbstractValidator<User>
    {
        public Val_User()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.")
                .MaximumLength(150).WithMessage("Email cannot exceed 150 characters.");

            RuleFor(x => x.Mobile)
                .NotEmpty().WithMessage("Mobile number is required.")
                .MaximumLength(20).WithMessage("Mobile number cannot exceed 20 characters.")
                .Matches(@"^\+?[0-9\-\s]{7,20}$").WithMessage("Mobile number format is invalid.");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Password hash is required.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required.")
                .MaximumLength(20).WithMessage("Role cannot exceed 20 characters.")
                .Must(r => r == "Admin" || r == "Customer")
                .WithMessage("Role must be either 'Admin' or 'Customer'.");

            RuleFor(x => x.CreatedAt)
                .NotEmpty().WithMessage("CreatedAt timestamp is required.");
        }
    }
}
