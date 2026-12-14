using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeThongVanBangSo.Migrations
{
    /// <inheritdoc />
    public partial class StudentAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaSinhVien",
                table: "HoSoTotNghiep",
                type: "nvarchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MaNguoiNhan",
                table: "AspNetUsers",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MaNguoiNhan",
                table: "AspNetUsers",
                column: "MaNguoiNhan",
                unique: true,
                filter: "[MaNguoiNhan] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_NguoiNhan_MaNguoiNhan",
                table: "AspNetUsers",
                column: "MaNguoiNhan",
                principalTable: "NguoiNhan",
                principalColumn: "MaNguoiNhan",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_NguoiNhan_MaNguoiNhan",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_MaNguoiNhan",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "MaSinhVien",
                table: "HoSoTotNghiep");

            migrationBuilder.DropColumn(
                name: "MaNguoiNhan",
                table: "AspNetUsers");
        }
    }
}
