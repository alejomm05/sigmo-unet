using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Interfaces;

/// <summary>
/// Repositorio genérico para entidades multi-tenant con soft delete.
/// </summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    /// <summary>
    /// Realiza un borrado lógico (Soft Delete): marca la entidad como eliminada
    /// (IsDeleted = true, DeletedAt = UtcNow) sin ejecutar un DELETE físico en el motor.
    /// </summary>
    void SoftDelete(TEntity entity);
}
