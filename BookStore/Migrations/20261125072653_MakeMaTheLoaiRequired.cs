using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations
{
    /// <inheritdoc />
    public partial class MakeMaTheLoaiRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sachs_TheLoais_MaTheLoai",
                table: "Sachs");

            migrationBuilder.AlterColumn<int>(
                name: "MaTheLoai",
                table: "Sachs",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Sachs_TheLoais_MaTheLoai",
                table: "Sachs",
                column: "MaTheLoai",
                principalTable: "TheLoais",
                principalColumn: "MaTheLoai",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Sachs_TheLoais_MaTheLoai",
                table: "Sachs");

            migrationBuilder.AlterColumn<int>(
                name: "MaTheLoai",
                table: "Sachs",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Sachs_TheLoais_MaTheLoai",
                table: "Sachs",
                column: "MaTheLoai",
                principalTable: "TheLoais",
                principalColumn: "MaTheLoai");
        }
    }
}
