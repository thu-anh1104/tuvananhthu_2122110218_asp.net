using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace anhthu_asp.net.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "coins",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Symbol = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Change24h = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LastUpdated = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coins", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "coins",
                columns: new[] { "Id", "Change24h", "LastUpdated", "Name", "Price", "Symbol" },
                values: new object[,]
                {
                    { 1, 2.5m, new DateTime(2026, 3, 26, 10, 26, 7, 897, DateTimeKind.Local).AddTicks(355), "Bitcoin", 85000m, "BTC" },
                    { 2, 1.8m, new DateTime(2026, 3, 26, 10, 26, 7, 897, DateTimeKind.Local).AddTicks(669), "Ethereum", 3200m, "ETH" },
                    { 3, -0.5m, new DateTime(2026, 3, 26, 10, 26, 7, 897, DateTimeKind.Local).AddTicks(672), "Binance Coin", 600m, "BNB" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "coins");
        }
    }
}
