using SIGMO.Core.Domain.Enums;
using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Registro de un ordeño individual.</summary>
public class MilkingRecord : BaseEntity
{
    public Guid CowId { get; private set; }

    public Guid? BatchId { get; private set; }

    public MilkingShift Shift { get; private set; }

    public MilkingSystemType SystemType { get; private set; }

    public decimal Liters { get; private set; }

    public DateTime MilkedAt { get; private set; } = DateTime.UtcNow;

    /// <summary>Fecha local del ordeño (se usa para evitar duplicar turnos por día).</summary>
    public DateOnly MilkingDate { get; private set; }

    public string? Notes { get; private set; }

    public Cow? Cow { get; private set; }

    public Batch? Batch { get; private set; }

    private MilkingRecord()
    {
    }

    /// <summary>
    /// Registra un ordeño aplicando las reglas sanitarias del dominio.
    /// </summary>
    /// <exception cref="SanitaryWithholdException">
    /// La vaca está en periodo de retiro por antibióticos.
    /// </exception>
    public static MilkingRecord Register(
        Cow cow,
        MilkingShift shift,
        MilkingSystemType systemType,
        decimal liters,
        DateTime? milkedAt = null,
        string? notes = null)
    {
        ArgumentNullException.ThrowIfNull(cow);

        if (cow.IsMilkWithheld)
        {
            throw new SanitaryWithholdException(cow.EarTag);
        }

        if (!cow.IsActive)
        {
            throw new DomainException($"La vaca con arete '{cow.EarTag}' está inactiva.");
        }

        if (liters <= 0)
        {
            throw new DomainException("Los litros de leche deben ser mayores que cero.");
        }

        if (liters > 200)
        {
            throw new DomainException("Los litros de leche registrados exceden el máximo permitido (200 L).");
        }

        var effectiveDate = milkedAt ?? DateTime.UtcNow;

        if (effectiveDate > DateTime.UtcNow.AddMinutes(5))
        {
            throw new DomainException("La fecha de ordeño no puede estar en el futuro.");
        }

        return new MilkingRecord
        {
            FarmId = cow.FarmId,
            CowId = cow.Id,
            BatchId = cow.BatchId,
            Shift = shift,
            SystemType = systemType,
            Liters = liters,
            MilkedAt = effectiveDate,
            MilkingDate = DateOnly.FromDateTime(effectiveDate),
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
        };
    }
}
