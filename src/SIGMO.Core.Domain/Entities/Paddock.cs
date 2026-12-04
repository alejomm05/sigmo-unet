using SIGMO.Core.Domain.Enums;
using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Potrero donde pastan los animales.</summary>
public class Paddock : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public decimal AreaHectares { get; private set; }

    public string GrassType { get; private set; } = string.Empty;

    public PaddockStatus Status { get; private set; } = PaddockStatus.Available;

    public int Capacity { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Paddock()
    {
    }

    public static Paddock Create(
        string name,
        decimal areaHectares,
        string? grassType = null,
        int capacity = 0,
        PaddockStatus status = PaddockStatus.Available)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del potrero es obligatorio.");
        }

        if (areaHectares < 0)
        {
            throw new DomainException("El área del potrero no puede ser negativa.");
        }

        if (capacity < 0)
        {
            throw new DomainException("La capacidad del potrero no puede ser negativa.");
        }

        return new Paddock
        {
            Name = name.Trim(),
            AreaHectares = areaHectares,
            GrassType = (grassType ?? string.Empty).Trim(),
            Capacity = capacity,
            Status = status
        };
    }

    public void Update(string name, decimal areaHectares, string? grassType, int capacity, PaddockStatus status)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del potrero es obligatorio.");
        }

        if (areaHectares < 0)
        {
            throw new DomainException("El área del potrero no puede ser negativa.");
        }

        Name = name.Trim();
        AreaHectares = areaHectares;
        GrassType = (grassType ?? string.Empty).Trim();
        Capacity = capacity;
        Status = status;
    }

    public void ChangeStatus(PaddockStatus status) => Status = status;

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
