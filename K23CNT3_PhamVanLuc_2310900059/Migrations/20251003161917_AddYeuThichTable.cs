using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace K23CNT3_PhamVanLuc_2310900059.Migrations
{
    /// <inheritdoc />
    public partial class AddYeuThichTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CTHoaDon_HoaDon_MaHD",
                table: "CTHoaDon");

            migrationBuilder.DropForeignKey(
                name: "FK_CTHoaDon_SanPham_MaSP",
                table: "CTHoaDon");

            migrationBuilder.AlterColumn<string>(
                name: "MaSP",
                table: "CTHoaDon",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "MaHD",
                table: "CTHoaDon",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            //migrationBuilder.CreateTable(
            //    name: "TinTuc",
            //    columns: table => new
            //    {
            //        MaTinTuc = table.Column<int>(type: "int", nullable: false)
            //            .Annotation("SqlServer:Identity", "1, 1"),
            //        TieuDe = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
            //        TomTat = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
            //        NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        HinhAnh = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        NgayDang = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        TacGia = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
            //        LuotXem = table.Column<int>(type: "int", nullable: false),
            //        TrangThai = table.Column<bool>(type: "bit", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TinTuc", x => x.MaTinTuc);
            //    });

            migrationBuilder.CreateTable(
                name: "YeuThich",
                columns: table => new
                {
                    MaYeuThich = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKH = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    MaSP = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    NgayThem = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YeuThich", x => x.MaYeuThich);
                    table.ForeignKey(
                        name: "FK_YeuThich_KhachHang_MaKH",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_YeuThich_SanPham_MaSP",
                        column: x => x.MaSP,
                        principalTable: "SanPham",
                        principalColumn: "MaSP",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_YeuThich_MaKH_MaSP",
                table: "YeuThich",
                columns: new[] { "MaKH", "MaSP" },
                unique: true,
                filter: "[MaKH] IS NOT NULL AND [MaSP] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_YeuThich_MaSP",
                table: "YeuThich",
                column: "MaSP");

            migrationBuilder.AddForeignKey(
                name: "FK_CTHoaDon_HoaDon_MaHD",
                table: "CTHoaDon",
                column: "MaHD",
                principalTable: "HoaDon",
                principalColumn: "MaHD");

            migrationBuilder.AddForeignKey(
                name: "FK_CTHoaDon_SanPham_MaSP",
                table: "CTHoaDon",
                column: "MaSP",
                principalTable: "SanPham",
                principalColumn: "MaSP");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CTHoaDon_HoaDon_MaHD",
                table: "CTHoaDon");

            migrationBuilder.DropForeignKey(
                name: "FK_CTHoaDon_SanPham_MaSP",
                table: "CTHoaDon");

            //migrationBuilder.DropTable(
            //    name: "TinTuc");

            migrationBuilder.DropTable(
                name: "YeuThich");

            migrationBuilder.AlterColumn<string>(
                name: "MaSP",
                table: "CTHoaDon",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MaHD",
                table: "CTHoaDon",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CTHoaDon_HoaDon_MaHD",
                table: "CTHoaDon",
                column: "MaHD",
                principalTable: "HoaDon",
                principalColumn: "MaHD",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CTHoaDon_SanPham_MaSP",
                table: "CTHoaDon",
                column: "MaSP",
                principalTable: "SanPham",
                principalColumn: "MaSP",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
