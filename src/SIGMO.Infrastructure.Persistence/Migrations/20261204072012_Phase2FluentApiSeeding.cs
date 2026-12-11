using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SIGMO.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Phase2FluentApiSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cows_batches_BatchId",
                table: "cows");

            migrationBuilder.DropForeignKey(
                name: "FK_cows_paddocks_PaddockId",
                table: "cows");

            migrationBuilder.DropForeignKey(
                name: "FK_milking_records_batches_BatchId",
                table: "milking_records");

            migrationBuilder.DropIndex(
                name: "IX_users_FarmId",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_FarmId_Email",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_supplies_FarmId",
                table: "supplies");

            migrationBuilder.DropIndex(
                name: "IX_paddocks_FarmId",
                table: "paddocks");

            migrationBuilder.DropIndex(
                name: "IX_milking_records_FarmId",
                table: "milking_records");

            migrationBuilder.DropIndex(
                name: "IX_milking_records_FarmId_MilkedAt",
                table: "milking_records");

            migrationBuilder.DropIndex(
                name: "IX_maintenance_routines_FarmId",
                table: "maintenance_routines");

            migrationBuilder.DropIndex(
                name: "IX_farms_FarmId",
                table: "farms");

            migrationBuilder.DropIndex(
                name: "IX_cows_FarmId",
                table: "cows");

            migrationBuilder.DropIndex(
                name: "IX_batches_FarmId",
                table: "batches");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "users",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitCost",
                table: "supplies",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "MinimumStock",
                table: "supplies",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "CurrentStock",
                table: "supplies",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "AreaHectares",
                table: "paddocks",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "Liters",
                table: "milking_records",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<DateOnly>(
                name: "MilkingDate",
                table: "milking_records",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AlterColumn<decimal>(
                name: "AreaHectares",
                table: "farms",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(12,2)",
                oldPrecision: 12,
                oldScale: 2);

            migrationBuilder.CreateTable(
                name: "supply_movements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SupplyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    MovementType = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    OccurredAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FarmId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_supply_movements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_supply_movements_supplies_SupplyId",
                        column: x => x.SupplyId,
                        principalTable: "supplies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_users_Email",
                table: "users",
                column: "Email",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_users_Username",
                table: "users",
                column: "Username",
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.AddCheckConstraint(
                name: "CK_supplies_CurrentStock_NonNegative",
                table: "supplies",
                sql: "\"CurrentStock\" >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_paddocks_FarmId_Name",
                table: "paddocks",
                columns: new[] { "FarmId", "Name" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_milking_records_FarmId_CowId_MilkingDate_Shift",
                table: "milking_records",
                columns: new[] { "FarmId", "CowId", "MilkingDate", "Shift" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_milking_records_FarmId_MilkingDate",
                table: "milking_records",
                columns: new[] { "FarmId", "MilkingDate" });

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_routines_FarmId_Name",
                table: "maintenance_routines",
                columns: new[] { "FarmId", "Name" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_farms_Name",
                table: "farms",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_batches_FarmId_Name",
                table: "batches",
                columns: new[] { "FarmId", "Name" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_supply_movements_FarmId_SupplyId_OccurredAt",
                table: "supply_movements",
                columns: new[] { "FarmId", "SupplyId", "OccurredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_supply_movements_SupplyId",
                table: "supply_movements",
                column: "SupplyId");

            migrationBuilder.AddForeignKey(
                name: "FK_cows_batches_BatchId",
                table: "cows",
                column: "BatchId",
                principalTable: "batches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_cows_paddocks_PaddockId",
                table: "cows",
                column: "PaddockId",
                principalTable: "paddocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_milking_records_batches_BatchId",
                table: "milking_records",
                column: "BatchId",
                principalTable: "batches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_cows_batches_BatchId",
                table: "cows");

            migrationBuilder.DropForeignKey(
                name: "FK_cows_paddocks_PaddockId",
                table: "cows");

            migrationBuilder.DropForeignKey(
                name: "FK_milking_records_batches_BatchId",
                table: "milking_records");

            migrationBuilder.DropTable(
                name: "supply_movements");

            migrationBuilder.DropIndex(
                name: "IX_users_Email",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_Username",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "CK_supplies_CurrentStock_NonNegative",
                table: "supplies");

            migrationBuilder.DropIndex(
                name: "IX_paddocks_FarmId_Name",
                table: "paddocks");

            migrationBuilder.DropIndex(
                name: "IX_milking_records_FarmId_CowId_MilkingDate_Shift",
                table: "milking_records");

            migrationBuilder.DropIndex(
                name: "IX_milking_records_FarmId_MilkingDate",
                table: "milking_records");

            migrationBuilder.DropIndex(
                name: "IX_maintenance_routines_FarmId_Name",
                table: "maintenance_routines");

            migrationBuilder.DropIndex(
                name: "IX_farms_Name",
                table: "farms");

            migrationBuilder.DropIndex(
                name: "IX_batches_FarmId_Name",
                table: "batches");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "users");

            migrationBuilder.DropColumn(
                name: "MilkingDate",
                table: "milking_records");

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitCost",
                table: "supplies",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "MinimumStock",
                table: "supplies",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "CurrentStock",
                table: "supplies",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "AreaHectares",
                table: "paddocks",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "Liters",
                table: "milking_records",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<decimal>(
                name: "AreaHectares",
                table: "farms",
                type: "numeric(12,2)",
                precision: 12,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.CreateIndex(
                name: "IX_users_FarmId",
                table: "users",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_users_FarmId_Email",
                table: "users",
                columns: new[] { "FarmId", "Email" },
                unique: true,
                filter: "\"IsDeleted\" = false");

            migrationBuilder.CreateIndex(
                name: "IX_supplies_FarmId",
                table: "supplies",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_paddocks_FarmId",
                table: "paddocks",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_milking_records_FarmId",
                table: "milking_records",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_milking_records_FarmId_MilkedAt",
                table: "milking_records",
                columns: new[] { "FarmId", "MilkedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_maintenance_routines_FarmId",
                table: "maintenance_routines",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_farms_FarmId",
                table: "farms",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_cows_FarmId",
                table: "cows",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_batches_FarmId",
                table: "batches",
                column: "FarmId");

            migrationBuilder.AddForeignKey(
                name: "FK_cows_batches_BatchId",
                table: "cows",
                column: "BatchId",
                principalTable: "batches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_cows_paddocks_PaddockId",
                table: "cows",
                column: "PaddockId",
                principalTable: "paddocks",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_milking_records_batches_BatchId",
                table: "milking_records",
                column: "BatchId",
                principalTable: "batches",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
