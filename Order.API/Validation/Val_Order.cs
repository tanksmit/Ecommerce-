using FluentValidation;

namespace Order.API.Validation
{
    public class Val_Order : AbstractValidator<Models.Order>
    {
        public Val_Order()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be a valid user ID.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("Total amount must be greater than zero.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Order status is required.")
                .MaximumLength(20).WithMessage("Order status cannot exceed 20 characters.")
                .Must(s => s == "Pending" || s == "Confirmed" || s == "Cancelled")
                .WithMessage("Order status must be 'Pending', 'Confirmed', or 'Cancelled'.");

            RuleFor(x => x.InvoiceUrl)
                .MaximumLength(250).WithMessage("Invoice URL cannot exceed 250 characters.")
                .When(x => !string.IsNullOrEmpty(x.InvoiceUrl));

            RuleFor(x => x.CreatedAt)
                .NotEmpty().WithMessage("CreatedAt timestamp is required.");
        }
    }
}
