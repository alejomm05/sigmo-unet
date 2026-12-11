using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class MilkingRecordConfiguration : IEntityTypeConfiguration<MilkingRecord>
{
    public void Configure(EntityTypeBuilder<MilkingRecord> builder)
    {
        builder.ToTable("milking_records");
        builder.HasKey(record => record.Id);

        builder.Property(record => record.Shift).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(record => record.SystemType).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(record => record.Liters).HasPrecision(18, 2).IsRequired();
        builder.Property(record => record.MilkedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(record => record.MilkingDate).HasColumnType("date").IsRequired();
        builder.Property(record => record.CreatedAt).HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(record => record.DeletedAt).HasColumnType("timestamp with time zone");
        builder.Property(record => record.Notes).HasMaxLength(500);

        builder.HasOne(record => record.Cow)
            .WithMany()
            .HasForeignKey(record => record.CowId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(record => record.Batch)
            .WithMany()
            .HasForeignKey(record => record.BatchId)
            .OnDelete(DeleteBehavior.Restrict);

        // Evita duplicar el turno (mañana/tarde/noche) de una vaca en la misma fecha y finca.
        builder.HasIndex(record => new { record.FarmId, record.CowId, record.MilkingDate, record.Shift })
            .IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        builder.HasIndex(record => new { record.FarmId, record.MilkingDate });
    }
}
