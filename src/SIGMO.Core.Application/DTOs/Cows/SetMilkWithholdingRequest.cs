namespace SIGMO.Core.Application.DTOs.Cows;

public sealed class SetMilkWithholdingRequest
{
    /// <summary>true para iniciar el retiro sanitario; false para finalizarlo.</summary>
    public bool IsWithheld { get; init; }

    /// <summary>Fecha/hora UTC hasta la que se mantiene el retiro. Por defecto, 7 días.</summary>
    public DateTime? Until { get; init; }
}
