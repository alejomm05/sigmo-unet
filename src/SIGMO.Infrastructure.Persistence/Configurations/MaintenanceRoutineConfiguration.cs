using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Configurations;

public sealed class MaintenanceRoutineConfiguration : IEntityTypeConfiguration<MaintenanceRoutine>
{
    public void Configure(EntityTypeBuilder<MaintenanceRoutine> builder)
    {
        builder.ToTable("maintenance_routines");
        builder.HasKey(routine => routine.Id);

        builder.Property(routine => routine.Name).HasMaxLength(150).IsRequired();
        builder.Property(routine => routine.Description).HasMaxLength(500).IsRequired();
        builder.Property(routine => routine.FrequencyDays).IsRequired();
        builder.Property(routine => routine.IsActive).IsRequired();
    }
}
