using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cine.Migrations
{
    /// <inheritdoc />
    public partial class clasetables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Funciones_FuncionModelId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_FuncionModelId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "ClienteMoslId",
                table: "Funciones");

            migrationBuilder.RenameColumn(
                name: "FuncionModelId",
                table: "Clientes",
                newName: "PeliculaModel");

            migrationBuilder.AddColumn<int>(
                name: "peliculaModelid",
                table: "Clientes",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "AdministradorModel",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contrasena = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdministradorModel", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_peliculaModelid",
                table: "Clientes",
                column: "peliculaModelid");

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Peliculas_peliculaModelid",
                table: "Clientes",
                column: "peliculaModelid",
                principalTable: "Peliculas",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Peliculas_peliculaModelid",
                table: "Clientes");

            migrationBuilder.DropTable(
                name: "AdministradorModel");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_peliculaModelid",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "peliculaModelid",
                table: "Clientes");

            migrationBuilder.RenameColumn(
                name: "PeliculaModel",
                table: "Clientes",
                newName: "FuncionModelId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Funciones_FuncionModelId",
                table: "Clientes",
                column: "FuncionModelId",
                principalTable: "Funciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
