using FluentValidation;
using Order.API.Models;

namespace Order.API.Validation
{
    public class Val_OrderDetail : AbstractValidator<OrderDetail>
    {
        public Val_OrderDetail()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("OrderId must be a valid order ID.");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("ProductId must be a valid product ID.");

            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(150).WithMessage("Product name cannot exceed 150 characters.");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Unit price must be greater than zero.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than zero.");
        }
    }
}
