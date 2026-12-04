using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class SupplyConfiguration : IEntityTypeConfiguration<Supply>
{
    public void Configure(EntityTypeBuilder<Supply> builder)
    {
        builder.ToTable("supplies");
        builder.HasKey(supply => supply.Id);

        builder.Property(supply => supply.Name).HasMaxLength(150).IsRequired();
        builder.Property(supply => supply.Unit).HasMaxLength(30).IsRequired();
        builder.Property(supply => supply.CurrentStock).HasPrecision(12, 2);
        builder.Property(supply => supply.MinimumStock).HasPrecision(12, 2);
        builder.Property(supply => supply.UnitCost).HasPrecision(12, 2);
        builder.Property(supply => supply.IsActive).IsRequired();

        builder.Ignore(supply => supply.IsLowStock);

        builder.HasIndex(supply => new { supply.FarmId, supply.Name })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
    }
}
