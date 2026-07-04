using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crud_Using_EF_Core.Migrations
{
    /// <inheritdoc />
    public partial class addnew_manytomany_model : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Empolyee_Department_DepartmentId",
                table: "Empolyee");

            migrationBuilder.DropForeignKey(
                name: "FK_passport_Empolyee_EmployeeId",
                table: "passport");

            migrationBuilder.DropPrimaryKey(
                name: "PK_passport",
                table: "passport");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Empolyee",
                table: "Empolyee");

            migrationBuilder.RenameTable(
                name: "passport",
                newName: "Passport");

            migrationBuilder.RenameTable(
                name: "Empolyee",
                newName: "empolyee");

            migrationBuilder.RenameIndex(
                name: "IX_passport_EmployeeId",
                table: "Passport",
                newName: "IX_Passport_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_Empolyee_DepartmentId",
                table: "empolyee",
                newName: "IX_empolyee_DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Passport",
                table: "Passport",
                column: "PassportId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_empolyee",
                table: "empolyee",
                column: "EmployeeId");

            migrationBuilder.CreateTable(
                name: "courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CoursesEmployee",
                columns: table => new
                {
                    CoursesId = table.Column<int>(type: "int", nullable: false),
                    EmployeesEmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoursesEmployee", x => new { x.CoursesId, x.EmployeesEmployeeId });
                    table.ForeignKey(
                        name: "FK_CoursesEmployee_courses_CoursesId",
                        column: x => x.CoursesId,
                        principalTable: "courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CoursesEmployee_empolyee_EmployeesEmployeeId",
                        column: x => x.EmployeesEmployeeId,
                        principalTable: "empolyee",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CoursesEmployee_EmployeesEmployeeId",
                table: "CoursesEmployee",
                column: "EmployeesEmployeeId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_empolyee_Department_DepartmentId",
                table: "empolyee");

            migrationBuilder.DropForeignKey(
                name: "FK_Passport_empolyee_EmployeeId",
                table: "Passport");

            migrationBuilder.DropTable(
                name: "CoursesEmployee");

            migrationBuilder.DropTable(
                name: "courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Passport",
                table: "Passport");

            migrationBuilder.DropPrimaryKey(
                name: "PK_empolyee",
                table: "empolyee");

            migrationBuilder.RenameTable(
                name: "Passport",
                newName: "passport");

            migrationBuilder.RenameTable(
                name: "empolyee",
                newName: "Empolyee");

            migrationBuilder.RenameIndex(
                name: "IX_Passport_EmployeeId",
                table: "passport",
                newName: "IX_passport_EmployeeId");

            migrationBuilder.RenameIndex(
                name: "IX_empolyee_DepartmentId",
                table: "Empolyee",
                newName: "IX_Empolyee_DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_passport",
                table: "passport",
                column: "PassportId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Empolyee",
                table: "Empolyee",
                column: "EmployeeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Empolyee_Department_DepartmentId",
                table: "Empolyee",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_passport_Empolyee_EmployeeId",
                table: "passport",
                column: "EmployeeId",
                principalTable: "Empolyee",
                principalColumn: "EmployeeId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
