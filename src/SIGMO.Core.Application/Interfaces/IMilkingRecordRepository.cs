using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Interfaces;

public interface IMilkingRecordRepository : IRepository<MilkingRecord>
{
    Task<IReadOnlyList<MilkingRecord>> ListWithCowAsync(CancellationToken cancellationToken = default);
}
