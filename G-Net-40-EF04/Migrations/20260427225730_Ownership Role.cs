using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_Net_40_EF04.Migrations
{
    /// <inheritdoc />
    public partial class OwnershipRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerShipRole",
                table: "accounts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerShipRole",
                table: "accounts");
        }
    }
}
