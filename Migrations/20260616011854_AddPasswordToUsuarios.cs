using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiApiC.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordToUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "password",
                table: "usuarios",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "password",
                table: "usuarios");
        }
    }
}
