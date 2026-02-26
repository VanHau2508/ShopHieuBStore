using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop_HieuBStore.Migrations
{
    /// <inheritdoc />
    public partial class AddUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "SANPHAM");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "SANPHAM",
                newName: "DonGia");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "SANPHAM",
                newName: "TenSP");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "SANPHAM",
                newName: "HinhAnh");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "SANPHAM",
                newName: "MoTa");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "SANPHAM",
                newName: "MaSP");

            migrationBuilder.AlterColumn<string>(
                name: "TenSP",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "HinhAnh",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MoTa",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaLoai",
                table: "SANPHAM",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "LOAISP",
                columns: table => new
                {
                    MaLoai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LOAISP", x => x.MaLoai);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SANPHAM_MaLoai",
                table: "SANPHAM",
                column: "MaLoai");

            migrationBuilder.AddForeignKey(
                name: "FK_SANPHAM_LOAISP_MaLoai",
                table: "SANPHAM",
                column: "MaLoai",
                principalTable: "LOAISP",
                principalColumn: "MaLoai",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SANPHAM_LOAISP_MaLoai",
                table: "SANPHAM");

            migrationBuilder.DropTable(
                name: "LOAISP");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_SANPHAM_MaLoai",
                table: "SANPHAM");

            migrationBuilder.DropColumn(
                name: "MaLoai",
                table: "SANPHAM");

            migrationBuilder.RenameColumn(
                name: "TenSP",
                table: "SANPHAM",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "MoTa",
                table: "SANPHAM",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "HinhAnh",
                table: "SANPHAM",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "DonGia",
                table: "SANPHAM",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "MaSP",
                table: "SANPHAM",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ImageUrl",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "SANPHAM",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
