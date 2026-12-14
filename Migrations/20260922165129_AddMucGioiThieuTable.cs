using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HeThongVanBangSo.Migrations
{
    /// <inheritdoc />
    public partial class AddMucGioiThieuTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MucGioiThieu",
                columns: table => new
                {
                    MaMuc = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TieuDe = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NoiDung = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MucGioiThieu", x => x.MaMuc);
                });

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 51, 27, 411, DateTimeKind.Utc).AddTicks(1540));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 51, 27, 411, DateTimeKind.Utc).AddTicks(1551));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 3,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 51, 27, 411, DateTimeKind.Utc).AddTicks(1555));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 4,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 51, 27, 411, DateTimeKind.Utc).AddTicks(1558));

            migrationBuilder.InsertData(
                table: "MucGioiThieu",
                columns: new[] { "MaMuc", "IconClass", "NgayCapNhat", "NoiDung", "ThuTu", "TieuDe", "TrangThai" },
                values: new object[,]
                {
                    { 1, "bi-info-circle", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hệ thống Quản lý Văn bằng Chứng chỉ (VBCC) được xây dựng nhằm thiết lập một cơ sở dữ liệu tập trung, chính thống và minh bạch, giúp kết nối toàn diện giữa Bộ Giáo dục & Đào tạo, các cơ sở giáo dục đại học, trường cao đẳng, sinh viên và các nhà tuyển dụng trên toàn quốc.\n\nHệ thống giải quyết triệt để tình trạng văn bằng giả, sai lệch thông tin và rút ngắn thời gian xác minh hồ sơ từ nhiều tuần xuống chỉ còn vài giây thông qua mã băm toàn vẹn SHA-256 và chữ ký số điện tử RSA 2048-bit.", 1, "1. Mục Đích Và Sứ Mệnh", true },
                    { 2, "bi-shield-lock", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "• Chữ ký số RSA tiêu chuẩn quốc tế: Mỗi đơn vị phát hành văn bằng sở hữu một cặp khóa mật mã điện tử độc lập. Văn bằng được ký số trực tiếp vào cấu trúc tệp tin PDF bằng iText7 và Bouncy Castle.\n• Mã băm SHA-256 (Secure Hash Algorithm): Mỗi tệp tin văn bằng ban hành được sinh mã băm 64 ký tự duy nhất. Mọi sự thay đổi dù chỉ 1 pixel hoặc 1 ký tự sẽ làm sai lệch mã băm và bị phát hiện tức thì.\n• Quản lý phân quyền theo Đơn vị (Multi-tenancy): Các cơ sở đào tạo tự chủ quản lý danh mục văn bằng, mẫu văn bằng chuẩn và duyệt cấp phát trong phạm vi đơn vị của mình.", 2, "2. Nền Tảng Công Nghệ & An Toàn Dữ Liệu", true },
                    { 3, "bi-file-earmark-check", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "• Luật Giao dịch điện tử số 51/2005/QH11 và Luật sửa đổi số 20/2023/QH15.\n• Nghị định số 130/2018/NĐ-CP của Chính phủ quy định chi tiết thi hành Luật Giao dịch điện tử về chữ ký số.\n• Thông tư số 21/2019/TT-BGDĐT của Bộ trưởng Bộ Giáo dục và Đào tạo ban hành Quy chế quản lý văn bằng, chứng chỉ.", 3, "3. Căn Cứ Pháp Lý", true }
                });

            migrationBuilder.UpdateData(
                table: "VanBanQPPL",
                keyColumn: "MaVanBan",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 51, 27, 411, DateTimeKind.Utc).AddTicks(2085));

            migrationBuilder.UpdateData(
                table: "VanBanQPPL",
                keyColumn: "MaVanBan",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 51, 27, 411, DateTimeKind.Utc).AddTicks(2097));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MucGioiThieu");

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

            migrationBuilder.UpdateData(
                table: "VanBanQPPL",
                keyColumn: "MaVanBan",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8787));

            migrationBuilder.UpdateData(
                table: "VanBanQPPL",
                keyColumn: "MaVanBan",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 9, 22, 16, 45, 46, 457, DateTimeKind.Utc).AddTicks(8800));
        }
    }
}
