using FluentValidation;
using SIGMO.Core.Application.DTOs.Cows;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Services;

public sealed class CowService : ICowService
{
    private readonly ICowRepository _cows;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateCowRequest> _createValidator;

    public CowService(
        ICowRepository cows,
        IUnitOfWork unitOfWork,
        IValidator<CreateCowRequest> createValidator)
    {
        _cows = cows;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
    }

    public async Task<IReadOnlyList<CowDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cows = await _cows.ListWithDetailsAsync(cancellationToken);
        return cows.Select(CowDto.FromEntity).ToList();
    }

    public async Task<CowDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cow = await _cows.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la vaca con id '{id}'.");

        return CowDto.FromEntity(cow);
    }

    public async Task<CowDto> CreateAsync(CreateCowRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var earTag = request.EarTag.Trim().ToUpperInvariant();

        if (await _cows.GetByEarTagAsync(earTag, cancellationToken) is not null)
        {
            throw new InvalidOperationException($"Ya existe una vaca con el arete '{earTag}' en esta finca.");
        }

        var cow = Cow.Create(earTag, request.Name, request.BirthDate, request.BatchId, request.PaddockId);

        await _cows.AddAsync(cow, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CowDto.FromEntity(cow);
    }

    public async Task<CowDto> SetMilkWithholdingAsync(
        Guid id,
        SetMilkWithholdingRequest request,
        CancellationToken cancellationToken = default)
    {
        var cow = await _cows.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la vaca con id '{id}'.");

        if (request.IsWithheld)
        {
            cow.StartMilkWithholding(request.Until ?? DateTime.UtcNow.AddDays(7));
        }
        else
        {
            cow.EndMilkWithholding();
        }

        _cows.Update(cow);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CowDto.FromEntity(cow);
    }
}
