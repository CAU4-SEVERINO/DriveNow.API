using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DriveNow.API.Migrations
{
    /// <inheritdoc />
    public partial class fotocaminho : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoCaminho",
                table: "Veiculos",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FotoCaminho",
                table: "Clientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoCaminho",
                table: "Veiculos");

            migrationBuilder.DropColumn(
                name: "FotoCaminho",
                table: "Clientes");
        }
    }
}
