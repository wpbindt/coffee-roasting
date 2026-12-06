using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoffeeRoasting.Backend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBeanToRoast : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "BeanId",
                table: "Roasts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Roasts_BeanId",
                table: "Roasts",
                column: "BeanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roasts_Beans_BeanId",
                table: "Roasts",
                column: "BeanId",
                principalTable: "Beans",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roasts_Beans_BeanId",
                table: "Roasts");

            migrationBuilder.DropIndex(
                name: "IX_Roasts_BeanId",
                table: "Roasts");

            migrationBuilder.DropColumn(
                name: "BeanId",
                table: "Roasts");
        }
    }
}
