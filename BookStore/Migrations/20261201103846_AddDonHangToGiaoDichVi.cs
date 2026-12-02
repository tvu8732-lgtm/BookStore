using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddDonHangToGiaoDichVi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaDonHang",
                table: "GiaoDichVis",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDichVis_MaDonHang",
                table: "GiaoDichVis",
                column: "MaDonHang");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoDichVis_DonHangs_MaDonHang",
                table: "GiaoDichVis",
                column: "MaDonHang",
                principalTable: "DonHangs",
                principalColumn: "MaDonHang",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiaoDichVis_DonHangs_MaDonHang",
                table: "GiaoDichVis");

            migrationBuilder.DropIndex(
                name: "IX_GiaoDichVis_MaDonHang",
                table: "GiaoDichVis");

            migrationBuilder.DropColumn(
                name: "MaDonHang",
                table: "GiaoDichVis");
        }
    }
}
