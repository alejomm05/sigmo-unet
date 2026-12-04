using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.DTOs.Supplies;

public sealed record SupplyDto(
    Guid Id,
    Guid FarmId,
    string Name,
    string Unit,
    decimal CurrentStock,
    decimal MinimumStock,
    decimal UnitCost,
    bool IsLowStock,
    bool IsActive)
{
    public static SupplyDto FromEntity(Supply supply) => new(
        supply.Id,
        supply.FarmId,
        supply.Name,
        supply.Unit,
        supply.CurrentStock,
        supply.MinimumStock,
        supply.UnitCost,
        supply.IsLowStock,
        supply.IsActive);
}
