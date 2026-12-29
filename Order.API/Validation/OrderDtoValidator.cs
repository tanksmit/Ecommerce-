using FluentValidation;
using Order.API.DTOs;

namespace Order.API.Validators;

public class OrderDtoValidator : AbstractValidator<OrderDto>
{
    public OrderDtoValidator()
    {
        RuleFor(o => o.UserId)
            .GreaterThan(0).WithMessage("A valid UserId is required.");

        RuleFor(o => o.OrderDetails)
            .NotEmpty().WithMessage("An order must contain at least one line item.");

        RuleForEach(o => o.OrderDetails).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId)
                .GreaterThan(0).WithMessage("ProductId must be greater than zero.");

            item.RuleFor(i => i.Quantity)
                .InclusiveBetween(1, 100).WithMessage("Quantity must be between 1 and 100.");
        });
    }
}