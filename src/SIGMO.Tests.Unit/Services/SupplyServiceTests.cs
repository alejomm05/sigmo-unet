using FluentValidation;
using Moq;
using SIGMO.Core.Application.DTOs.Supplies;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Application.Services;
using SIGMO.Core.Application.Validators;
using SIGMO.Core.Domain.Entities;
using SIGMO.Core.Domain.Exceptions;
using Xunit;

namespace SIGMO.Tests.Unit.Services;

public class SupplyServiceTests
{
    private readonly Mock<IRepository<Supply>> _supplies = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly SupplyService _sut;

    public SupplyServiceTests()
    {
        IValidator<ConsumeSupplyRequest> validator = new ConsumeSupplyRequestValidator();

        _sut = new SupplyService(_supplies.Object, _unitOfWork.Object, validator);
    }

    [Fact]
    public async Task ConsumeAsync_WithInsufficientStock_ThrowsAndDoesNotSave()
    {
        // Arrange
        var supply = Supply.Create("Concentrado", "kg", 100m);

        _supplies
            .Setup(repository => repository.GetByIdAsync(supply.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supply);

        // Act
        var exception = await Assert.ThrowsAsync<InsufficientStockException>(
            () => _sut.ConsumeAsync(supply.Id, new ConsumeSupplyRequest { Quantity = 150m }));

        // Assert
        Assert.Equal(
            "Stock insuficiente de 'Concentrado'. Solicitado: 150, disponible: 100.",
            exception.Message);
        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ConsumeAsync_WithEnoughStock_UpdatesAndSaves()
    {
        // Arrange
        var supply = Supply.Create("Concentrado", "kg", 100m);

        _supplies
            .Setup(repository => repository.GetByIdAsync(supply.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(supply);

        // Act
        var result = await _sut.ConsumeAsync(supply.Id, new ConsumeSupplyRequest { Quantity = 25m });

        // Assert
        Assert.Equal(75m, result.CurrentStock);
        _supplies.Verify(repository => repository.Update(supply), Times.Once);
        _unitOfWork.Verify(
            unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task ConsumeAsync_WhenSupplyDoesNotExist_ThrowsKeyNotFoundException()
    {
        // Arrange
        var supplyId = Guid.NewGuid();

        _supplies
            .Setup(repository => repository.GetByIdAsync(supplyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Supply?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _sut.ConsumeAsync(supplyId, new ConsumeSupplyRequest { Quantity = 5m }));
    }
}
