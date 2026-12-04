using SIGMO.Core.Application.DTOs.Milking;

namespace SIGMO.Core.Application.Services;

public interface IMilkingService
{
    Task<IReadOnlyList<MilkingRecordDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<MilkingRecordDto> RegisterAsync(
        CreateMilkingRequest request,
        CancellationToken cancellationToken = default);
}
