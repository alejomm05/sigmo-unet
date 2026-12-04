using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Finca ganadera. Es la raíz del aislamiento multi-tenant.</summary>
public class Farm : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Location { get; private set; } = string.Empty;

    public string OwnerName { get; private set; } = string.Empty;

    public decimal AreaHectares { get; private set; }

    public bool IsActive { get; private set; } = true;

    private Farm()
    {
    }

    public static Farm Create(string name, string location, string ownerName, decimal areaHectares)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre de la finca es obligatorio.");
        }

        if (areaHectares < 0)
        {
            throw new DomainException("El área de la finca no puede ser negativa.");
        }

        return new Farm
        {
            Name = name.Trim(),
            Location = (location ?? string.Empty).Trim(),
            OwnerName = (ownerName ?? string.Empty).Trim(),
            AreaHectares = areaHectares
        };
    }

    public void Update(string name, string location, string ownerName, decimal areaHectares)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre de la finca es obligatorio.");
        }

        if (areaHectares < 0)
        {
            throw new DomainException("El área de la finca no puede ser negativa.");
        }

        Name = name.Trim();
        Location = (location ?? string.Empty).Trim();
        OwnerName = (ownerName ?? string.Empty).Trim();
        AreaHectares = areaHectares;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
