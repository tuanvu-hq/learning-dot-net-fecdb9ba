using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ContractsManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Countries",
                columns: new[] { "CountryID", "CountryName" },
                values: new object[,]
                {
                    { new Guid("569d0f34-2e7d-4f6b-8b39-8c7c9e0d9f3a"), "Norway" },
                    { new Guid("67176e5f-e311-470e-85a0-692b4520a88b"), "United States" },
                    { new Guid("a1b2c3d4-e5f6-47a8-b9c0-d1e2f3a4b5c6"), "Japan" },
                    { new Guid("de305d54-75b4-4314-8a85-3e7e623593d6"), "Australia" },
                    { new Guid("f79069e0-6b8e-4a4a-8a1c-4b7c9598c29e"), "Brazil" }
                });

            migrationBuilder.InsertData(
                table: "People",
                columns: new[] { "PersonID", "Address", "CountryID", "DateOfBirth", "Email", "Gender", "PersonName", "ReceiveNewsLetters" },
                values: new object[,]
                {
                    { new Guid("1739f67a-e490-449e-990a-66914560ea54"), "George St 101", new Guid("de305d54-75b4-4314-8a85-3e7e623593d6"), new DateTime(1987, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "oliver.s@outback.au", "Male", "Oliver Smith", true },
                    { new Guid("4e7c3b9a-72d1-4b7e-9f3a-225916f84812"), "Calle Mayor 12", new Guid("f79069e0-6b8e-4a4a-8a1c-4b7c9598c29e"), new DateTime(1995, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "elena.rod@madrid.es", "Female", "Elena Rodriguez", true },
                    { new Guid("82af5641-6924-4d8e-b12a-3309a471c56b"), "Vesterbrogade 4", new Guid("569d0f34-2e7d-4f6b-8b39-8c7c9e0d9f3a"), new DateTime(1982, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "lars.n@nordic.com", "Male", "Lars Nielsen", false },
                    { new Guid("c20498db-4177-4a11-bc84-399081e64627"), "Nathan Road 45", new Guid("a1b2c3d4-e5f6-47a8-b9c0-d1e2f3a4b5c6"), new DateTime(1990, 3, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "mei.chen@tech-hk.com", "Female", "Mei Chen", true },
                    { new Guid("f29db42a-5a3d-4c3d-8e4a-8812739a4b8c"), "Zamalek Island", new Guid("67176e5f-e311-470e-85a0-692b4520a88b"), new DateTime(1993, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "zahra.m@cairo.eg", "Female", "Zahra Mansour", false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "PersonID",
                keyValue: new Guid("1739f67a-e490-449e-990a-66914560ea54"));

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "PersonID",
                keyValue: new Guid("4e7c3b9a-72d1-4b7e-9f3a-225916f84812"));

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "PersonID",
                keyValue: new Guid("82af5641-6924-4d8e-b12a-3309a471c56b"));

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "PersonID",
                keyValue: new Guid("c20498db-4177-4a11-bc84-399081e64627"));

            migrationBuilder.DeleteData(
                table: "People",
                keyColumn: "PersonID",
                keyValue: new Guid("f29db42a-5a3d-4c3d-8e4a-8812739a4b8c"));

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "CountryID",
                keyValue: new Guid("569d0f34-2e7d-4f6b-8b39-8c7c9e0d9f3a"));

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "CountryID",
                keyValue: new Guid("67176e5f-e311-470e-85a0-692b4520a88b"));

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "CountryID",
                keyValue: new Guid("a1b2c3d4-e5f6-47a8-b9c0-d1e2f3a4b5c6"));

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "CountryID",
                keyValue: new Guid("de305d54-75b4-4314-8a85-3e7e623593d6"));

            migrationBuilder.DeleteData(
                table: "Countries",
                keyColumn: "CountryID",
                keyValue: new Guid("f79069e0-6b8e-4a4a-8a1c-4b7c9598c29e"));
        }
    }
}
