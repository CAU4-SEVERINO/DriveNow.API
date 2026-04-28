using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DriveNow.API.Migrations
{
    /// <inheritdoc />
    public partial class locacao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoCaminho",
                table: "Locacoes");

            migrationBuilder.RenameColumn(
                name: "FotoCaminho",
                table: "Veiculos",
                newName: "FotoVeiculoCaminho");

            migrationBuilder.RenameColumn(
                name: "FotoCaminho",
                table: "Clientes",
                newName: "FotoClienteCaminho");

            migrationBuilder.AddColumn<string>(
                name: "FotoClienteCaminho",
                table: "Locacoes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FotoVeiculoCaminho",
                table: "Locacoes",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoClienteCaminho",
                table: "Locacoes");

            migrationBuilder.DropColumn(
                name: "FotoVeiculoCaminho",
                table: "Locacoes");

            migrationBuilder.RenameColumn(
                name: "FotoVeiculoCaminho",
                table: "Veiculos",
                newName: "FotoCaminho");

            migrationBuilder.RenameColumn(
                name: "FotoClienteCaminho",
                table: "Clientes",
                newName: "FotoCaminho");

            migrationBuilder.AddColumn<string>(
                name: "FotoCaminho",
                table: "Locacoes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
