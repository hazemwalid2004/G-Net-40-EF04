using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_Net_40_EF04.Migrations
{
    /// <inheritdoc />
    public partial class seedingBranchAndManager : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[] { 1234, "nasr ciry", "Main Branch", "01054672138" });

            migrationBuilder.InsertData(
                table: "managers",
                columns: new[] { "Id", "BranchId", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[] { 1, 1234, "mohamed@gmail.com", "mohamed ahmed", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01054512347" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: 1234);
        }
    }
}
