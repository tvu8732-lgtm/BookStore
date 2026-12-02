using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddTheLoaiToSach : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaTheLoai",
                table: "Sachs",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sachs_MaTheLoai",
                table: "Sachs",
                column: "MaTheLoai");

            migrationBuilder.AddForeignKey(
                name: "FK_Sachs_TheLoais_MaTheLoai",
                table: "Sachs",
                column: "MaTheLoai",
                principalTable: "TheLoais",
                principalColumn: "MaTheLoai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sachs_TheLoais_MaTheLoai",
                table: "Sachs");

            migrationBuilder.DropIndex(
                name: "IX_Sachs_MaTheLoai",
                table: "Sachs");

            migrationBuilder.DropColumn(
                name: "MaTheLoai",
                table: "Sachs");
        }
    }
}
