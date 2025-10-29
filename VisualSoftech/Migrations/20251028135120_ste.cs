using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VisualSoftech.Migrations
{
    /// <inheritdoc />
    public partial class ste : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StateId",
                table: "StudentMasters");

            migrationBuilder.AddColumn<string>(
                name: "StateName",
                table: "StudentMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StateName",
                table: "StudentMasters");

            migrationBuilder.AddColumn<int>(
                name: "StateId",
                table: "StudentMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
