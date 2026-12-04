namespace SIGMO.Core.Domain.Entities;

/// <summary>
/// Base de todas las entidades del dominio. Aporta identidad, tenant, auditoría y soft delete.
/// </summary>
public abstract class BaseEntity : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Finca propietaria del registro (aislamiento multi-tenant).</summary>
    public Guid FarmId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }
}
