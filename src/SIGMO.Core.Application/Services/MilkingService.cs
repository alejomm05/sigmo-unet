using FluentValidation;
using SIGMO.Core.Application.DTOs.Milking;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Core.Application.Services;

public sealed class MilkingService : IMilkingService
{
    private readonly IMilkingRecordRepository _milkingRecords;
    private readonly ICowRepository _cows;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateMilkingRequest> _validator;

    public MilkingService(
        IMilkingRecordRepository milkingRecords,
        ICowRepository cows,
        IUnitOfWork unitOfWork,
        IValidator<CreateMilkingRequest> validator)
    {
        _milkingRecords = milkingRecords;
        _cows = cows;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<IReadOnlyList<MilkingRecordDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var records = await _milkingRecords.ListWithCowAsync(cancellationToken);
        return records.Select(record => MilkingRecordDto.FromEntity(record)).ToList();
    }

    public async Task<MilkingRecordDto> RegisterAsync(
        CreateMilkingRequest request,
        CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var cow = await _cows.GetByIdAsync(request.CowId, cancellationToken)
            ?? throw new KeyNotFoundException($"No se encontró la vaca con id '{request.CowId}'.");

        // La regla de retiro sanitario se aplica dentro del dominio.
        var record = MilkingRecord.Register(
            cow,
            request.Shift,
            request.SystemType,
            request.Liters,
            request.MilkedAt,
            request.Notes);

        await _milkingRecords.AddAsync(record, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MilkingRecordDto.FromEntity(record, cow.EarTag);
    }
}
