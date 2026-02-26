using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop_HieuBStore.Migrations
{
    /// <inheritdoc />
    public partial class AddDonGiaToGioHang : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_KhachHangs",
                table: "KhachHangs");

            migrationBuilder.RenameTable(
                name: "KhachHangs",
                newName: "KHACHHANG");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KHACHHANG",
                table: "KHACHHANG",
                column: "MaKhachHang");

            migrationBuilder.CreateTable(
                name: "GIOHANG",
                columns: table => new
                {
                    MaGH = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKhachHang = table.Column<int>(type: "int", nullable: false),
                    MaSP = table.Column<int>(type: "int", nullable: false),
                    TenSP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MaLoai = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    DonGia = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NgayThem = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GIOHANG", x => x.MaGH);
                    table.ForeignKey(
                        name: "FK_GIOHANG_KHACHHANG_MaKhachHang",
                        column: x => x.MaKhachHang,
                        principalTable: "KHACHHANG",
                        principalColumn: "MaKhachHang",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GIOHANG_LOAISP_MaLoai",
                        column: x => x.MaLoai,
                        principalTable: "LOAISP",
                        principalColumn: "MaLoai",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GIOHANG_SANPHAM_MaSP",
                        column: x => x.MaSP,
                        principalTable: "SANPHAM",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GIOHANG_MaKhachHang",
                table: "GIOHANG",
                column: "MaKhachHang");

            migrationBuilder.CreateIndex(
                name: "IX_GIOHANG_MaLoai",
                table: "GIOHANG",
                column: "MaLoai");

            migrationBuilder.CreateIndex(
                name: "IX_GIOHANG_MaSP",
                table: "GIOHANG",
                column: "MaSP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GIOHANG");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KHACHHANG",
                table: "KHACHHANG");

            migrationBuilder.RenameTable(
                name: "KHACHHANG",
                newName: "KhachHangs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KhachHangs",
                table: "KhachHangs",
                column: "MaKhachHang");
        }
    }
}
