using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemovedCategoryNameFromAsset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoryName",
                table: "Assets");

            migrationBuilder.CreateIndex(
                name: "IX_QRCodes_AssetId",
                table: "QRCodes",
                column: "AssetId");

            migrationBuilder.Sql("DELETE FROM QRCodes WHERE AssetId NOT IN (SELECT AssetId FROM Assets)");

            migrationBuilder.AddForeignKey(
                name: "FK_QRCodes_Assets_AssetId",
                table: "QRCodes",
                column: "AssetId",
                principalTable: "Assets",
                principalColumn: "AssetId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QRCodes_Assets_AssetId",
                table: "QRCodes");

            migrationBuilder.DropIndex(
                name: "IX_QRCodes_AssetId",
                table: "QRCodes");

            migrationBuilder.AddColumn<string>(
                name: "CategoryName",
                table: "Assets",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
