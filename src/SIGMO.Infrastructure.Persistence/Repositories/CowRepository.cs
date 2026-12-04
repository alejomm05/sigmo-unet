using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;
using SIGMO.Infrastructure.Persistence.Context;

namespace SIGMO.Infrastructure.Persistence.Repositories;

public sealed class CowRepository : Repository<Cow>, ICowRepository
{
    public CowRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<Cow?> GetByEarTagAsync(string earTag, CancellationToken cancellationToken = default)
    {
        return Context.Cows
            .AsNoTracking()
            .FirstOrDefaultAsync(cow => cow.EarTag == earTag, cancellationToken);
    }

    public async Task<IReadOnlyList<Cow>> ListWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Cows
            .AsNoTracking()
            .Include(cow => cow.Batch)
            .Include(cow => cow.Paddock)
            .OrderBy(cow => cow.EarTag)
            .ToListAsync(cancellationToken);
    }
}
