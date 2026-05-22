using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagementApp.Migrations
{
    /// <inheritdoc />
    public partial class DesignationChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "Destinations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "Destinations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "ModifiedById",
                table: "Destinations",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedOn",
                table: "Destinations",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_CreatedById",
                table: "Destinations",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_Destinations_ModifiedById",
                table: "Destinations",
                column: "ModifiedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Destinations_AspNetUsers_CreatedById",
                table: "Destinations",
                column: "CreatedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Destinations_AspNetUsers_ModifiedById",
                table: "Destinations",
                column: "ModifiedById",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Destinations_AspNetUsers_CreatedById",
                table: "Destinations");

            migrationBuilder.DropForeignKey(
                name: "FK_Destinations_AspNetUsers_ModifiedById",
                table: "Destinations");

            migrationBuilder.DropIndex(
                name: "IX_Destinations_CreatedById",
                table: "Destinations");

            migrationBuilder.DropIndex(
                name: "IX_Destinations_ModifiedById",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "ModifiedById",
                table: "Destinations");

            migrationBuilder.DropColumn(
                name: "ModifiedOn",
                table: "Destinations");
        }
    }
}
