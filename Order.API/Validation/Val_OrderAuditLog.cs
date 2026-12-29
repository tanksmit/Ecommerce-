using FluentValidation;
using Order.API.Models;

namespace Order.API.Validation
{
    public class Val_OrderAuditLog : AbstractValidator<OrderAuditLog>
    {
        public Val_OrderAuditLog()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("OrderId must be a valid order ID.");

            RuleFor(x => x.EventName)
                .NotEmpty().WithMessage("Event name is required.")
                .MaximumLength(100).WithMessage("Event name cannot exceed 100 characters.");

            RuleFor(x => x.Details)
                .NotEmpty().WithMessage("Details are required.")
                .MaximumLength(500).WithMessage("Details cannot exceed 500 characters.");

            RuleFor(x => x.LoggedAt)
                .NotEmpty().WithMessage("LoggedAt timestamp is required.");
        }
    }
}
