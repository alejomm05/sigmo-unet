using SIGMO.Core.Domain.Enums;

namespace SIGMO.Core.Application.DTOs.Milking;

public sealed class CreateMilkingRequest
{
    public Guid CowId { get; init; }

    public MilkingShift Shift { get; init; }

    public MilkingSystemType SystemType { get; init; }

    public decimal Liters { get; init; }

    public DateTime? MilkedAt { get; init; }

    public string? Notes { get; init; }
}
