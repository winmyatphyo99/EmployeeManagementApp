using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagementApp.Migrations
{
    /// <inheritdoc />
    public partial class FixDocumentTypeIdType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalsUserMatrixs_SystemCodeDetails_DocumentTypeId1",
                table: "ApprovalsUserMatrixs");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalsUserMatrixs_DocumentTypeId1",
                table: "ApprovalsUserMatrixs");

            migrationBuilder.DropColumn(
                name: "DocumentTypeId1",
                table: "ApprovalsUserMatrixs");

            migrationBuilder.AlterColumn<int>(
                name: "DocumentTypeId",
                table: "ApprovalsUserMatrixs",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalsUserMatrixs_DocumentTypeId",
                table: "ApprovalsUserMatrixs",
                column: "DocumentTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalsUserMatrixs_SystemCodeDetails_DocumentTypeId",
                table: "ApprovalsUserMatrixs",
                column: "DocumentTypeId",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalsUserMatrixs_SystemCodeDetails_DocumentTypeId",
                table: "ApprovalsUserMatrixs");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalsUserMatrixs_DocumentTypeId",
                table: "ApprovalsUserMatrixs");

            migrationBuilder.AlterColumn<string>(
                name: "DocumentTypeId",
                table: "ApprovalsUserMatrixs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DocumentTypeId1",
                table: "ApprovalsUserMatrixs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalsUserMatrixs_DocumentTypeId1",
                table: "ApprovalsUserMatrixs",
                column: "DocumentTypeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalsUserMatrixs_SystemCodeDetails_DocumentTypeId1",
                table: "ApprovalsUserMatrixs",
                column: "DocumentTypeId1",
                principalTable: "SystemCodeDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
