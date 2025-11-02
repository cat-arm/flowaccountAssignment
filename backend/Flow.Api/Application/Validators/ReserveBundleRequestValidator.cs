using FluentValidation;
using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Validators;

public class ReserveBundleRequestValidator : AbstractValidator<ReserveBundleRequest>
{
    public ReserveBundleRequestValidator()
    {
        RuleFor(x => x.Qty)
            .GreaterThan(0).WithMessage("Quantity must be greater than 0");
    }
}

