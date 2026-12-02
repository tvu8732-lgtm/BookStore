using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookStore.Migrations
{
    /// <inheritdoc />
    public partial class AddCheckoutConfirmationToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaXacNhan",
                table: "DonHangs",
                type: "character varying(32)",
                maxLength: 32,
                nullable: true);

            // Tạo mã xác nhận riêng cho những đơn hàng đã tồn tại
            migrationBuilder.Sql("""
                UPDATE "DonHangs"
                SET "MaXacNhan" = REPLACE(gen_random_uuid()::text, '-', '')
                WHERE "MaXacNhan" IS NULL;
                """);

            // Chuyển cột sang trạng thái NOT NULL
            migrationBuilder.AlterColumn<string>(
                name: "MaXacNhan",
                table: "DonHangs",
                type: "character varying(32)",
                maxLength: 32,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(32)",
                oldMaxLength: 32,
                oldNullable: true);

            // Tạo Unique Index
            migrationBuilder.CreateIndex(
                name: "IX_DonHangs_MaXacNhan",
                table: "DonHangs",
                column: "MaXacNhan",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DonHangs_MaXacNhan",
                table: "DonHangs");

            migrationBuilder.DropColumn(
                name: "MaXacNhan",
                table: "DonHangs");
        }
    }
}
