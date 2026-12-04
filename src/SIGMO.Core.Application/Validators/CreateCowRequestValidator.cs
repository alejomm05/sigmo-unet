using FluentValidation;
using SIGMO.Core.Application.DTOs.Cows;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Validators;

public sealed class CreateCowRequestValidator : AbstractValidator<CreateCowRequest>
{
    public CreateCowRequestValidator()
    {
        RuleFor(request => request.EarTag)
            .NotEmpty().WithMessage("El arete de la vaca es obligatorio.")
            .MaximumLength(Cow.MaxEarTagLength)
            .WithMessage($"El arete no puede superar {Cow.MaxEarTagLength} caracteres.");

        RuleFor(request => request.Name)
            .NotEmpty().WithMessage("El nombre de la vaca es obligatorio.")
            .MaximumLength(Cow.MaxNameLength)
            .WithMessage($"El nombre no puede superar {Cow.MaxNameLength} caracteres.");

        RuleFor(request => request.BirthDate)
            .Must(date => !date.HasValue || date.Value.Date <= DateTime.UtcNow.Date)
            .WithMessage("La fecha de nacimiento no puede estar en el futuro.");
    }
}
