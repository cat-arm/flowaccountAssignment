using FluentValidation;
using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Validators;

public class AdjustStockRequestValidator : AbstractValidator<AdjustStockRequest>
{
    public AdjustStockRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Reason is required")
            .MaximumLength(255).WithMessage("Reason must not exceed 255 characters");
    }
}

