using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HeThongVanBangSo.Migrations
{
    /// <inheritdoc />
    public partial class AddMauVanBangTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaMau",
                table: "VanBangChungChi",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MauVanBang",
                columns: table => new
                {
                    MaMau = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaDonVi = table.Column<int>(type: "int", nullable: false),
                    TenMau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TenVanBang = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DuongDanFileMauWord = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DuongDanFileMauPdf = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MauVanBang", x => x.MaMau);
                    table.ForeignKey(
                        name: "FK_MauVanBang_DonViPhatHanh_MaDonVi",
                        column: x => x.MaDonVi,
                        principalTable: "DonViPhatHanh",
                        principalColumn: "MaDonVi",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "KhoaKySo",
                keyColumn: "MaKhoa",
                keyValue: 101,
                columns: new[] { "PrivateKeyMaHoa", "PublicKeyText" },
                values: new object[] { "GENERATE_ON_FIRST_RUN", "GENERATE_ON_FIRST_RUN" });

            migrationBuilder.UpdateData(
                table: "KhoaKySo",
                keyColumn: "MaKhoa",
                keyValue: 102,
                columns: new[] { "PrivateKeyMaHoa", "PublicKeyText" },
                values: new object[] { "GENERATE_ON_FIRST_RUN", "GENERATE_ON_FIRST_RUN" });

            migrationBuilder.InsertData(
                table: "MauVanBang",
                columns: new[] { "MaMau", "DuongDanFileMauPdf", "DuongDanFileMauWord", "MaDonVi", "MoTa", "NgayTao", "TenMau", "TenVanBang", "TrangThai" },
                values: new object[,]
                {
                    { 1, "", "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", 101, null, new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2984), "Mẫu Bằng Cử nhân CNTT", "Bằng Cử nhân Công nghệ thông tin", true },
                    { 2, "", "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", 101, null, new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2990), "Mẫu Bằng Kỹ thuật phần mềm", "Bằng Cử nhân Kỹ thuật phần mềm", true },
                    { 3, "", "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", 102, null, new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2992), "Mẫu Bằng Kỹ sư Cơ khí", "Bằng Kỹ sư Cơ khí", true },
                    { 4, "", "/Uploads/Templates/Word/Mau_Van_Bang_Chuan.docx", 102, null, new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2995), "Mẫu Bằng Kỹ sư Điện tử", "Bằng Kỹ sư Điện tử - Viễn thông", true }
                });

            migrationBuilder.UpdateData(
                table: "VanBangChungChi",
                keyColumn: "MaVanBang",
                keyValue: 101L,
                column: "MaMau",
                value: null);

            migrationBuilder.UpdateData(
                table: "VanBangChungChi",
                keyColumn: "MaVanBang",
                keyValue: 102L,
                column: "MaMau",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_VanBangChungChi_MaMau",
                table: "VanBangChungChi",
                column: "MaMau");

            migrationBuilder.CreateIndex(
                name: "IX_MauVanBang_MaDonVi",
                table: "MauVanBang",
                column: "MaDonVi");

            migrationBuilder.AddForeignKey(
                name: "FK_VanBangChungChi_MauVanBang_MaMau",
                table: "VanBangChungChi",
                column: "MaMau",
                principalTable: "MauVanBang",
                principalColumn: "MaMau",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VanBangChungChi_MauVanBang_MaMau",
                table: "VanBangChungChi");

            migrationBuilder.DropTable(
                name: "MauVanBang");

            migrationBuilder.DropIndex(
                name: "IX_VanBangChungChi_MaMau",
                table: "VanBangChungChi");

            migrationBuilder.DropColumn(
                name: "MaMau",
                table: "VanBangChungChi");

            migrationBuilder.UpdateData(
                table: "KhoaKySo",
                keyColumn: "MaKhoa",
                keyValue: 101,
                columns: new[] { "PrivateKeyMaHoa", "PublicKeyText" },
                values: new object[] { "sample-private-key-uit", "sample-public-key-uit" });

            migrationBuilder.UpdateData(
                table: "KhoaKySo",
                keyColumn: "MaKhoa",
                keyValue: 102,
                columns: new[] { "PrivateKeyMaHoa", "PublicKeyText" },
                values: new object[] { "sample-private-key-hcmut", "sample-public-key-hcmut" });
        }
    }
}
