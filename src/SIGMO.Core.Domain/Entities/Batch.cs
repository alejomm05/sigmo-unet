using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Lote o grupo de animales.</summary>
public class Batch : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public int Capacity { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Batch()
    {
    }

    public static Batch Create(string name, string? description = null, int capacity = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del lote es obligatorio.");
        }

        if (capacity < 0)
        {
            throw new DomainException("La capacidad del lote no puede ser negativa.");
        }

        return new Batch
        {
            Name = name.Trim(),
            Description = (description ?? string.Empty).Trim(),
            Capacity = capacity
        };
    }

    public void Update(string name, string? description, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del lote es obligatorio.");
        }

        if (capacity < 0)
        {
            throw new DomainException("La capacidad del lote no puede ser negativa.");
        }

        Name = name.Trim();
        Description = (description ?? string.Empty).Trim();
        Capacity = capacity;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
