using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Insumo o medicamento con control de inventario.</summary>
public class Supply : BaseEntity
{
    public string Name { get; private set; } = string.Empty;

    public string Unit { get; private set; } = string.Empty;

    public decimal CurrentStock { get; private set; }

    public decimal MinimumStock { get; private set; }

    public decimal UnitCost { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool IsLowStock => CurrentStock <= MinimumStock;

    private Supply()
    {
    }

    public static Supply Create(
        string name,
        string unit,
        decimal currentStock,
        decimal minimumStock = 0,
        decimal unitCost = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del insumo es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(unit))
        {
            throw new DomainException("La unidad del insumo es obligatoria.");
        }

        if (currentStock < 0)
        {
            throw new DomainException("El stock inicial no puede ser negativo.");
        }

        if (minimumStock < 0)
        {
            throw new DomainException("El stock mínimo no puede ser negativo.");
        }

        if (unitCost < 0)
        {
            throw new DomainException("El costo unitario no puede ser negativo.");
        }

        return new Supply
        {
            Name = name.Trim(),
            Unit = unit.Trim(),
            CurrentStock = currentStock,
            MinimumStock = minimumStock,
            UnitCost = unitCost
        };
    }

    /// <summary>Descuenta stock validando disponibilidad.</summary>
    /// <exception cref="InsufficientStockException">La cantidad solicitada supera el stock actual.</exception>
    public void Consume(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("La cantidad a consumir debe ser mayor que cero.");
        }

        if (quantity > CurrentStock)
        {
            throw new InsufficientStockException(Name, quantity, CurrentStock);
        }

        CurrentStock -= quantity;
    }

    public void Restock(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("La cantidad a reabastecer debe ser mayor que cero.");
        }

        CurrentStock += quantity;
    }

    public void Update(string name, string unit, decimal minimumStock, decimal unitCost)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("El nombre del insumo es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(unit))
        {
            throw new DomainException("La unidad del insumo es obligatoria.");
        }

        if (minimumStock < 0 || unitCost < 0)
        {
            throw new DomainException("El stock mínimo y el costo unitario no pueden ser negativos.");
        }

        Name = name.Trim();
        Unit = unit.Trim();
        MinimumStock = minimumStock;
        UnitCost = unitCost;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;
}
