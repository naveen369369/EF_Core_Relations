using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crud_Using_EF_Core.Migrations
{
    /// <inheritdoc />
    public partial class ChangeIdname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_studentDetails",
                table: "studentDetails");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "studentDetails",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "SId",
                table: "studentDetails",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_studentDetails",
                table: "studentDetails",
                column: "SId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_studentDetails",
                table: "studentDetails");

            migrationBuilder.DropColumn(
                name: "SId",
                table: "studentDetails");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "studentDetails",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_studentDetails",
                table: "studentDetails",
                column: "Id");
        }
    }
}
