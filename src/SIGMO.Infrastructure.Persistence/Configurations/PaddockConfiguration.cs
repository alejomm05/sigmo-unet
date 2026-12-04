using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class PaddockConfiguration : IEntityTypeConfiguration<Paddock>
{
    public void Configure(EntityTypeBuilder<Paddock> builder)
    {
        builder.ToTable("paddocks");
        builder.HasKey(paddock => paddock.Id);

        builder.Property(paddock => paddock.Name).HasMaxLength(100).IsRequired();
        builder.Property(paddock => paddock.AreaHectares).HasPrecision(12, 2);
        builder.Property(paddock => paddock.GrassType).HasMaxLength(100).IsRequired();
        builder.Property(paddock => paddock.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(paddock => paddock.Capacity).IsRequired();
        builder.Property(paddock => paddock.IsActive).IsRequired();
    }
}
