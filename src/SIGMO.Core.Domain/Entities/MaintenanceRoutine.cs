using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Rutina de mantenimiento preventivo de equipos del ordeño.</summary>
public class MaintenanceRoutine : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int FrequencyDays { get; private set; }

    public DateTime? LastPerformedAt { get; private set; }

    public DateTime? NextDueAt { get; private set; }

    public bool IsActive { get; private set; } = true;

    private MaintenanceRoutine()
    {
    }

    public static MaintenanceRoutine Create(
        string name,
        string? description,
        int frequencyDays,
        DateTime? lastPerformedAt = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre de la rutina es obligatorio.");
        }

        if (frequencyDays <= 0)
        {
            throw new DomainException("La frecuencia de mantenimiento debe ser mayor que cero días.");
        }

        var routine = new MaintenanceRoutine
        {
            Name = name.Trim(),
            Description = (description ?? string.Empty).Trim(),
            FrequencyDays = frequencyDays
        };

        if (lastPerformedAt.HasValue)
        {
            routine.MarkAsPerformed(lastPerformedAt.Value);
        }
        else
        {
            routine.NextDueAt = DateTime.UtcNow.AddDays(frequencyDays);
        }

        return routine;
    }

    public void MarkAsPerformed(DateTime performedAt)
    {
        if (performedAt > DateTime.UtcNow.AddMinutes(5))
        {
            throw new DomainException("La fecha de mantenimiento no puede estar en el futuro.");
        }

        LastPerformedAt = performedAt;
        NextDueAt = performedAt.AddDays(FrequencyDays);
    }

    public void Update(string name, string? description, int frequencyDays)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre de la rutina es obligatorio.");
        }

        if (frequencyDays <= 0)
        {
            throw new DomainException("La frecuencia de mantenimiento debe ser mayor que cero días.");
        }

        Name = name.Trim();
        Description = (description ?? string.Empty).Trim();
        FrequencyDays = frequencyDays;

        if (LastPerformedAt.HasValue)
        {
            NextDueAt = LastPerformedAt.Value.AddDays(frequencyDays);
        }
        else
        {
            NextDueAt = DateTime.UtcNow.AddDays(frequencyDays);
        }
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
