using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeThongVanBangSo.Migrations
{
    /// <inheritdoc />
    public partial class SchoolDirectory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoaiDonVi",
                table: "DonViPhatHanh",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TinhThanh",
                table: "DonViPhatHanh",
                type: "nvarchar(90)",
                maxLength: 90,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaiDonVi",
                table: "DonViPhatHanh");

            migrationBuilder.DropColumn(
                name: "TinhThanh",
                table: "DonViPhatHanh");
        }
    }
}
