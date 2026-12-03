using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NationalBankManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "BR001", "Downtown, Cairo, Egypt", "Main Branch", "029876543" },
                    { "BR002", "Raml Station, Alexandria, Egypt", "Alexandria Branch", "031234567" }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "BR001", "ahmed.hassan@nationalbank.local", "Ahmed Hassan", new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01011112222" },
                    { 2, "BR002", "mona.adel@nationalbank.local", "Mona Adel", new DateTime(2023, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01033334444" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "BR001");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "BR002");
        }
    }
}
