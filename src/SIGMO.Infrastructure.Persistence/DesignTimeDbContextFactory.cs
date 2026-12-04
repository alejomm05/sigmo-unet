using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Infrastructure.Persistence.Context;
using SIGMO.Infrastructure.Persistence.Seed;

namespace SIGMO.Infrastructure.Persistence;

/// <summary>
/// Compatibilidad con "dotnet ef migrations/database" sin levantar la API.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Host=localhost;Port=5432;Database=sigmo;Username=sigmo;Password=sigmo";

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new ApplicationDbContext(options, new DesignTimeTenantProvider());
    }

    private sealed class DesignTimeTenantProvider : ITenantProvider
    {
        public Guid FarmId => DbInitializer.DefaultFarmId;
    }
}
