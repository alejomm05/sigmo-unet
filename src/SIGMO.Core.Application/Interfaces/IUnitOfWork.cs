namespace SIGMO.Core.Application.Interfaces;

/// <summary>Confirma los cambios de una unidad de trabajo.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
