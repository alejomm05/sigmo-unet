using SIGMO.Core.Domain.Exceptions;

namespace SIGMO.Core.Domain.Entities;

/// <summary>Movimiento de inventario de un insumo (entrada/salida/ajuste).</summary>
public class SupplyMovement : BaseEntity
{
    public Guid SupplyId { get; private set; }

    public decimal Quantity { get; private set; }

    public string MovementType { get; private set; } = string.Empty;

    public DateTime OccurredAt { get; private set; } = DateTime.UtcNow;

    public string Reason { get; private set; } = string.Empty;

    public Supply? Supply { get; private set; }

    private SupplyMovement()
    {
    }

    public static SupplyMovement Create(
        Guid supplyId,
        decimal quantity,
        string movementType,
        DateTime? occurredAt = null,
        string? reason = null)
    {
        if (supplyId == Guid.Empty)
        {
            throw new DomainException("El insumo del movimiento es obligatorio.");
        }

        if (quantity == 0)
        {
            throw new DomainException("La cantidad del movimiento no puede ser cero.");
        }

        var normalizedType = (movementType ?? string.Empty).Trim();

        if (normalizedType.Length == 0)
        {
            throw new DomainException("El tipo de movimiento es obligatorio.");
        }

        return new SupplyMovement
        {
            SupplyId = supplyId,
            Quantity = quantity,
            MovementType = normalizedType,
            OccurredAt = DateTime.SpecifyKind(occurredAt ?? DateTime.UtcNow, DateTimeKind.Utc),
            Reason = (reason ?? string.Empty).Trim()
        };
    }
}
