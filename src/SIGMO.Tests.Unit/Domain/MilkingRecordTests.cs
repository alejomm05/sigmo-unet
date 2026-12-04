using SIGMO.Core.Domain.Entities;
using SIGMO.Core.Domain.Enums;
using SIGMO.Core.Domain.Exceptions;
using Xunit;

namespace SIGMO.Tests.Unit.Domain;

public class MilkingRecordTests
{
    [Fact]
    public void Register_WhenCowIsMilkWithheld_ThrowsSanitaryWithholdException()
    {
        // Arrange
        var cow = Cow.Create("V-002", "Estrella");
        cow.StartMilkWithholding(DateTime.UtcNow.AddDays(5));

        // Act
        var exception = Assert.Throws<SanitaryWithholdException>(() =>
            MilkingRecord.Register(cow, MilkingShift.Morning, MilkingSystemType.Mechanical, 12.5m));

        // Assert
        Assert.Equal("V-002", exception.EarTag);
        Assert.Equal(
            "La vaca con arete 'V-002' está en periodo de retiro por antibióticos (IsMilkWithheld = true). No se puede mezclar su leche al tanque.",
            exception.Message);
    }

    [Fact]
    public void Register_WhenCowIsHealthy_CreatesRecordWithCowData()
    {
        // Arrange
        var cow = Cow.Create("V-001", "Luna");
        cow.FarmId = Guid.NewGuid();

        // Act
        var record = MilkingRecord.Register(
            cow,
            MilkingShift.Morning,
            MilkingSystemType.Mechanical,
            14.75m,
            notes: "Ordeño sin novedades");

        // Assert
        Assert.Equal(cow.Id, record.CowId);
        Assert.Equal(cow.FarmId, record.FarmId);
        Assert.Equal(14.75m, record.Liters);
        Assert.Equal(MilkingShift.Morning, record.Shift);
        Assert.Equal("Ordeño sin novedades", record.Notes);
        Assert.False(record.IsDeleted);
    }

    [Fact]
    public void Register_WithZeroLiters_ThrowsDomainException()
    {
        // Arrange
        var cow = Cow.Create("V-003", "Canela");

        // Act & Assert
        Assert.Throws<DomainException>(() =>
            MilkingRecord.Register(cow, MilkingShift.Evening, MilkingSystemType.Manual, 0));
    }

    [Fact]
    public void StartMilkWithholding_WithPastDate_ThrowsDomainException()
    {
        // Arrange
        var cow = Cow.Create("V-004", "Nube");

        // Act & Assert
        Assert.Throws<DomainException>(() => cow.StartMilkWithholding(DateTime.UtcNow.AddDays(-1)));
    }
}
