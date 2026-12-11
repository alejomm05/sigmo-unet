using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;
using SIGMO.Infrastructure.Persistence.Context;

namespace SIGMO.Infrastructure.Persistence.Repositories;

public class Repository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    protected ApplicationDbContext Context { get; }

    public Repository(ApplicationDbContext context)
    {
        Context = context;
    }

    public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Context.Set<TEntity>().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Set<TEntity>()
            .AsNoTracking()
            .OrderByDescending(entity => entity.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        Context.Set<TEntity>().Update(entity);
    }

    /// <summary>
    /// Borrado lógico explícito (Soft Delete). Marca IsDeleted = true y DeletedAt = UtcNow.
    /// Nunca emite un DELETE físico al motor; la integridad referencial queda intacta
    /// porque además las FK operan con DeleteBehavior.Restrict.
    /// </summary>
    public void SoftDelete(TEntity entity)
    {
        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;
        Context.Set<TEntity>().Update(entity);
    }
}
