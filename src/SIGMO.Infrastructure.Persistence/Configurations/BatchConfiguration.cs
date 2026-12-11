using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.ToTable("batches");
        builder.HasKey(batch => batch.Id);

        builder.Property(batch => batch.Name).HasMaxLength(100).IsRequired();
        builder.Property(batch => batch.Description).HasMaxLength(500).IsRequired();
        builder.Property(batch => batch.Capacity).IsRequired();
        builder.Property(batch => batch.IsActive).IsRequired();
        builder.Property(batch => batch.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(batch => batch.DeletedAt).HasColumnType("timestamp with time zone");

        builder.HasIndex(batch => new { batch.FarmId, batch.Name })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");
    }
}
