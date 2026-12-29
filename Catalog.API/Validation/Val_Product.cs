using Catalog.API.Models;
using FluentValidation;

namespace Catalog.API.Validation
{
    public class Val_Product : AbstractValidator<Product>
    {
        public Val_Product()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(150).WithMessage("Product name cannot exceed 150 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).WithMessage("Product description cannot exceed 500 characters.")
                .When(x => x.Description != null);

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Product price must be greater than zero.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");

            RuleFor(x => x.CreatedBy)
                .GreaterThan(0).WithMessage("CreatedBy must be a valid user ID.");

            RuleFor(x => x.CreatedAt)
                .NotEmpty().WithMessage("CreatedAt timestamp is required.");

            RuleFor(x => x.UpdatedBy)
                .GreaterThan(0).WithMessage("UpdatedBy must be a valid user ID.")
                .When(x => x.UpdatedBy.HasValue);
        }
    }
}
