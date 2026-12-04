using FluentValidation;
using SIGMO.Core.Application.DTOs.Milking;

namespace SIGMO.Core.Application.Validators;

public sealed class CreateMilkingRequestValidator : AbstractValidator<CreateMilkingRequest>
{
    public CreateMilkingRequestValidator()
    {
        RuleFor(request => request.CowId)
            .NotEmpty().WithMessage("Debe indicar la vaca ordeñada.");

        RuleFor(request => request.Shift)
            .IsInEnum().WithMessage("El turno de ordeño no es válido.");

        RuleFor(request => request.SystemType)
            .IsInEnum().WithMessage("El sistema de ordeño no es válido.");

        RuleFor(request => request.Liters)
            .GreaterThan(0).WithMessage("Los litros de leche deben ser mayores que cero.")
            .LessThanOrEqualTo(200).WithMessage("Los litros registrados exceden el máximo permitido (200 L).");

        RuleFor(request => request.MilkedAt)
            .Must(date => !date.HasValue || date.Value <= DateTime.UtcNow.AddMinutes(5))
            .WithMessage("La fecha de ordeño no puede estar en el futuro.");

        RuleFor(request => request.Notes)
            .MaximumLength(500).WithMessage("Las notas no pueden superar 500 caracteres.");
    }
}
