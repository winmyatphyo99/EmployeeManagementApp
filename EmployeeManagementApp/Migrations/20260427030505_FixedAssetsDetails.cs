using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmployeeManagementApp.Migrations
{
    public partial class FixedAssetsDetails : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FixedAssets",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    AssetNo = table.Column<string>(nullable: false),
                    Description = table.Column<string>(nullable: false),

                    CategoryId = table.Column<int>(nullable: false),
                    StatusId = table.Column<int>(nullable: false),

                    SerialNo = table.Column<string>(nullable: false),
                    Model = table.Column<string>(nullable: false),

                    ResponsibleEmployeeId = table.Column<int>(nullable: false),

                    Photo = table.Column<string>(nullable: true),
                    Notes = table.Column<string>(nullable: true),

                    PurchaseDate = table.Column<DateTime>(nullable: true),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),

                    CreatedById = table.Column<string>(nullable: true),
                    CreatedOn = table.Column<DateTime>(nullable: false),

                    ModifiedById = table.Column<string>(nullable: true),
                    ModifiedOn = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FixedAssets", x => x.Id);

                    // Users
                    table.ForeignKey(
                        name: "FK_FixedAssets_AspNetUsers_CreatedById",
                        column: x => x.CreatedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);

                    table.ForeignKey(
                        name: "FK_FixedAssets_AspNetUsers_ModifiedById",
                        column: x => x.ModifiedById,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);

                    // Employee (Cascade OK)
                    table.ForeignKey(
                        name: "FK_FixedAssets_Employees_ResponsibleEmployeeId",
                        column: x => x.ResponsibleEmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);

                    // 🔥 FIXED: Lookup tables (NO CASCADE)
                    table.ForeignKey(
                        name: "FK_FixedAssets_SystemCodeDetails_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);

                    table.ForeignKey(
                        name: "FK_FixedAssets_SystemCodeDetails_StatusId",
                        column: x => x.StatusId,
                        principalTable: "SystemCodeDetails",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_CategoryId",
                table: "FixedAssets",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_StatusId",
                table: "FixedAssets",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_ResponsibleEmployeeId",
                table: "FixedAssets",
                column: "ResponsibleEmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_CreatedById",
                table: "FixedAssets",
                column: "CreatedById");

            migrationBuilder.CreateIndex(
                name: "IX_FixedAssets_ModifiedById",
                table: "FixedAssets",
                column: "ModifiedById");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "FixedAssets");
        }
    }
}