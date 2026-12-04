using SIGMO.Core.Application.DTOs.Farms;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Services;

public sealed class FarmService : IFarmService
{
    private readonly IRepository<Farm> _farms;
    private readonly ITenantProvider _tenantProvider;

    public FarmService(IRepository<Farm> farms, ITenantProvider tenantProvider)
    {
        _farms = farms;
        _tenantProvider = tenantProvider;
    }

    public async Task<FarmDto> GetCurrentAsync(CancellationToken cancellationToken = default)
    {
        if (_tenantProvider.FarmId == Guid.Empty)
        {
            throw new KeyNotFoundException("No se resolvió una finca (tenant) para la petición.");
        }

        var farm = await _farms.GetByIdAsync(_tenantProvider.FarmId, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la finca con id '{_tenantProvider.FarmId}'.");

        return FarmDto.FromEntity(farm);
    }
}
