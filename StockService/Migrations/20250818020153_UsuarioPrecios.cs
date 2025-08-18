using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StockService.Migrations
{
    /// <inheritdoc />
    public partial class UsuarioPrecios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioModificacion",
                table: "PreciosHistoricos");

            migrationBuilder.AddColumn<int>(
                name: "UsuarioModificacionId",
                table: "PreciosHistoricos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UsuarioModificacionId",
                table: "PreciosHistoricos");

            migrationBuilder.AddColumn<string>(
                name: "UsuarioModificacion",
                table: "PreciosHistoricos",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");
        }
    }
}
