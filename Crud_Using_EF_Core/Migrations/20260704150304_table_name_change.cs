using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crud_Using_EF_Core.Migrations
{
    /// <inheritdoc />
    public partial class table_name_change : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoursesEmployee_courses_CoursesId",
                table: "CoursesEmployee");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursesEmployee_empolyee_EmployeesEmployeeId",
                table: "CoursesEmployee");

            migrationBuilder.DropForeignKey(
                name: "FK_empolyee_Department_DepartmentId",
                table: "empolyee");

            migrationBuilder.DropForeignKey(
                name: "FK_Passport_empolyee_EmployeeId",
                table: "Passport");

            migrationBuilder.DropPrimaryKey(
                name: "PK_studentDetails",
                table: "studentDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_courses",
                table: "courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_empolyee",
                table: "empolyee");

            migrationBuilder.RenameTable(
                name: "studentDetails",
                newName: "StudentDetails");

            migrationBuilder.RenameTable(
                name: "courses",
                newName: "Courses");

            migrationBuilder.RenameTable(
                name: "empolyee",
                newName: "Employee");

            migrationBuilder.RenameIndex(
                name: "IX_empolyee_DepartmentId",
                table: "Employee",
                newName: "IX_Employee_DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentDetails",
                table: "StudentDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Employee",
                table: "Employee",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CoursesEmployee_Courses_CoursesId",
                table: "CoursesEmployee",
                column: "CoursesId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursesEmployee_Employee_EmployeesEmployeeId",
                table: "CoursesEmployee",
                column: "EmployeesEmployeeId",
                principalTable: "Employee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Employee_Department_DepartmentId",
                table: "Employee",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Passport_Employee_EmployeeId",
                table: "Passport",
                column: "EmployeeId",
                principalTable: "Employee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoursesEmployee_Courses_CoursesId",
                table: "CoursesEmployee");

            migrationBuilder.DropForeignKey(
                name: "FK_CoursesEmployee_Employee_EmployeesEmployeeId",
                table: "CoursesEmployee");

            migrationBuilder.DropForeignKey(
                name: "FK_Employee_Department_DepartmentId",
                table: "Employee");

            migrationBuilder.DropForeignKey(
                name: "FK_Passport_Employee_EmployeeId",
                table: "Passport");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentDetails",
                table: "StudentDetails");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Employee",
                table: "Employee");

            migrationBuilder.RenameTable(
                name: "StudentDetails",
                newName: "studentDetails");

            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "courses");

            migrationBuilder.RenameTable(
                name: "Employee",
                newName: "empolyee");

            migrationBuilder.RenameIndex(
                name: "IX_Employee_DepartmentId",
                table: "empolyee",
                newName: "IX_empolyee_DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_studentDetails",
                table: "studentDetails",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_courses",
                table: "courses",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_empolyee",
                table: "empolyee",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_CoursesEmployee_courses_CoursesId",
                table: "CoursesEmployee",
                column: "CoursesId",
                principalTable: "courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CoursesEmployee_empolyee_EmployeesEmployeeId",
                table: "CoursesEmployee",
                column: "EmployeesEmployeeId",
                principalTable: "empolyee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_empolyee_Department_DepartmentId",
                table: "empolyee",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Passport_empolyee_EmployeeId",
                table: "Passport",
                column: "EmployeeId",
                principalTable: "empolyee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
