using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UrgentTasks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    IsHandled = table.Column<bool>(type: "bit", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UrgentTasks", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "UrgentTasks",
                columns: new[] { "Id", "CreatedAt", "Description", "IsHandled", "Location", "Priority" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 5, 8, 0, 0, 0, DateTimeKind.Utc), "Power outage in server room", false, "Data Center - Rack 3", 5 },
                    { 2, new DateTime(2026, 1, 4, 9, 30, 0, 0, DateTimeKind.Utc), "Leaking pipe in 2nd floor restroom", true, "2nd Floor Restroom", 4 },
                    { 3, new DateTime(2026, 1, 3, 12, 15, 0, 0, DateTimeKind.Utc), "Critical security alarm triggered", true, "Main Entrance", 5 },
                    { 4, new DateTime(2026, 1, 5, 7, 45, 0, 0, DateTimeKind.Utc), "Elevator stuck between floors", false, "Building A - Elevator 2", 5 },
                    { 5, new DateTime(2026, 1, 2, 10, 0, 0, 0, DateTimeKind.Utc), "Printer jam blocking shipments", false, "Shipping Department", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UrgentTasks");
        }
    }
}
