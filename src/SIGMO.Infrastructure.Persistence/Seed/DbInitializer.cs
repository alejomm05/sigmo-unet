using Microsoft.EntityFrameworkCore;
using SIGMO.Core.Application.Interfaces;
using SIGMO.Core.Domain.Entities;
using SIGMO.Core.Domain.Enums;
using SIGMO.Infrastructure.Persistence.Context;

namespace SIGMO.Infrastructure.Persistence.Seed;

/// <summary>
/// Datos iniciales idempotentes para desarrollo y demostración.
/// </summary>
public static class DbInitializer
{
    public static readonly Guid DefaultFarmId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid AdminUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid BatchId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid PaddockId = Guid.Parse("44444444-4444-4444-4444-444444444444");
    public static readonly Guid HealthyCowId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    public static readonly Guid WithheldCowId = Guid.Parse("66666666-6666-6666-6666-666666666666");
    public static readonly Guid ConcentrateSupplyId = Guid.Parse("77777777-7777-7777-7777-777777777777");
    public static readonly Guid AntibioticSupplyId = Guid.Parse("88888888-8888-8888-8888-888888888888");
    public static readonly Guid MaintenanceRoutineId = Guid.Parse("99999999-9999-9999-9999-999999999999");
    public static readonly Guid SupplyMovementId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaab");

    public static async Task SeedAsync(
        ApplicationDbContext context,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        if (!await context.Farms.IgnoreQueryFilters().AnyAsync(farm => farm.Id == DefaultFarmId, cancellationToken))
        {
            var farm = Farm.Create(
                "Finca La Esperanza",
                "Táchira, Venezuela",
                "Douglas Alejandro Aliendres Moreno",
                48.5m);

            farm.Id = DefaultFarmId;
            farm.FarmId = DefaultFarmId;
            context.Farms.Add(farm);
        }

        if (!await context.Users.IgnoreQueryFilters().AnyAsync(user => user.Id == AdminUserId, cancellationToken))
        {
            var admin = User.Create(
                "Douglas",
                "Aliendres",
                "admin@sigmo.unet.edu.ve",
                passwordHasher.Hash("Sigmo123!"),
                UserRole.Admin,
                "admin");

            admin.Id = AdminUserId;
            admin.FarmId = DefaultFarmId;
            context.Users.Add(admin);
        }

        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == "capataz@sigmo.unet.edu.ve", cancellationToken))
        {
            var capataz = User.Create(
                "Carlos",
                "Rodríguez",
                "capataz@sigmo.unet.edu.ve",
                passwordHasher.Hash("Capataz123!"),
                UserRole.Milker,
                "capataz");

            capataz.Id = Guid.Parse("33333333-3333-3333-3333-333333333334");
            capataz.FarmId = DefaultFarmId;
            context.Users.Add(capataz);
        }

        if (!await context.Users.IgnoreQueryFilters().AnyAsync(u => u.Email == "vet@sigmo.unet.edu.ve", cancellationToken))
        {
            var veterinario = User.Create(
                "María",
                "González",
                "vet@sigmo.unet.edu.ve",
                passwordHasher.Hash("Vet123!"),
                UserRole.Veterinarian,
                "veterinario");

            veterinario.Id = Guid.Parse("33333333-3333-3333-3333-333333333335");
            veterinario.FarmId = DefaultFarmId;
            context.Users.Add(veterinario);
        }

        if (!await context.Batches.IgnoreQueryFilters().AnyAsync(batch => batch.Id == BatchId, cancellationToken))
        {
            var batch = Batch.Create("Lote de producción", "Vacas en ordeño activo", 40);
            batch.Id = BatchId;
            batch.FarmId = DefaultFarmId;
            context.Batches.Add(batch);
        }

        if (!await context.Paddocks.IgnoreQueryFilters().AnyAsync(paddock => paddock.Id == PaddockId, cancellationToken))
        {
            var paddock = Paddock.Create("Potrero El Alto", 12.5m, "Kikuyo", 35);
            paddock.Id = PaddockId;
            paddock.FarmId = DefaultFarmId;
            context.Paddocks.Add(paddock);
        }

        if (!await context.Cows.IgnoreQueryFilters().AnyAsync(cow => cow.Id == HealthyCowId, cancellationToken))
        {
            var cow = Cow.Create("V-001", "Luna", DateTime.UtcNow.AddYears(-3), BatchId, PaddockId);
            cow.Id = HealthyCowId;
            cow.FarmId = DefaultFarmId;
            context.Cows.Add(cow);
        }

        if (!await context.Cows.IgnoreQueryFilters().AnyAsync(cow => cow.Id == WithheldCowId, cancellationToken))
        {
            var cow = Cow.Create("V-002", "Estrella", DateTime.UtcNow.AddYears(-4), BatchId, PaddockId);
            cow.Id = WithheldCowId;
            cow.FarmId = DefaultFarmId;
            cow.StartMilkWithholding(DateTime.UtcNow.AddDays(5));
            context.Cows.Add(cow);
        }

        if (!await context.Supplies.IgnoreQueryFilters().AnyAsync(supply => supply.Id == ConcentrateSupplyId, cancellationToken))
        {
            var supply = Supply.Create("Concentrado", "kg", 100m, 20m, 1.25m);
            supply.Id = ConcentrateSupplyId;
            supply.FarmId = DefaultFarmId;
            context.Supplies.Add(supply);
        }

        if (!await context.Supplies.IgnoreQueryFilters().AnyAsync(supply => supply.Id == AntibioticSupplyId, cancellationToken))
        {
            var supply = Supply.Create("Oxitetraciclina", "frasco", 5m, 2m, 18m);
            supply.Id = AntibioticSupplyId;
            supply.FarmId = DefaultFarmId;
            context.Supplies.Add(supply);
        }

        if (!await context.SupplyMovements.IgnoreQueryFilters().AnyAsync(m => m.Id == SupplyMovementId, cancellationToken))
        {
            var movement = SupplyMovement.Create(
                ConcentrateSupplyId,
                100m,
                "Entrada",
                DateTime.UtcNow.AddDays(-7),
                "Carga inicial de inventario");
            movement.Id = SupplyMovementId;
            movement.FarmId = DefaultFarmId;
            context.SupplyMovements.Add(movement);
        }

        if (!await context.MaintenanceRoutines
                .IgnoreQueryFilters()
                .AnyAsync(routine => routine.Id == MaintenanceRoutineId, cancellationToken))
        {
            var routine = MaintenanceRoutine.Create(
                "Limpieza de pezoneras",
                "Desinfección y revisión de pezoneras del sistema de ordeño",
                30,
                DateTime.UtcNow.AddDays(-10));

            routine.Id = MaintenanceRoutineId;
            routine.FarmId = DefaultFarmId;
            context.MaintenanceRoutines.Add(routine);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
