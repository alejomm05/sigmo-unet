using SIGMO.Core.Application.DTOs.Cows;

namespace SIGMO.Core.Application.Services;

public interface ICowService
{
    Task<IReadOnlyList<CowDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<CowDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<CowDto> CreateAsync(CreateCowRequest request, CancellationToken cancellationToken = default);

    Task<CowDto> SetMilkWithholdingAsync(
        Guid id,
        SetMilkWithholdingRequest request,
        CancellationToken cancellationToken = default);
}
