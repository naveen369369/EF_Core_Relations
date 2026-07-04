using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Crud_Using_EF_Core.Migrations
{
    /// <inheritdoc />
    public partial class addnewmodel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Empolyee",
                columns: table => new
                {
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empolyee", x => x.EmployeeId);
                });

            migrationBuilder.CreateTable(
                name: "passport",
                columns: table => new
                {
                    PassportId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PassportNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Place = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_passport", x => x.PassportId);
                    table.ForeignKey(
                        name: "FK_passport_Empolyee_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Empolyee",
                        principalColumn: "EmployeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_passport_EmployeeId",
                table: "passport",
                column: "EmployeeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "passport");

            migrationBuilder.DropTable(
                name: "Empolyee");
        }
    }
}
