using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class SupplyMovementConfiguration : IEntityTypeConfiguration<SupplyMovement>
{
    public void Configure(EntityTypeBuilder<SupplyMovement> builder)
    {
        builder.ToTable("supply_movements");
        builder.HasKey(movement => movement.Id);

        builder.Property(movement => movement.SupplyId).IsRequired();
        builder.Property(movement => movement.Quantity).HasPrecision(18, 2).IsRequired();
        builder.Property(movement => movement.MovementType).HasMaxLength(30).IsRequired();
        builder.Property(movement => movement.OccurredAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(movement => movement.Reason).HasMaxLength(500).IsRequired();
        builder.Property(movement => movement.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(movement => movement.DeletedAt).HasColumnType("timestamp with time zone");

        builder.HasOne(movement => movement.Supply)
            .WithMany()
            .HasForeignKey(movement => movement.SupplyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(movement => new { movement.FarmId, movement.SupplyId, movement.OccurredAt });
    }
}
