using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.DTOs.Milking;

public sealed record MilkingRecordDto(
    Guid Id,
    Guid FarmId,
    Guid CowId,
    string EarTag,
    string Shift,
    string SystemType,
    decimal Liters,
    DateTime MilkedAt,
    string? Notes,
    DateTime CreatedAt)
{
    public static MilkingRecordDto FromEntity(MilkingRecord record, string? earTag = null) => new(
        record.Id,
        record.FarmId,
        record.CowId,
        earTag ?? record.Cow?.EarTag ?? string.Empty,
        record.Shift.ToString(),
        record.SystemType.ToString(),
        record.Liters,
        record.MilkedAt,
        record.Notes,
        record.CreatedAt);
}
