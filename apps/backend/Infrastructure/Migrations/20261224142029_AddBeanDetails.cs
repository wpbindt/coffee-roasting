using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeRoasting.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBeanDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "Beans",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Process",
                table: "Beans",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Variety",
                table: "Beans",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Origin",
                table: "Beans");

            migrationBuilder.DropColumn(
                name: "Process",
                table: "Beans");

            migrationBuilder.DropColumn(
                name: "Variety",
                table: "Beans");
        }
    }
}
