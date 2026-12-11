using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class FarmConfiguration : IEntityTypeConfiguration<Farm>
{
    public void Configure(EntityTypeBuilder<Farm> builder)
    {
        builder.ToTable("farms");
        builder.HasKey(farm => farm.Id);

        builder.Property(farm => farm.Name).HasMaxLength(150).IsRequired();
        builder.Property(farm => farm.Location).HasMaxLength(200).IsRequired();
        builder.Property(farm => farm.OwnerName).HasMaxLength(150).IsRequired();
        builder.Property(farm => farm.AreaHectares).HasPrecision(18, 2).IsRequired();
        builder.Property(farm => farm.IsActive).IsRequired();
        builder.Property(farm => farm.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(farm => farm.DeletedAt).HasColumnType("timestamp with time zone");

        builder.HasIndex(farm => farm.Name).IsUnique();
    }
}
