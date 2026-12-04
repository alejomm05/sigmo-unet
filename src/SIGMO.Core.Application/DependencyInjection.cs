using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SIGMO.Core.Application.DTOs.Cows;
using SIGMO.Core.Application.DTOs.Milking;
using SIGMO.Core.Application.DTOs.Supplies;
using SIGMO.Core.Application.Services;
using SIGMO.Core.Application.Validators;

namespace SIGMO.Core.Application;

public static class DependencyInjection
{
    /// <summary>Registra los casos de uso y validadores de la capa Application.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IValidator<CreateCowRequest>, CreateCowRequestValidator>();
        services.AddScoped<IValidator<CreateMilkingRequest>, CreateMilkingRequestValidator>();
        services.AddScoped<IValidator<ConsumeSupplyRequest>, ConsumeSupplyRequestValidator>();

        services.AddScoped<ICowService, CowService>();
        services.AddScoped<IMilkingService, MilkingService>();
        services.AddScoped<ISupplyService, SupplyService>();
        services.AddScoped<IFarmService, FarmService>();

        return services;
    }
}
