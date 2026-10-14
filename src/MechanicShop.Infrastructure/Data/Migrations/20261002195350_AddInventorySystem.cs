using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MechanicShop.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInventorySystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RepairTaskParts",
                columns: table => new
                {
                    RepairTaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PartId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuantityRequired = table.Column<int>(type: "int", nullable: false),
                    UnitCostSnapshot = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairTaskParts", x => new { x.RepairTaskId, x.PartId });
                    table.ForeignKey(
                        name: "FK_RepairTaskParts_Parts_PartId",
                        column: x => x.PartId,
                        principalTable: "Parts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairTaskParts_RepairTasks_RepairTaskId",
                        column: x => x.RepairTaskId,
                        principalTable: "RepairTasks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Parts_Name",
                table: "Parts",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepairTaskParts_PartId",
                table: "RepairTaskParts",
                column: "PartId");

            migrationBuilder.Sql(@"
                INSERT INTO RepairTaskParts (RepairTaskId, PartId, QuantityRequired, UnitCostSnapshot)
                SELECT RepairTaskId, Id, Quantity, Cost
                FROM Parts
                WHERE RepairTaskId IS NOT NULL;
            ");

            migrationBuilder.DropForeignKey(
                name: "FK_Parts_RepairTasks_RepairTaskId",
                table: "Parts");

            migrationBuilder.DropIndex(
                name: "IX_Parts_RepairTaskId",
                table: "Parts");

            migrationBuilder.DropColumn(
                name: "RepairTaskId",
                table: "Parts");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "Parts",
                newName: "StockQuantity");

            migrationBuilder.AddColumn<int>(
                name: "ReorderThreshold",
                table: "Parts",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RepairTaskParts");

            migrationBuilder.DropIndex(
                name: "IX_Parts_Name",
                table: "Parts");

            migrationBuilder.DropColumn(
                name: "ReorderThreshold",
                table: "Parts");

            migrationBuilder.RenameColumn(
                name: "StockQuantity",
                table: "Parts",
                newName: "Quantity");

            migrationBuilder.AddColumn<Guid>(
                name: "RepairTaskId",
                table: "Parts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parts_RepairTaskId",
                table: "Parts",
                column: "RepairTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parts_RepairTasks_RepairTaskId",
                table: "Parts",
                column: "RepairTaskId",
                principalTable: "RepairTasks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
