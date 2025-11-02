using FluentValidation;
using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Validators;

public class CreateBundleRequestValidator : AbstractValidator<CreateBundleRequest>
{
    public CreateBundleRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Bundle name is required")
            .MaximumLength(255).WithMessage("Bundle name must not exceed 255 characters");

        // BundlePrice is calculated on the backend, so we don't validate it here

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("At least one bundle item is required");

        RuleForEach(x => x.Items)
            .SetValidator(new CreateBundleItemRequestValidator());
    }
}

public class CreateBundleItemRequestValidator : AbstractValidator<CreateBundleItemRequest>
{
    public CreateBundleItemRequestValidator()
    {
        RuleFor(x => x.VariantId)
            .GreaterThan(0).WithMessage("Variant ID must be greater than 0");

        RuleFor(x => x.Qty)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be greater than or equal to 0");
    }
}

