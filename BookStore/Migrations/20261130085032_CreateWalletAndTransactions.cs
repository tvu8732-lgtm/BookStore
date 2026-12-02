using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace BookStore.Migrations
{
    /// <inheritdoc />
    public partial class CreateWalletAndTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiaChiNhanHang",
                table: "AspNetUsers",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ViTiens",
                columns: table => new
                {
                    MaVi = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    SoDu = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViTiens", x => x.MaVi);
                    table.ForeignKey(
                        name: "FK_ViTiens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiaoDichVis",
                columns: table => new
                {
                    MaGiaoDich = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MaVi = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: false),
                    LoaiGiaoDich = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    SoTien = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    SoDuTruoc = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    SoDuSau = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    MoTa = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    NgayGiaoDich = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoDichVis", x => x.MaGiaoDich);
                    table.ForeignKey(
                        name: "FK_GiaoDichVis_ViTiens_MaVi",
                        column: x => x.MaVi,
                        principalTable: "ViTiens",
                        principalColumn: "MaVi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiaoDichVis_MaVi",
                table: "GiaoDichVis",
                column: "MaVi");

            migrationBuilder.CreateIndex(
                name: "IX_ViTiens_UserId",
                table: "ViTiens",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GiaoDichVis");

            migrationBuilder.DropTable(
                name: "ViTiens");

            migrationBuilder.DropColumn(
                name: "DiaChiNhanHang",
                table: "AspNetUsers");
        }
    }
}
