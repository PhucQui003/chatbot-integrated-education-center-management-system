using Microsoft.EntityFrameworkCore.Migrations;

namespace LuanVanTotNghiep.Data.Migrations
{
    public partial class updatetblstudent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StudentID",
                table: "User",
                type: "int",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StudentID",
                table: "User");
        }
    }
}
