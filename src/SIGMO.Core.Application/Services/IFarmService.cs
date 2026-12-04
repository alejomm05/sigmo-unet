using SIGMO.Core.Application.DTOs.Farms;

namespace SIGMO.Core.Application.Services;

public interface IFarmService
{
    Task<FarmDto> GetCurrentAsync(CancellationToken cancellationToken = default);
}
