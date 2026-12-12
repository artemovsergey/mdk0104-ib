using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Practice12.Migrations
{
    /// <inheritdoc />
    public partial class MoreBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AddedAt", "Author", "Isbn", "Title", "Year" },
                values: new object[,]
                {
                    { 4, new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Jon Skeet", "978-1617294532", "C# in Depth", 2019 },
                    { 5, new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Konrad Kokosa", "978-1484240267", "Pro .NET Memory Management", 2018 },
                    { 6, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mark Seemann", "978-1617294730", "Dependency Injection Principles, Practices, and Patterns", 2019 },
                    { 7, new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anders Hejlsberg", "978-0321741765", "The C# Programming Language", 2010 },
                    { 8, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Grant Fritchey", "978-1430248637", "SQL Server Query Performance Tuning", 2014 },
                    { 9, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "Martin Kleppmann", "978-1449373320", "Designing Data-Intensive Applications", 2017 },
                    { 10, new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "Martin Fowler", "978-0134757599", "Refactoring", 2018 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
