using FluentValidation;
using SIGMO.Core.Application.DTOs.Supplies;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Services;

public sealed class SupplyService : ISupplyService
{
    private readonly IRepository<Supply> _supplies;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<ConsumeSupplyRequest> _validator;

    public SupplyService(
        IRepository<Supply> supplies,
        IUnitOfWork unitOfWork,
        IValidator<ConsumeSupplyRequest> validator)
    {
        _supplies = supplies;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IReadOnlyList<SupplyDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var supplies = await _supplies.ListAsync(cancellationToken);
        return supplies.Select(SupplyDto.FromEntity).ToList();
    }

    public async Task<SupplyDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var supply = await _supplies.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el insumo con id '{id}'.");

        return SupplyDto.FromEntity(supply);
    }

    public async Task<SupplyDto> ConsumeAsync(
        Guid id,
        ConsumeSupplyRequest request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var supply = await _supplies.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró el insumo con id '{id}'.");

        // La regla de stock se aplica dentro del dominio.
        supply.Consume(request.Quantity);

        _supplies.Update(supply);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return SupplyDto.FromEntity(supply);
    }
}
