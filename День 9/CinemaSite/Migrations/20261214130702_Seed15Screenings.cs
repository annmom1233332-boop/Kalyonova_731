using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaSite.Migrations
{
    /// <inheritdoc />
    public partial class Seed15Screenings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Screenings",
                columns: new[] { "Id", "FreeSeats", "HallId", "MovieTitle", "StartTime", "TicketPrice" },
                values: new object[,]
                {
                    { 11, 64, 1, "Темний лицар", new DateTime(2026, 12, 16, 13, 0, 0, 0, DateTimeKind.Unspecified), 185m },
                    { 12, 44, 2, "Джокер", new DateTime(2026, 12, 16, 12, 0, 0, 0, DateTimeKind.Unspecified), 155m },
                    { 13, 29, 2, "Матриця", new DateTime(2026, 12, 16, 15, 0, 0, 0, DateTimeKind.Unspecified), 145m },
                    { 14, 38, 3, "Вартові Галактики 3", new DateTime(2026, 12, 16, 14, 0, 0, 0, DateTimeKind.Unspecified), 195m },
                    { 15, 88, 1, "Гладіатор II", new DateTime(2026, 12, 17, 16, 0, 0, 0, DateTimeKind.Unspecified), 210m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 15);
        }
    }
}
