using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.DTOs.Cows;

public sealed record CowDto(
    Guid Id,
    Guid FarmId,
    string EarTag,
    string Name,
    DateTime? BirthDate,
    Guid? BatchId,
    Guid? PaddockId,
    bool IsMilkWithheld,
    DateTime? WithholdingUntil,
    bool IsActive)
{
    public static CowDto FromEntity(Cow cow) => new(
        cow.Id,
        cow.FarmId,
        cow.EarTag,
        cow.Name,
        cow.BirthDate,
        cow.BatchId,
        cow.PaddockId,
        cow.IsMilkWithheld,
        cow.WithholdingUntil,
        cow.IsActive);
}
