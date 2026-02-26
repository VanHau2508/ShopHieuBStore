using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop_HieuBStore.Migrations
{
    /// <inheritdoc />
    public partial class RemovePasswordColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Username",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "KHACHHANG");

            migrationBuilder.RenameColumn(
                name: "Password",
                table: "KHACHHANG",
                newName: "Tendangnhap");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "KHACHHANG",
                newName: "MaKhachHang");

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "KHACHHANG",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DienThoai",
                table: "KHACHHANG",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "KHACHHANG",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HoTen",
                table: "KHACHHANG",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Matkhau",
                table: "KHACHHANG",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Namsinh",
                table: "KHACHHANG",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_KHACHHANG",
                table: "KHACHHANG",
                column: "MaKhachHang");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_KHACHHANG",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "DienThoai",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "HoTen",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "Matkhau",
                table: "KHACHHANG");

            migrationBuilder.DropColumn(
                name: "Namsinh",
                table: "KHACHHANG");

            migrationBuilder.RenameTable(
                name: "KHACHHANG",
                newName: "Users");

            migrationBuilder.RenameColumn(
                name: "Tendangnhap",
                table: "Users",
                newName: "Password");

            migrationBuilder.RenameColumn(
                name: "MaKhachHang",
                table: "Users",
                newName: "Id");

            migrationBuilder.AddColumn<string>(
                name: "Username",
                table: "Users",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");
        }
    }
}
