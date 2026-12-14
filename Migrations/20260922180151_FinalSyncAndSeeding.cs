using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeThongVanBangSo.Migrations
{
    /// <inheritdoc />
    public partial class FinalSyncAndSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 3,
                column: "NgayTao",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "MauVanBang",
                keyColumn: "MaMau",
                keyValue: 4,
                column: "NgayTao",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "VanBanQPPL",
                keyColumn: "MaVanBan",
                keyValue: 1,
                column: "NgayTao",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "VanBanQPPL",
                keyColumn: "MaVanBan",
                keyValue: 2,
                column: "NgayTao",
                value: new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
