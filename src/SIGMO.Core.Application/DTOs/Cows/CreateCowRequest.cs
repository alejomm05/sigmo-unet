namespace SIGMO.Core.Application.DTOs.Cows;

public sealed class CreateCowRequest
{
    /// <summary>Arete o identificación única de la vaca dentro de la finca.</summary>
    public string EarTag { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public DateTime? BirthDate { get; init; }

    public Guid? BatchId { get; init; }

    public Guid? PaddockId { get; init; }
}
