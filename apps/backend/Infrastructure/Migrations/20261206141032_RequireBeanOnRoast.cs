using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeRoasting.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RequireBeanOnRoast : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roasts_Beans_BeanId",
                table: "Roasts");

            // Roasts recorded while the bean was optional have no bean to point at.
            // There is nothing to back-fill them with, so they go.
            migrationBuilder.Sql("DELETE FROM Roasts WHERE BeanId IS NULL;");

            migrationBuilder.AlterColumn<Guid>(
                name: "BeanId",
                table: "Roasts",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Roasts_Beans_BeanId",
                table: "Roasts",
                column: "BeanId",
                principalTable: "Beans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roasts_Beans_BeanId",
                table: "Roasts");

            migrationBuilder.AlterColumn<Guid>(
                name: "BeanId",
                table: "Roasts",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddForeignKey(
                name: "FK_Roasts_Beans_BeanId",
                table: "Roasts",
                column: "BeanId",
                principalTable: "Beans",
                principalColumn: "Id");
        }
    }
}
