using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Infrastructure.Persistence.Context;
using SIGMO.Infrastructure.Persistence.Repositories;
using SIGMO.Infrastructure.Persistence.Security;
using SIGMO.Infrastructure.Persistence.Services;

namespace SIGMO.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<ICowRepository, CowRepository>();
        services.AddScoped<IMilkingRecordRepository, MilkingRecordRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
