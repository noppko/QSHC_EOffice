using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QSHC_EOffice.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LayoutId",
                table: "RoomBookings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RoomLayouts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LayoutCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LayoutName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LayoutNameEN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IconPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CapacityPercentage = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomLayouts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomLayoutSupports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    LayoutId = table.Column<int>(type: "int", nullable: false),
                    MaxCapacity = table.Column<int>(type: "int", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomLayoutSupports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RoomLayoutSupports_RoomLayouts_LayoutId",
                        column: x => x.LayoutId,
                        principalTable: "RoomLayouts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RoomLayoutSupports_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoomBookings_LayoutId",
                table: "RoomBookings",
                column: "LayoutId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomLayouts_LayoutCode",
                table: "RoomLayouts",
                column: "LayoutCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoomLayoutSupports_LayoutId",
                table: "RoomLayoutSupports",
                column: "LayoutId");

            migrationBuilder.CreateIndex(
                name: "IX_RoomLayoutSupports_RoomId_LayoutId",
                table: "RoomLayoutSupports",
                columns: new[] { "RoomId", "LayoutId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomBookings_RoomLayouts_LayoutId",
                table: "RoomBookings",
                column: "LayoutId",
                principalTable: "RoomLayouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomBookings_RoomLayouts_LayoutId",
                table: "RoomBookings");

            migrationBuilder.DropTable(
                name: "RoomLayoutSupports");

            migrationBuilder.DropTable(
                name: "RoomLayouts");

            migrationBuilder.DropIndex(
                name: "IX_RoomBookings_LayoutId",
                table: "RoomBookings");

            migrationBuilder.DropColumn(
                name: "LayoutId",
                table: "RoomBookings");
        }
    }
}
