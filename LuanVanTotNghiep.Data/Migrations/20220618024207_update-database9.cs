using Microsoft.EntityFrameworkCore.Migrations;

namespace LuanVanTotNghiep.Data.Migrations
{
    public partial class updatedatabase9 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountID",
                table: "Student",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Student_AccountID",
                table: "Student",
                column: "AccountID",
                unique: true,
                filter: "[AccountID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Student_User_AccountID",
                table: "Student",
                column: "AccountID",
                principalTable: "User",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Student_User_AccountID",
                table: "Student");

            migrationBuilder.DropIndex(
                name: "IX_Student_AccountID",
                table: "Student");

            migrationBuilder.DropColumn(
                name: "AccountID",
                table: "Student");
        }
    }
}
