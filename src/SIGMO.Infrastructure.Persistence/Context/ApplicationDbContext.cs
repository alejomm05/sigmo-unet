using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Context;

/// <summary>
/// DbContext con aislamiento multi-tenant por finca, soft delete automático y auditoría.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
    private static readonly MethodInfo SetGlobalFiltersMethod = typeof(ApplicationDbContext)
        .GetMethod(nameof(SetGlobalFilters), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private readonly ITenantProvider _tenantProvider;

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options,
        ITenantProvider tenantProvider) : base(options)
    {
        _tenantProvider = tenantProvider;
    }

    public Guid CurrentFarmId => _tenantProvider.FarmId;

    public DbSet<Farm> Farms => Set<Farm>();

    public DbSet<User> Users => Set<User>();

    public DbSet<Cow> Cows => Set<Cow>();

    public DbSet<Batch> Batches => Set<Batch>();

    public DbSet<Paddock> Paddocks => Set<Paddock>();

    public DbSet<MilkingRecord> MilkingRecords => Set<MilkingRecord>();

    public DbSet<Supply> Supplies => Set<Supply>();

    public DbSet<MaintenanceRoutine> MaintenanceRoutines => Set<MaintenanceRoutine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        ConfigureBaseProperties(modelBuilder);
        ApplyGlobalFilters(modelBuilder);
    }

    public override int SaveChanges()
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyAuditAndSoftDeleteRules();
        return base.SaveChangesAsync(cancellationToken);
    }

    private static void ConfigureBaseProperties(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                continue;
            }

            var builder = modelBuilder.Entity(entityType.ClrType);

            builder.Property(nameof(BaseEntity.FarmId)).IsRequired();
            builder.Property(nameof(BaseEntity.CreatedAt)).IsRequired();
            builder.Property(nameof(BaseEntity.IsDeleted)).IsRequired();

            builder.HasIndex(nameof(BaseEntity.FarmId));
        }
    }

    /// <summary>
    /// Aplica dos filtros a todas las entidades de negocio:
    /// 1. Solo registros de la finca actual.
    /// 2. Solo registros no eliminados lógicamente.
    /// </summary>
    private void ApplyGlobalFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType) || entityType.IsOwned())
            {
                continue;
            }

            SetGlobalFiltersMethod
                .MakeGenericMethod(entityType.ClrType)
                .Invoke(this, [modelBuilder]);
        }
    }

    private void SetGlobalFilters<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseEntity
    {
        modelBuilder.Entity<TEntity>()
            .HasQueryFilter(entity => !entity.IsDeleted && entity.FarmId == CurrentFarmId);
    }

    private void ApplyAuditAndSoftDeleteRules()
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.FarmId == Guid.Empty)
                    {
                        entry.Entity.FarmId = CurrentFarmId;
                    }

                    if (entry.Entity.CreatedAt == default)
                    {
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                    }

                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    break;
            }
        }
    }
}
