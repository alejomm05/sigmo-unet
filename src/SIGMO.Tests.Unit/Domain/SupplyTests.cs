using SIGMO.Core.Domain.Entities;
using SIGMO.Core.Domain.Exceptions;
using Xunit;

namespace SIGMO.Tests.Unit.Domain;

public class SupplyTests
{
    [Fact]
    public void Consume_WithInsufficientStock_ThrowsExactException()
    {
        // Arrange
        var supply = Supply.Create("Concentrado", "kg", 100m);

        // Act
        var exception = Assert.Throws<InsufficientStockException>(() => supply.Consume(150m));

        // Assert
        Assert.Equal("Concentrado", exception.SupplyName);
        Assert.Equal(150m, exception.Requested);
        Assert.Equal(100m, exception.Available);
        Assert.Equal(
            "Stock insuficiente de 'Concentrado'. Solicitado: 150, disponible: 100.",
            exception.Message);
        Assert.Equal(100m, supply.CurrentStock);
    }

    [Fact]
    public void Consume_WithEnoughStock_ReducesCurrentStock()
    {
        // Arrange
        var supply = Supply.Create("Concentrado", "kg", 100m, minimumStock: 20m);

        // Act
        supply.Consume(35.5m);

        // Assert
        Assert.Equal(64.5m, supply.CurrentStock);
        Assert.False(supply.IsLowStock);
    }

    [Fact]
    public void Consume_BelowMinimumStock_MarksLowStock()
    {
        // Arrange
        var supply = Supply.Create("Oxitetraciclina", "frasco", 5m, minimumStock: 2m);

        // Act
        supply.Consume(4m);

        // Assert
        Assert.True(supply.IsLowStock);
    }

    [Fact]
    public void Consume_WithNonPositiveQuantity_ThrowsDomainException()
    {
        // Arrange
        var supply = Supply.Create("Concentrado", "kg", 10m);

        // Act & Assert
        Assert.Throws<DomainException>(() => supply.Consume(0));
    }
}
