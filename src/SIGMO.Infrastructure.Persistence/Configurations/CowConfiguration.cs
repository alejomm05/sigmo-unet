using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class CowConfiguration : IEntityTypeConfiguration<Cow>
{
    public void Configure(EntityTypeBuilder<Cow> builder)
    {
        builder.ToTable("cows");
        builder.HasKey(cow => cow.Id);

        builder.Property(cow => cow.EarTag).HasMaxLength(Cow.MaxEarTagLength).IsRequired();
        builder.Property(cow => cow.Name).HasMaxLength(Cow.MaxNameLength).IsRequired();
        builder.Property(cow => cow.BirthDate).HasColumnType("timestamp with time zone");
        builder.Property(cow => cow.WithholdingUntil).HasColumnType("timestamp with time zone");
        builder.Property(cow => cow.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(cow => cow.DeletedAt).HasColumnType("timestamp with time zone");
        builder.Property(cow => cow.IsMilkWithheld).IsRequired();
        builder.Property(cow => cow.IsActive).IsRequired();

        builder.HasIndex(cow => new { cow.FarmId, cow.EarTag })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasOne(cow => cow.Batch)
            .WithMany()
            .HasForeignKey(cow => cow.BatchId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cow => cow.Paddock)
            .WithMany()
            .HasForeignKey(cow => cow.PaddockId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
