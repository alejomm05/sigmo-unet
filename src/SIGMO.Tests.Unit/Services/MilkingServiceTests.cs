using FluentValidation;
using Moq;
using SIGMO.Core.Application.DTOs.Milking;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Application.Services;
using SIGMO.Core.Application.Validators;
using SIGMO.Core.Domain.Entities;
using SIGMO.Core.Domain.Enums;
using SIGMO.Core.Domain.Exceptions;
using Xunit;

namespace SIGMO.Tests.Unit.Services;

public class MilkingServiceTests
{
    private readonly Mock<IMilkingRecordRepository> _milkingRecords = new();
    private readonly Mock<ICowRepository> _cows = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly MilkingService _sut;

    public MilkingServiceTests()
    {
        IValidator<CreateMilkingRequest> validator = new CreateMilkingRequestValidator();

        _sut = new MilkingService(
            _milkingRecords.Object,
            _cows.Object,
            _unitOfWork.Object,
            validator);
    }

    [Fact]
    public async Task RegisterAsync_WhenCowIsWithheld_ThrowsSanitaryWithholdExceptionAndDoesNotSave()
    {
        // Arrange
        var cow = Cow.Create("V-002", "Estrella");
        cow.StartMilkWithholding(DateTime.UtcNow.AddDays(3));

        _cows
            .Setup(repository => repository.GetByIdAsync(cow.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cow);

        var request = new CreateMilkingRequest
        {
            CowId = cow.Id,
            Shift = MilkingShift.Morning,
            SystemType = MilkingSystemType.Mechanical,
            Liters = 10m
        };

        // Act
        var exception = await Assert.ThrowsAsync<SanitaryWithholdException>(
            () => _sut.RegisterAsync(request));

        // Assert
        Assert.Contains("V-002", exception.Message, StringComparison.Ordinal);
        _milkingRecords.Verify(
            repository => repository.AddAsync(It.IsAny<MilkingRecord>(), It.IsAny<CancellationToken>()),
            Times.Never);
        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WhenCowDoesNotExist_ThrowsKeyNotFoundException()
    {
        // Arrange
        var cowId = Guid.NewGuid();

        _cows
            .Setup(repository => repository.GetByIdAsync(cowId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Cow?)null);

        var request = new CreateMilkingRequest
        {
            CowId = cowId,
            Shift = MilkingShift.Morning,
            SystemType = MilkingSystemType.Manual,
            Liters = 8m
        };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _sut.RegisterAsync(request));
    }

    [Fact]
    public async Task RegisterAsync_WithValidCow_PersistsRecord()
    {
        // Arrange
        var cow = Cow.Create("V-001", "Luna");
        cow.FarmId = Guid.NewGuid();

        _cows
            .Setup(repository => repository.GetByIdAsync(cow.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cow);

        var request = new CreateMilkingRequest
        {
            CowId = cow.Id,
            Shift = MilkingShift.Afternoon,
            SystemType = MilkingSystemType.Automated,
            Liters = 15m
        };

        // Act
        var result = await _sut.RegisterAsync(request);

        // Assert
        Assert.Equal("V-001", result.EarTag);
        Assert.Equal(15m, result.Liters);
        Assert.Equal("Afternoon", result.Shift);

        _milkingRecords.Verify(
            repository => repository.AddAsync(It.IsAny<MilkingRecord>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
