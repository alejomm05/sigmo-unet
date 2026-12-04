using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;
using SIGMO.Infrastructure.Persistence.Context;

namespace SIGMO.Infrastructure.Persistence.Repositories;

public sealed class MilkingRecordRepository : Repository<MilkingRecord>, IMilkingRecordRepository
{
    public MilkingRecordRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<MilkingRecord>> ListWithCowAsync(CancellationToken cancellationToken = default)
    {
        return await Context.MilkingRecords
            .AsNoTracking()
            .Include(record => record.Cow)
            .OrderByDescending(record => record.MilkedAt)
            .ToListAsync(cancellationToken);
    }
}
