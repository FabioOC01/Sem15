using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sem15.Migrations
{
    /// <inheritdoc />
    public partial class AddEstadoStudentEnrollment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "Students",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Estado",
                table: "Enrollments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Enrollments");
        }
    }
}
