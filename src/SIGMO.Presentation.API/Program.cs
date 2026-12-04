using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Infrastructure.Persistence;
using SIGMO.Infrastructure.Persistence.Context;
using SIGMO.Infrastructure.Persistence.Seed;
using SIGMO.Presentation.API.Middlewares;
using SIGMO.Presentation.API.Tenancy;

var builder = WebApplication.CreateBuilder(args);

// --- Servicios ---
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
    {
        Title = "SIGMO API",
        Version = "v1",
        Description = "Sistema Integral de Gestión y Mantenimiento del Ordeño — Fase 1 (Onion Architecture)."
    });
});

builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpTenantProvider>();

builder.Services.AddApplication();

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Falta la cadena de conexión 'Default' en la configuración.");

builder.Services.AddPersistence(connectionString);

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? new[] { "http://localhost:5173" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddHealthChecks();

var app = builder.Build();

// --- Pipeline HTTP ---
app.UseMiddleware<ExceptionMiddleware>();

var swaggerEnabled = app.Configuration.GetValue("Swagger:Enabled", app.Environment.IsDevelopment());
if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SIGMO API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("Frontend");

app.MapControllers();
app.MapHealthChecks("/health");

// --- Migración y datos iniciales (Docker/desarrollo) ---
if (app.Configuration.GetValue<bool>("Database:AutoMigrate"))
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();

    if (app.Configuration.GetValue<bool>("Seed:Enabled"))
    {
        var passwordHasher = services.GetRequiredService<IPasswordHasher>();
        await DbInitializer.SeedAsync(dbContext, passwordHasher);
    }
}

await app.RunAsync();

// Necesario para pruebas de integración con WebApplicationFactory.
public partial class Program
{
}
