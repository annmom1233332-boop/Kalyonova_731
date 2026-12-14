using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CinemaSite.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHallSeatsAndIs3D : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Capacity",
                table: "Halls",
                newName: "Seats");

            migrationBuilder.AddColumn<bool>(
                name: "Is3D",
                table: "Halls",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Halls",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Is3D", "Name" },
                values: new object[] { true, "Зал 1 (IMAX)" });

            migrationBuilder.UpdateData(
                table: "Halls",
                keyColumn: "Id",
                keyValue: 2,
                column: "Is3D",
                value: false);

            migrationBuilder.UpdateData(
                table: "Halls",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Is3D", "Name" },
                values: new object[] { true, "Зал 3 (3D)" });

            migrationBuilder.InsertData(
                table: "Screenings",
                columns: new[] { "Id", "FreeSeats", "HallId", "MovieTitle", "StartTime", "TicketPrice" },
                values: new object[,]
                {
                    { 1, 95, 1, "Дюна: Частина друга", new DateTime(2026, 12, 15, 11, 0, 0, 0, DateTimeKind.Unspecified), 180m },
                    { 2, 40, 1, "Інтерстеллар", new DateTime(2026, 12, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), 160m },
                    { 3, 0, 1, "Оппенгеймер", new DateTime(2026, 12, 15, 17, 0, 0, 0, DateTimeKind.Unspecified), 170m },
                    { 4, 75, 2, "Мавка. Лісова пісня", new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Unspecified), 130m },
                    { 5, 32, 2, "Початок", new DateTime(2026, 12, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), 150m },
                    { 6, 18, 2, "Люксембург, Люксембург", new DateTime(2026, 12, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), 140m },
                    { 7, 50, 3, "Аватар: Шлях води", new DateTime(2026, 12, 15, 11, 30, 0, 0, DateTimeKind.Unspecified), 200m },
                    { 8, 12, 3, "Доктор Стрендж", new DateTime(2026, 12, 15, 14, 30, 0, 0, DateTimeKind.Unspecified), 175m },
                    { 9, 25, 3, "Топ Ґан: Меверік", new DateTime(2026, 12, 15, 17, 30, 0, 0, DateTimeKind.Unspecified), 165m },
                    { 10, 110, 1, "Бетмен", new DateTime(2026, 12, 16, 10, 0, 0, 0, DateTimeKind.Unspecified), 190m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Screenings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DropColumn(
                name: "Is3D",
                table: "Halls");

            migrationBuilder.RenameColumn(
                name: "Seats",
                table: "Halls",
                newName: "Capacity");

            migrationBuilder.UpdateData(
                table: "Halls",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Зал 1");

            migrationBuilder.UpdateData(
                table: "Halls",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Зал 3");
        }
    }
}
