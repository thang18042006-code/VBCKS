using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HeThongVanBangSo.Migrations
{
    /// <inheritdoc />
    public partial class AddCmsContentTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ThongBao",
                columns: table => new
                {
                    MaThongBao = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TomTat = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TepDinhKem = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    NgayDang = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NguoiDang = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HienThi = table.Column<bool>(type: "bit", nullable: false),
                    LuotXem = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThongBao", x => x.MaThongBao);
                });

            migrationBuilder.CreateTable(
                name: "VanBanQPPL",
                columns: table => new
                {
                    MaVanBan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SoHieu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TenVanBan = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CoQuanBanHanh = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LoaiVanBan = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgayBanHanh = table.Column<DateTime>(type: "date", nullable: false),
                    NgayHieuLuc = table.Column<DateTime>(type: "date", nullable: true),
                    TrichYeu = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DuongDanFilePdf = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    HienThi = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VanBanQPPL", x => x.MaVanBan);
                });

            migrationBuilder.CreateTable(
                name: "VideoHuongDan",
                columns: table => new
                {
                    MaVideo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UrlVideo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    HinhDaiDien = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ThoiLuong = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    NgayDang = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HienThi = table.Column<bool>(type: "bit", nullable: false),
                    LuotXem = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoHuongDan", x => x.MaVideo);
                });

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8372));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8387));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 3,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8390));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 4,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8393));

            migrationBuilder.InsertData(
                table: "ThongBao",
                columns: new[] { "MaThongBao", "HienThi", "LuotXem", "NgayDang", "NguoiDang", "NoiDung", "TepDinhKem", "TieuDe", "TomTat" },
                values: new object[,]
                {
                    { 1, true, 1250, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ban Quản Trị Hệ Thống", "Thực hiện Quyết định chuyển đổi số quốc gia, hệ thống VBCC cho phép liên thông và xác thực dữ liệu văn bằng số giữa các cơ sở giáo dục đại học và các cơ quan, đơn vị trên phạm vi toàn quốc...", null, "Triển khai liên thông cơ sở dữ liệu văn bằng chứng chỉ toàn quốc", "Bộ Giáo dục và Đào tạo chính thức kích hoạt hệ thống đồng bộ văn bằng điện tử." },
                    { 2, true, 890, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cục Công Nghệ Thông Tin", "Nhằm đảm bảo an toàn thông tin và chống làm giả văn bằng, các đơn vị phát hành văn bằng chứng chỉ cần tạo và đăng ký cặp khóa ký số điện tử RSA 2048-bit trên hệ thống quản lý...", null, "Hướng dẫn chuẩn hóa quy trình cấp phát văn bằng và tích hợp chữ ký số RSA", "Các trường và viện nghiên cứu thành viên tiến hành cập nhật cặp khóa RSA và mẫu văn bằng chuẩn." }
                });

            migrationBuilder.InsertData(
                table: "VanBanQPPL",
                columns: new[] { "MaVanBan", "CoQuanBanHanh", "DuongDanFilePdf", "HienThi", "LoaiVanBan", "NgayBanHanh", "NgayHieuLuc", "NgayTao", "SoHieu", "TenVanBan", "TrichYeu" },
                values: new object[,]
                {
                    { 1, "Bộ Giáo dục và Đào tạo", null, true, "Thông tư", new DateTime(2019, 11, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8787), "21/2019/TT-BGDĐT", "Ban hành Quy chế quản lý bằng tốt nghiệp trung học cơ sở, bằng tốt nghiệp trung học phổ thông, bằng tốt nghiệp trung cấp sư phạm, bằng tốt nghiệp cao đẳng sư phạm, văn bằng giáo dục đại học và chứng chỉ của hệ thống giáo dục quốc dân", "Quy định chi tiết về việc cấp phát, quản lý, chỉnh sửa, thu hồi và hủy bỏ văn bằng chứng chỉ..." },
                    { 2, "Chính phủ", null, true, "Nghị định", new DateTime(2018, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2018, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8800), "130/2018/NĐ-CP", "Quy định chi tiết thi hành Luật Giao dịch điện tử về chữ ký số và dịch vụ chứng thực chữ ký số", "Quy định nguyên tắc sử dụng chữ ký số và giá trị pháp lý của chữ ký số điện tử trong các văn bản giao dịch hành chính..." }
                });

            migrationBuilder.InsertData(
                table: "VideoHuongDan",
                columns: new[] { "MaVideo", "HienThi", "HinhDaiDien", "LuotXem", "MoTa", "NgayDang", "ThoiLuong", "TieuDe", "UrlVideo" },
                values: new object[,]
                {
                    { 1, true, null, 3400, "Video clip hướng dẫn người dân, doanh nghiệp tra cứu tính hợp lệ của văn bằng chứng chỉ thông qua tệp tin hoặc mã băm SHA-256.", new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "04:15", "Hướng dẫn tra cứu và đối soát mã băm SHA-256 trên cổng VBCC", "https://www.youtube.com/embed/dQw4w9WgXcQ" },
                    { 2, true, null, 2150, "Hướng dẫn chi tiết dành cho cán bộ phụ trách đào tạo tại các trường đại học thực hiện ký số và phát hành văn bằng.", new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "06:45", "Quy trình lập hồ sơ, phê duyệt và ký số văn bằng điện tử", "https://www.youtube.com/embed/dQw4w9WgXcQ" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ThongBao");

            migrationBuilder.DropTable(
                name: "VanBanQPPL");

            migrationBuilder.DropTable(
                name: "VideoHuongDan");

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2984));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2990));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 3,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2992));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 4,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 12, 29, 707, DateTimeKind.Utc).AddTicks(2995));
        }
    }
}
