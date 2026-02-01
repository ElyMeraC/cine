using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cine.Migrations
{
    /// <inheritdoc />
    public partial class tablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Funciones_Salas_SalaModelId",
                table: "Funciones");

            migrationBuilder.DropIndex(
                name: "IX_Funciones_SalaModelId",
                table: "Funciones");

            migrationBuilder.DropColumn(
                name: "SalaModelId",
                table: "Funciones");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SalaModelId",
                table: "Funciones",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Funciones_SalaModelId",
                table: "Funciones",
                column: "SalaModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Funciones_Salas_SalaModelId",
                table: "Funciones",
                column: "SalaModelId",
                principalTable: "Salas",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
