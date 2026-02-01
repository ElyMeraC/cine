using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cine.Migrations
{
    /// <inheritdoc />
    public partial class tabladiferente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_FuncionModelId",
                table: "Clientes");

            migrationBuilder.AddColumn<int>(
                name: "ClienteMoslId",
                table: "Funciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_FuncionModelId",
                table: "Clientes",
                column: "FuncionModelId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_FuncionModelId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ClienteMoslId",
                table: "Funciones");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_FuncionModelId",
                table: "Clientes",
                column: "FuncionModelId");
        }
    }
}
