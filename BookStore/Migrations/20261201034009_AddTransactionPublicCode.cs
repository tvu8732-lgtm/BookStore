
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations
{
    public partial class AddTransactionPublicCode : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Thêm cột tạm thời cho phép NULL
            migrationBuilder.AddColumn<string>(
                name: "MaGiaoDichCode",
                table: "GiaoDichVis",
                type: "character varying(9)",
                maxLength: 9,
                nullable: true);

            // 2. Cấp mã 9 ký tự cho các giao dịch cũ
            migrationBuilder.Sql(
                """
                UPDATE "GiaoDichVis"
                SET "MaGiaoDichCode" =
                    SUBSTRING(
                        UPPER(MD5(RANDOM()::text || CLOCK_TIMESTAMP()::text || "MaGiaoDich"::text)), 1,9);
                """);

            // 3. Chuyển cột thành NOT NULL
            migrationBuilder.AlterColumn<string>(
                name: "MaGiaoDichCode",
                table: "GiaoDichVis",
                type: "character varying(9)",
                maxLength: 9,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(9)",
                oldMaxLength: 9,
                oldNullable: true);

            // 4. Đảm bảo mã giao dịch không trùng
            migrationBuilder.CreateIndex(
                name: "IX_GiaoDichVis_MaGiaoDichCode",
                table: "GiaoDichVis",
                column: "MaGiaoDichCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GiaoDichVis_MaGiaoDichCode",
                table: "GiaoDichVis");

            migrationBuilder.DropColumn(
                name: "MaGiaoDichCode",
                table: "GiaoDichVis");
        }
    }
}
