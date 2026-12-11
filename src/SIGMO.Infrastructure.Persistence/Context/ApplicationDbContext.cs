using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;

namespace SIGMO.Infrastructure.Persistence.Context;

/// <summary>
/// DbContext con aislamiento multi-tenant por finca, soft delete automático y auditoría.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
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

    public DbSet<SupplyMovement> SupplyMovements => Set<SupplyMovement>();

    public DbSet<MaintenanceRoutine> MaintenanceRoutines => Set<MaintenanceRoutine>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Configuraciones globales: fechas UTC (timestamptz) y precisión monetaria/medición.
        configurationBuilder.Properties<DateTime>().HaveColumnType("timestamp with time zone");
        configurationBuilder.Properties<DateTime?>().HaveColumnType("timestamp with time zone");
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        // Filtro global Multi-Tenant + Soft Delete para todas las entidades ITenantEntity/BaseEntity.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType) && !entityType.IsOwned())
            {
                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(CreateTenantFilter(entityType.ClrType));
            }
        }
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

    private LambdaExpression CreateTenantFilter(Type entityType)
    {
        var parameter = Expression.Parameter(entityType, "e");

        var farmIdProperty = Expression.Property(parameter, nameof(ITenantEntity.FarmId));
        var currentFarmId = Expression.Property(Expression.Constant(this), nameof(CurrentFarmId));
        var tenantBody = Expression.Equal(farmIdProperty, currentFarmId);

        Expression body = tenantBody;

        if (typeof(BaseEntity).IsAssignableFrom(entityType))
        {
            var isDeletedProperty = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
            var notDeleted = Expression.Equal(isDeletedProperty, Expression.Constant(false));
            body = Expression.AndAlso(notDeleted, tenantBody);
        }

        return Expression.Lambda(body, parameter);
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

                    entry.Entity.CreatedAt = DateTime.SpecifyKind(entry.Entity.CreatedAt, DateTimeKind.Utc);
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
