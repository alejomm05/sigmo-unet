using SIGMO.Core.Application.DTOs.Supplies;

namespace SIGMO.Core.Application.Services;

public interface ISupplyService
{
    Task<IReadOnlyList<SupplyDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<SupplyDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<SupplyDto> ConsumeAsync(
        Guid id,
        ConsumeSupplyRequest request,
        CancellationToken cancellationToken = default);
}
