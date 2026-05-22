using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagementApp.Migrations
{
    /// <inheritdoc />
    public partial class FixedAssetsDetailsfixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_CategoryId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_StatusId",
                table: "FixedAssets");

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "FixedAssets",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_CategoryId",
                table: "FixedAssets",
                column: "CategoryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_StatusId",
                table: "FixedAssets",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_CategoryId",
                table: "FixedAssets");

            migrationBuilder.DropForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_StatusId",
                table: "FixedAssets");

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "FixedAssets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_CategoryId",
                table: "FixedAssets",
                column: "CategoryId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FixedAssets_SystemCodeDetails_StatusId",
                table: "FixedAssets",
                column: "StatusId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
