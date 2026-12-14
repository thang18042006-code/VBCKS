using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using HeThongVanBangSo.Data;

#nullable disable

namespace HeThongVanBangSo.Migrations
{
    /// <summary>
    /// Thêm bảng HoSoTotNghiep + cột YeuCauCapPhats.MaHoSo và chuyển dữ liệu cũ sang.
    /// Nếu bạn đã chạy script SQL/01_NangCap_HoSoTotNghiep.sql thì script đã ghi sẵn migration này
    /// vào __EFMigrationsHistory nên EF sẽ bỏ qua, không chạy lại.
    /// </summary>
    [DbContext(typeof(HeThongVanBangDbContext))]
    [Migration("20261004100000_AddHoSoTotNghiep")]
    public partial class AddHoSoTotNghiep : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "MaHoSo",
                table: "YeuCauCapPhats",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "HoSoTotNghiep",
                columns: table => new
                {
                    MaHoSo = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNguoiNhan = table.Column<long>(type: "bigint", nullable: false),
                    MaDonVi = table.Column<int>(type: "int", nullable: false),
                    TenVanBang = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    XepLoai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NamTotNghiep = table.Column<int>(type: "int", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoTotNghiep", x => x.MaHoSo);
                    table.ForeignKey(
                        name: "FK_HoSoTotNghiep_DonViPhatHanh_MaDonVi",
                        column: x => x.MaDonVi,
                        principalTable: "DonViPhatHanh",
                        principalColumn: "MaDonVi",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoTotNghiep_NguoiNhan_MaNguoiNhan",
                        column: x => x.MaNguoiNhan,
                        principalTable: "NguoiNhan",
                        principalColumn: "MaNguoiNhan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_HoSoTotNghiep_NguoiNhan_DonVi_VanBang",
                table: "HoSoTotNghiep",
                columns: new[] { "MaNguoiNhan", "MaDonVi", "TenVanBang" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HoSoTotNghiep_MaDonVi",
                table: "HoSoTotNghiep",
                column: "MaDonVi");

            migrationBuilder.CreateIndex(
                name: "IX_YeuCauCapPhats_MaHoSo",
                table: "YeuCauCapPhats",
                column: "MaHoSo");

            migrationBuilder.AddForeignKey(
                name: "FK_YeuCauCapPhats_HoSoTotNghiep_MaHoSo",
                table: "YeuCauCapPhats",
                column: "MaHoSo",
                principalTable: "HoSoTotNghiep",
                principalColumn: "MaHoSo",
                onDelete: ReferentialAction.Restrict);

            // ===== Chuyển dữ liệu cũ =====
            // 1) Từ các văn bằng đã cấp
            migrationBuilder.Sql(@"
                ;WITH VB AS (
                    SELECT v.MaNguoiNhan, v.MaDonVi, LTRIM(RTRIM(v.TenVanBang)) AS TenVanBang, v.XepLoai,
                           COALESCE(v.NamTotNghiep, YEAR(v.NgayCap)) AS NamTotNghiep,
                           ROW_NUMBER() OVER (PARTITION BY v.MaNguoiNhan, v.MaDonVi, LTRIM(RTRIM(v.TenVanBang)) ORDER BY v.MaVanBang DESC) AS rn
                    FROM VanBangChungChi v WHERE LTRIM(RTRIM(v.TenVanBang)) <> N''
                )
                INSERT INTO HoSoTotNghiep (MaNguoiNhan, MaDonVi, TenVanBang, XepLoai, NamTotNghiep, TrangThai, NgayTao)
                SELECT vb.MaNguoiNhan, vb.MaDonVi, vb.TenVanBang, COALESCE(vb.XepLoai, nn.XepLoai),
                       COALESCE(vb.NamTotNghiep, nn.NamTotNghiep), 1, SYSUTCDATETIME()
                FROM VB vb JOIN NguoiNhan nn ON nn.MaNguoiNhan = vb.MaNguoiNhan
                WHERE vb.rn = 1;");

            // 2) Từ các yêu cầu đã duyệt (khớp CCCD)
            migrationBuilder.Sql(@"
                ;WITH YC AS (
                    SELECT nn.MaNguoiNhan, y.MaDonVi, LTRIM(RTRIM(y.TenVanBang)) AS TenVanBang, y.XepLoai, y.NamTotNghiep,
                           ROW_NUMBER() OVER (PARTITION BY nn.MaNguoiNhan, y.MaDonVi, LTRIM(RTRIM(y.TenVanBang)) ORDER BY y.MaYeuCau DESC) AS rn
                    FROM YeuCauCapPhats y JOIN NguoiNhan nn ON nn.SoCCCD = y.SoCCCD
                    WHERE y.TrangThai = N'DA_DUYET' AND LTRIM(RTRIM(y.TenVanBang)) <> N''
                )
                INSERT INTO HoSoTotNghiep (MaNguoiNhan, MaDonVi, TenVanBang, XepLoai, NamTotNghiep, TrangThai, NgayTao)
                SELECT yc.MaNguoiNhan, yc.MaDonVi, yc.TenVanBang, COALESCE(yc.XepLoai, nn.XepLoai),
                       COALESCE(yc.NamTotNghiep, nn.NamTotNghiep), 1, SYSUTCDATETIME()
                FROM YC yc JOIN NguoiNhan nn ON nn.MaNguoiNhan = yc.MaNguoiNhan
                WHERE yc.rn = 1
                  AND NOT EXISTS (SELECT 1 FROM HoSoTotNghiep h WHERE h.MaNguoiNhan = yc.MaNguoiNhan
                                  AND h.MaDonVi = yc.MaDonVi AND h.TenVanBang = yc.TenVanBang);");

            // 3) Bổ sung xếp loại / năm còn thiếu
            migrationBuilder.Sql(@"
                UPDATE h SET h.XepLoai = COALESCE(h.XepLoai, nn.XepLoai),
                             h.NamTotNghiep = COALESCE(h.NamTotNghiep, nn.NamTotNghiep)
                FROM HoSoTotNghiep h JOIN NguoiNhan nn ON nn.MaNguoiNhan = h.MaNguoiNhan;");

            // 4) Gắn yêu cầu cũ vào hồ sơ
            migrationBuilder.Sql(@"
                UPDATE y SET y.MaHoSo = h.MaHoSo
                FROM YeuCauCapPhats y
                JOIN NguoiNhan nn ON nn.SoCCCD = y.SoCCCD
                JOIN HoSoTotNghiep h ON h.MaNguoiNhan = nn.MaNguoiNhan AND h.MaDonVi = y.MaDonVi
                                    AND h.TenVanBang = LTRIM(RTRIM(y.TenVanBang))
                WHERE y.MaHoSo IS NULL;");

            // 5) Email rỗng -> email tài khoản
            migrationBuilder.Sql(@"
                UPDATE y SET y.Email = LEFT(u.Email, 100)
                FROM YeuCauCapPhats y JOIN AspNetUsers u ON u.Id = y.NguoiDungId
                WHERE (y.Email IS NULL OR LTRIM(RTRIM(y.Email)) = N'') AND u.Email IS NOT NULL;");

            // 6) Đồng bộ họ tên / ngày sinh theo CSDL cho yêu cầu đã gắn hồ sơ
            migrationBuilder.Sql(@"
                UPDATE y SET y.HoTen = nn.HoTen, y.NgaySinh = nn.NgaySinh,
                             y.XepLoai = COALESCE(y.XepLoai, h.XepLoai),
                             y.NamTotNghiep = COALESCE(y.NamTotNghiep, h.NamTotNghiep)
                FROM YeuCauCapPhats y
                JOIN HoSoTotNghiep h ON h.MaHoSo = y.MaHoSo
                JOIN NguoiNhan nn ON nn.MaNguoiNhan = h.MaNguoiNhan;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_YeuCauCapPhats_HoSoTotNghiep_MaHoSo", table: "YeuCauCapPhats");
            migrationBuilder.DropIndex(name: "IX_YeuCauCapPhats_MaHoSo", table: "YeuCauCapPhats");
            migrationBuilder.DropColumn(name: "MaHoSo", table: "YeuCauCapPhats");
            migrationBuilder.DropTable(name: "HoSoTotNghiep");
        }
    }
}