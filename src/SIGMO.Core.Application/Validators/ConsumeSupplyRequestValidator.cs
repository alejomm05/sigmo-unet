using FluentValidation;
using SIGMO.Core.Application.DTOs.Supplies;

namespace SIGMO.Core.Application.Validators;

public sealed class ConsumeSupplyRequestValidator : AbstractValidator<ConsumeSupplyRequest>
{
    public ConsumeSupplyRequestValidator()
    {
        RuleFor(request => request.Quantity)
            .GreaterThan(0).WithMessage("La cantidad a consumir debe ser mayor que cero.");
    }
}
