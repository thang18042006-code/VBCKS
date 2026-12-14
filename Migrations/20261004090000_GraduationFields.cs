using HeThongVanBangSo.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HeThongVanBangSo.Migrations;

[DbContext(typeof(HeThongVanBangDbContext))]
[Migration("20261004090000_GraduationFields")]
public class GraduationFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var table in new[] { "NguoiNhan", "VanBangChungChi", "YeuCauCapPhats" })
        {
            migrationBuilder.Sql($"""
                IF COL_LENGTH('dbo.{table}', 'XepLoai') IS NULL
                    ALTER TABLE [dbo].[{table}] ADD [XepLoai] nvarchar(50) NULL;
                IF COL_LENGTH('dbo.{table}', 'NamTotNghiep') IS NULL
                    ALTER TABLE [dbo].[{table}] ADD [NamTotNghiep] int NULL;
                """);
        }
    }

    // Các cột này có thể đã có dữ liệu từ bản cài đặt SQL thủ công.
    protected override void Down(MigrationBuilder migrationBuilder) { }
}
