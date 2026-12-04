using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Interfaces;

public interface ICowRepository : IRepository<Cow>
{
    Task<Cow?> GetByEarTagAsync(string earTag, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Cow>> ListWithDetailsAsync(CancellationToken cancellationToken = default);
}
