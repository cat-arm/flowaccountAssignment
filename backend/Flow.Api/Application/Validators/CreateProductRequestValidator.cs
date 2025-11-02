using FluentValidation;
using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Validators;

public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required")
            .MaximumLength(255).WithMessage("Product name must not exceed 255 characters");

        RuleForEach(x => x.VariantOptions)
            .SetValidator(new CreateVariantOptionRequestValidator());

        RuleForEach(x => x.Variants)
            .SetValidator(new CreateProductVariantRequestValidator());
    }
}

public class CreateVariantOptionRequestValidator : AbstractValidator<CreateVariantOptionRequest>
{
    public CreateVariantOptionRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Option name is required")
            .MaximumLength(100).WithMessage("Option name must not exceed 100 characters");

        RuleFor(x => x.Values)
            .NotEmpty().WithMessage("At least one option value is required");

        RuleForEach(x => x.Values)
            .NotEmpty().WithMessage("Option value cannot be empty")
            .MaximumLength(100).WithMessage("Option value must not exceed 100 characters");
    }
}

public class CreateProductVariantRequestValidator : AbstractValidator<CreateProductVariantRequest>
{
    public CreateProductVariantRequestValidator()
    {
        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU is required")
            .MaximumLength(100).WithMessage("SKU must not exceed 100 characters");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0");

        RuleFor(x => x.StockQty)
            .GreaterThanOrEqualTo(0).WithMessage("Stock quantity must be greater than or equal to 0");
    }
}

