using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.DTOs.Farms;

public sealed record FarmDto(
    Guid Id,
    string Name,
    string Location,
    string OwnerName,
    decimal AreaHectares,
    bool IsActive)
{
    public static FarmDto FromEntity(Farm farm) => new(
        farm.Id,
        farm.Name,
        farm.Location,
        farm.OwnerName,
        farm.AreaHectares,
        farm.IsActive);
}
