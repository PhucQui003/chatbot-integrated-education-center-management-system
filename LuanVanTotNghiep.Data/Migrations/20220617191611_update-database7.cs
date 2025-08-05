using Microsoft.EntityFrameworkCore.Migrations;

namespace LuanVanTotNghiep.Data.Migrations
{
    public partial class updatedatabase7 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_Center_CenterID",
                table: "Course");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailCourse_Center_CenterID",
                table: "DetailCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailCourse_Class_ClassID",
                table: "DetailCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailCourse_Student_StudentID",
                table: "DetailCourse");

            migrationBuilder.DropIndex(
                name: "IX_DetailCourse_CourseID",
                table: "DetailCourse");

            migrationBuilder.AddColumn<int>(
                name: "ExamID",
                table: "Course",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ITMark_DetailCourseID",
                table: "ITMark",
                column: "DetailCourseID");

            migrationBuilder.CreateIndex(
                name: "IX_DetailCourse_CourseID",
                table: "DetailCourse",
                column: "CourseID",
                unique: true,
                filter: "[CourseID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Course_Center_CenterID",
                table: "Course",
                column: "CenterID",
                principalTable: "Center",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetailCourse_Center_CenterID",
                table: "DetailCourse",
                column: "CenterID",
                principalTable: "Center",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetailCourse_Class_ClassID",
                table: "DetailCourse",
                column: "ClassID",
                principalTable: "Class",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DetailCourse_Student_StudentID",
                table: "DetailCourse",
                column: "StudentID",
                principalTable: "Student",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ITMark_DetailCourse_DetailCourseID",
                table: "ITMark",
                column: "DetailCourseID",
                principalTable: "DetailCourse",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_Center_CenterID",
                table: "Course");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailCourse_Center_CenterID",
                table: "DetailCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailCourse_Class_ClassID",
                table: "DetailCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_DetailCourse_Student_StudentID",
                table: "DetailCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_ITMark_DetailCourse_DetailCourseID",
                table: "ITMark");

            migrationBuilder.DropIndex(
                name: "IX_ITMark_DetailCourseID",
                table: "ITMark");

            migrationBuilder.DropIndex(
                name: "IX_DetailCourse_CourseID",
                table: "DetailCourse");

            migrationBuilder.DropColumn(
                name: "ExamID",
                table: "Course");

            migrationBuilder.CreateIndex(
                name: "IX_DetailCourse_CourseID",
                table: "DetailCourse",
                column: "CourseID");

            migrationBuilder.AddForeignKey(
                name: "FK_Course_Center_CenterID",
                table: "Course",
                column: "CenterID",
                principalTable: "Center",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailCourse_Center_CenterID",
                table: "DetailCourse",
                column: "CenterID",
                principalTable: "Center",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailCourse_Class_ClassID",
                table: "DetailCourse",
                column: "ClassID",
                principalTable: "Class",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_DetailCourse_Student_StudentID",
                table: "DetailCourse",
                column: "StudentID",
                principalTable: "Student",
                principalColumn: "ID");
        }
    }
}
